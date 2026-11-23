namespace DVLD.Application.Abstractions.Storage
{
    public sealed record PhotoUploadData(Stream Content, long Length);

    public sealed record StoredFileResult(Stream Content, string ContentType);

    public interface IFileStorageService
    {
        Task<string> UploadAsync(
            Stream content,
            string folder,
            string extension,
            string contentType,
            CancellationToken cancellationToken = default);

        Task<StoredFileResult?> DownloadAsync(
            string storageKey,
            CancellationToken cancellationToken = default);

        Task<byte[]?> DownloadBytesAsync(
            string? storageKey,
            CancellationToken cancellationToken = default);

        Task DeleteAsync(
            string storageKey,
            CancellationToken cancellationToken = default);
    }
}
