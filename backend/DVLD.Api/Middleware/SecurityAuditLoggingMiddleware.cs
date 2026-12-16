using System.Security.Claims;

namespace DVLD.Api.Middleware
{
    internal sealed class SecurityAuditLoggingMiddleware(
        RequestDelegate next,
        ILogger<SecurityAuditLoggingMiddleware> logger)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            await next(context);

            if (context.Response.StatusCode == StatusCodes.Status401Unauthorized)
            {
                string ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                string path = context.Request.Path.ToString();

                logger.LogWarning(
                    "[SECURITY] Unauthorized access attempt (401). Path={Path}, IP={IP}",
                    path, ip);
            }
            else if (context.Response.StatusCode == StatusCodes.Status403Forbidden)
            {
                string userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous";
                string ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                string path = context.Request.Path.ToString();

                logger.LogWarning(
                    "[SECURITY] Forbidden access attempt (403). UserId={UserId}, Path={Path}, IP={IP}",
                    userId, path, ip);
            }
        }
    }
}

