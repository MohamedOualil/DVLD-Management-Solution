using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Shared.Infrastructure
{
    public interface IApiClient
    {
        Task<ApiResponse<T>> GetAsync<T>(string endpoint, CancellationToken cancellationToken = default);
        Task<ApiResponse<T>> PostAsync<T>(string endpoint, object? data = null, CancellationToken cancellationToken = default);
        Task<ApiResponse<T>> PutAsync<T>(string endpoint, object? data = null, CancellationToken cancellationToken = default);
        Task<ApiResponse<T>> PatchAsync<T>(string endpoint, object? data = null, CancellationToken cancellationToken = default);
        Task<ApiResponse<T>> DeleteAsync<T>(string endpoint, CancellationToken cancellationToken = default);
        Task<ApiResponse<T>> PostMultipartFormAsync<T>(
            string endpoint,
            IEnumerable<KeyValuePair<string, string?>> fields,
            string? fileFieldName = null,
            string? filePath = null,
            byte[]? fileBytes = null,
            string? fileName = null,
            CancellationToken cancellationToken = default);
        Task<ApiResponse<T>> PutMultipartFormAsync<T>(
            string endpoint,
            IEnumerable<KeyValuePair<string, string?>> fields,
            string? fileFieldName = null,
            string? filePath = null,
            byte[]? fileBytes = null,
            string? fileName = null,
            CancellationToken cancellationToken = default);
        Task<byte[]?> GetBytesAsync(string endpoint, CancellationToken cancellationToken = default);
    }
}
