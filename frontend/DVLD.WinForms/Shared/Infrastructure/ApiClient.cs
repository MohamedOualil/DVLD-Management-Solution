using DVLD.Contracts.Auth;
using Polly.CircuitBreaker;
using Polly.Timeout;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Shared.Infrastructure
{
    public class ApiClient : IApiClient
    {
        internal static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() }
        };

        private readonly HttpClient _httpClient;
        private readonly AppSession _session;
        private readonly IRefreshTokenService _refreshTokenService;

        public const string DockerUrl = "http://localhost:5000/api/";
        public const string LocalUrl = "https://localhost:7261/api/";
        public const string BaseUrl = DockerUrl;

        public ApiClient(AppSession session, HttpClient httpClient, IRefreshTokenService refreshTokenService)
        {
            _session = session;
            _httpClient = httpClient;
            _refreshTokenService = refreshTokenService;

            if (_httpClient.BaseAddress == null)
            {
                _httpClient.BaseAddress = new Uri(BaseUrl);
            }
        }

        private void AttachToken(HttpRequestMessage request)
        {
            if (_session != null && !string.IsNullOrEmpty(_session.CurrentToken))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _session.CurrentToken);
            }
        }

        private async Task<HttpResponseMessage> SendTrackedAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            try
            {
                var response = await _httpClient.SendAsync(request, cancellationToken);
                _session.ReportApiConnection(true);
                return response;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (HttpRequestException)
            {
                _session.ReportApiConnection(false);
                throw;
            }
            catch (TaskCanceledException)
            {
                _session.ReportApiConnection(false);
                throw;
            }
            catch (TimeoutRejectedException)
            {
                _session.ReportApiConnection(false);
                throw;
            }
            catch (BrokenCircuitException)
            {
                _session.ReportApiConnection(false);
                throw;
            }
        }

        private async Task<HttpResponseMessage> SendWithRefreshAsync(
            Func<HttpRequestMessage> requestFactory,
            CancellationToken cancellationToken = default)
        {
            // Proactive check: if access token has already expired and user is logged in
            if (_session.IsLoggedIn && _session.IsAccessTokenExpired)
            {
                await _refreshTokenService.RefreshTokenAsync(forceRefresh: false, cancellationToken: cancellationToken);
            }

            using var request = requestFactory();
            string tokenUsed = _session.CurrentToken;
            AttachToken(request);

            var response = await SendTrackedAsync(request, cancellationToken);

            // Reactive check: on 401 Unauthorized for a logged in user, force refresh and retry once
            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized && _session.IsLoggedIn)
            {
                bool refreshed = await _refreshTokenService.RefreshTokenAsync(
                    forceRefresh: true,
                    failedAccessToken: tokenUsed,
                    cancellationToken: cancellationToken);
                if (refreshed)
                {
                    response.Dispose();
                    using var retryRequest = requestFactory();
                    AttachToken(retryRequest);
                    response = await SendTrackedAsync(retryRequest, cancellationToken);
                }
            }

            return response;
        }

        private async Task<ApiResponse<T>> ExecuteAsync<T>(
            Func<HttpRequestMessage> requestFactory,
            CancellationToken cancellationToken)
        {
            try
            {
                using var response = await SendWithRefreshAsync(requestFactory, cancellationToken);
                return await ProcessResponse<T>(response, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return ApiResponse<T>.Cancelled();
            }
            catch
            {
                return ApiResponse<T>.NetworkFailure();
            }
        }

        public Task<ApiResponse<T>> GetAsync<T>(string endpoint, CancellationToken cancellationToken = default) =>
            ExecuteAsync<T>(() => new HttpRequestMessage(HttpMethod.Get, endpoint), cancellationToken);

        public Task<ApiResponse<T>> PostAsync<T>(string endpoint, object? data = null, CancellationToken cancellationToken = default) =>
            ExecuteAsync<T>(() => new HttpRequestMessage(HttpMethod.Post, endpoint)
            {
                Content = data is null ? null : JsonContent.Create(data)
            }, cancellationToken);

        public Task<ApiResponse<T>> PutAsync<T>(string endpoint, object? data = null, CancellationToken cancellationToken = default) =>
            ExecuteAsync<T>(() => new HttpRequestMessage(HttpMethod.Put, endpoint)
            {
                Content = data is null ? null : JsonContent.Create(data)
            }, cancellationToken);

        public Task<ApiResponse<T>> PatchAsync<T>(string endpoint, object? data = null, CancellationToken cancellationToken = default) =>
            ExecuteAsync<T>(() => new HttpRequestMessage(HttpMethod.Patch, endpoint)
            {
                Content = data is null ? null : JsonContent.Create(data)
            }, cancellationToken);

        public Task<ApiResponse<T>> DeleteAsync<T>(string endpoint, CancellationToken cancellationToken = default) =>
            ExecuteAsync<T>(() => new HttpRequestMessage(HttpMethod.Delete, endpoint), cancellationToken);

        public Task<ApiResponse<T>> PostMultipartFormAsync<T>(
            string endpoint,
            IEnumerable<KeyValuePair<string, string?>> fields,
            string? fileFieldName = null,
            string? filePath = null,
            byte[]? fileBytes = null,
            string? fileName = null,
            CancellationToken cancellationToken = default)
            => SendMultipartFormAsync<T>(HttpMethod.Post, endpoint, fields, fileFieldName, filePath, fileBytes, fileName, cancellationToken);

        public Task<ApiResponse<T>> PutMultipartFormAsync<T>(
            string endpoint,
            IEnumerable<KeyValuePair<string, string?>> fields,
            string? fileFieldName = null,
            string? filePath = null,
            byte[]? fileBytes = null,
            string? fileName = null,
            CancellationToken cancellationToken = default)
            => SendMultipartFormAsync<T>(HttpMethod.Put, endpoint, fields, fileFieldName, filePath, fileBytes, fileName, cancellationToken);

        private async Task<ApiResponse<T>> SendMultipartFormAsync<T>(
            HttpMethod method,
            string endpoint,
            IEnumerable<KeyValuePair<string, string?>> fields,
            string? fileFieldName,
            string? filePath,
            byte[]? providedBytes,
            string? providedFileName,
            CancellationToken cancellationToken)
        {
            try
            {
                var materializedFields = fields.ToList();
                byte[]? fileBytes = providedBytes;
                string? fileName = providedFileName;
                string? fileContentType = null;

                if (!string.IsNullOrWhiteSpace(fileFieldName))
                {
                    if (fileBytes is null && !string.IsNullOrWhiteSpace(filePath))
                    {
                        fileBytes = await File.ReadAllBytesAsync(filePath, cancellationToken);
                        fileName ??= Path.GetFileName(filePath);
                    }

                    if (fileBytes is not null)
                    {
                        fileName ??= "upload.bin";
                        fileContentType = ResolveContentType(fileName);
                    }
                }

                using var response = await SendWithRefreshAsync(() =>
                {
                    var content = new MultipartFormDataContent();
                    foreach (var field in materializedFields)
                    {
                        if (field.Value is not null)
                            content.Add(new StringContent(field.Value), field.Key);
                    }

                    if (fileBytes is not null && fileFieldName is not null && fileName is not null)
                    {
                        var fileContent = new ByteArrayContent(fileBytes);
                        if (fileContentType is not null)
                            fileContent.Headers.ContentType = new MediaTypeHeaderValue(fileContentType);
                        content.Add(fileContent, fileFieldName, fileName);
                    }

                    return new HttpRequestMessage(method, endpoint)
                    {
                        Content = content
                    };
                }, cancellationToken);

                return await ProcessResponse<T>(response, cancellationToken);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return ApiResponse<T>.Cancelled();
            }
            catch
            {
                return ApiResponse<T>.NetworkFailure();
            }
        }

        public async Task<byte[]?> GetBytesAsync(string endpoint, CancellationToken cancellationToken = default)
        {
            using var response = await SendWithRefreshAsync(
                () => new HttpRequestMessage(HttpMethod.Get, endpoint),
                cancellationToken);
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadAsByteArrayAsync(cancellationToken);
        }

        private static async Task<ApiResponse<T>> ProcessResponse<T>(
            HttpResponseMessage response,
            CancellationToken cancellationToken)
        {
            var json = await response.Content.ReadAsStringAsync(cancellationToken);

            if (response.IsSuccessStatusCode)
            {
                return string.IsNullOrWhiteSpace(json)
                    ? ApiResponse<T>.Success(default)
                    : ApiResponse<T>.Success(JsonSerializer.Deserialize<T>(json, JsonOptions));
            }

            ErrorResponse? errorResponse = null;

            try
            {
                if (string.IsNullOrWhiteSpace(json))
                {
                    errorResponse = CreateFallbackError(response.StatusCode, "The server returned an empty error response.");
                }
                else
                {
                    errorResponse = JsonSerializer.Deserialize<ErrorResponse>(json, JsonOptions);
                    if (errorResponse is null ||
                        (errorResponse.ErrorDetails.Count == 0 &&
                         errorResponse.Errors.Count == 0 &&
                         string.IsNullOrWhiteSpace(errorResponse.Detail) &&
                         string.IsNullOrWhiteSpace(errorResponse.Title)))
                    {
                        errorResponse = CreateFallbackError(response.StatusCode, json);
                    }
                }
            }
            catch
            {
                errorResponse = CreateFallbackError(response.StatusCode, json);
            }

            return ApiResponse<T>.ApiFailure(errorResponse);
        }

        private static string ResolveContentType(string? fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return "application/octet-stream";

            return Path.GetExtension(fileName).ToLowerInvariant() switch
            {
                ".png" => "image/png",
                ".jpg" or ".jpeg" => "image/jpeg",
                ".webp" => "image/webp",
                ".bmp" => "image/bmp",
                _ => "application/octet-stream"
            };
        }

        private static ErrorResponse CreateFallbackError(System.Net.HttpStatusCode statusCode, string message)
        {
            return new ErrorResponse
            {
                Title = "Error",
                Status = (int)statusCode,
                Detail = message,
                ErrorDetails = new List<ErrorDetail>
                {
                    new ErrorDetail { Code = "Unknown", Message = message }
                }
            };
        }
    }
}
