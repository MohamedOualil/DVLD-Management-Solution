using Azure;
using Azure.Identity;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using DVLD.Application.Abstractions.Storage;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DVLD.Infrastructure.Storage
{
    public sealed class AzureBlobStorageService : IFileStorageService, IDisposable
    {
        private readonly BlobContainerClient _containerClient;
        private readonly ILogger<AzureBlobStorageService> _logger;
        private readonly SemaphoreSlim _containerInitLock = new(1, 1);
        private volatile bool _containerReady;

        public AzureBlobStorageService(
            IOptions<BlobStorageOptions> options,
            ILogger<AzureBlobStorageService> logger)
        {
            _logger = logger;
            BlobStorageOptions settings = options.Value;

            BlobServiceClient serviceClient;
            if (!string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                serviceClient = new BlobServiceClient(settings.ConnectionString);
            }
            else if (Uri.TryCreate(settings.ServiceUri, UriKind.Absolute, out Uri? serviceUri))
            {
                serviceClient = new BlobServiceClient(serviceUri, new DefaultAzureCredential());
            }
            else
            {
                throw new InvalidOperationException(
                    "BlobStorage configuration is missing. Set BlobStorage:ConnectionString (for Azurite/connection string) or BlobStorage:ServiceUri (for Managed Identity).");
            }

            string containerName = string.IsNullOrWhiteSpace(settings.ContainerName)
                ? "dvld-media"
                : settings.ContainerName.Trim();

            _containerClient = serviceClient.GetBlobContainerClient(containerName);
        }

        public async Task<string> UploadAsync(
            Stream content,
            string folder,
            string extension,
            string contentType,
            CancellationToken cancellationToken = default)
        {
            await EnsureContainerAsync(cancellationToken);

            string safeFolder = folder.Trim('/');
            string blobName = $"{safeFolder}/{Guid.NewGuid():N}{extension}";
            BlobClient blobClient = _containerClient.GetBlobClient(blobName);

            if (content.CanSeek)
                content.Position = 0;

            var uploadOptions = new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders
                {
                    ContentType = contentType
                }
            };

            await blobClient.UploadAsync(content, uploadOptions, cancellationToken);
            return blobName;
        }

        public async Task<StoredFileResult?> DownloadAsync(
            string storageKey,
            CancellationToken cancellationToken = default)
        {
            await EnsureContainerAsync(cancellationToken);

            BlobClient blobClient = _containerClient.GetBlobClient(storageKey.Trim());
            try
            {
                Response<BlobDownloadStreamingResult> result =
                    await blobClient.DownloadStreamingAsync(cancellationToken: cancellationToken);

                string contentType = string.IsNullOrWhiteSpace(result.Value.Details.ContentType)
                    ? "application/octet-stream"
                    : result.Value.Details.ContentType;

                return new StoredFileResult(result.Value.Content, contentType);
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                return null;
            }
        }

        public async Task<byte[]?> DownloadBytesAsync(
            string? storageKey,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(storageKey))
                return null;

            try
            {
                StoredFileResult? file = await DownloadAsync(storageKey, cancellationToken);
                if (file is null)
                    return null;

                await using (file.Content)
                {
                    using var ms = new MemoryStream();
                    await file.Content.CopyToAsync(ms, cancellationToken);
                    return ms.ToArray();
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to download blob '{StorageKey}'.", storageKey);
                return null;
            }
        }

        public async Task DeleteAsync(
            string storageKey,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(storageKey))
                return;

            await EnsureContainerAsync(cancellationToken);

            BlobClient blobClient = _containerClient.GetBlobClient(storageKey.Trim());
            await blobClient.DeleteIfExistsAsync(
                DeleteSnapshotsOption.IncludeSnapshots,
                cancellationToken: cancellationToken);
        }

        private async Task EnsureContainerAsync(CancellationToken cancellationToken)
        {
            if (_containerReady)
                return;

            await _containerInitLock.WaitAsync(cancellationToken);
            try
            {
                if (!_containerReady)
                {
                    await _containerClient.CreateIfNotExistsAsync(
                        PublicAccessType.None,
                        cancellationToken: cancellationToken);
                    _containerReady = true;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unable to initialize blob container '{ContainerName}'.", _containerClient.Name);
                throw;
            }
            finally
            {
                _containerInitLock.Release();
            }
        }

        public void Dispose()
        {
            _containerInitLock.Dispose();
        }
    }
}
