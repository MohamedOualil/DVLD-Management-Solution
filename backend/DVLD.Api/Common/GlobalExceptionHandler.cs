using DVLD.Contracts.Auth;
using Microsoft.AspNetCore.Diagnostics;

namespace DVLD.Api.Common
{
    internal sealed class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;
        private readonly IHostEnvironment _environment;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger,
            IHostEnvironment environment)
        {
            _logger = logger;
            _environment = environment;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            _logger.LogError(
                exception,
                "Unhandled exception processing {Method} {Path}",
                httpContext.Request.Method,
                httpContext.Request.Path);

            var message = _environment.IsDevelopment()
                ? exception.Message
                : "An unexpected internal server error occurred. Please try again later.";

            var problemDetails = ApiProblemDetailsFactory.Create(
                StatusCodes.Status500InternalServerError,
                "Internal Server Error",
                [
                    new ErrorDetail
                    {
                        Code = "Server.InternalError",
                        Message = message
                    }
                ],
                httpContext.Request.Path);

            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await httpContext.Response.WriteAsJsonAsync<object>(
                problemDetails,
                options: null,
                contentType: "application/problem+json",
                cancellationToken);

            return true;
        }
    }
}
