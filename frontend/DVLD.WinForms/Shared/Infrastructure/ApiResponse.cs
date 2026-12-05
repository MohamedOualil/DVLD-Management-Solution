#nullable enable
using DVLD.Contracts.Auth;

namespace DVLD.WinForms.Shared.Infrastructure
{
    public enum ApiFailureKind
    {
        None,
        Cancelled,
        NotFound,
        ApiError,
        NetworkError
    }

    public class ApiResponse
    {
        public bool IsSuccess { get; set; }
        public ErrorResponse? Error { get; set; }
        public ApiFailureKind FailureKind { get; set; }

        public bool IsCancelled => FailureKind == ApiFailureKind.Cancelled;
        public bool IsNotFound => FailureKind == ApiFailureKind.NotFound;
        public bool IsNetworkError => FailureKind == ApiFailureKind.NetworkError;

        /// <summary>
        /// True when a write outcome cannot be confirmed (network/timeout drop, HTTP 408, 5xx, or missing status).
        /// </summary>
        public bool IsUncertain =>
            FailureKind == ApiFailureKind.NetworkError ||
            (!IsSuccess && !IsCancelled && (Error is null || Error.Status <= 0 || Error.Status == 408 || Error.Status >= 500));

        public string GetErrorMessage(string fallback, string? networkFallback = null) =>
            IsNetworkError
                ? (networkFallback ?? fallback)
                : Error.ToDisplayMessage(fallback);
    }

    public class ApiResponse<T> : ApiResponse
    {
        public T? Data { get; set; }

        public static ApiResponse<T> Success(T? data) => new()
        {
            IsSuccess = true,
            Data = data,
            FailureKind = ApiFailureKind.None
        };

        public static ApiResponse<T> Cancelled() => new()
        {
            IsSuccess = false,
            FailureKind = ApiFailureKind.Cancelled
        };

        public static ApiResponse<T> NetworkFailure() => new()
        {
            IsSuccess = false,
            FailureKind = ApiFailureKind.NetworkError
        };

        public static ApiResponse<T> ApiFailure(ErrorResponse error) => new()
        {
            IsSuccess = false,
            Error = error,
            FailureKind = error.Status == 404 ? ApiFailureKind.NotFound : ApiFailureKind.ApiError
        };
    }
}
