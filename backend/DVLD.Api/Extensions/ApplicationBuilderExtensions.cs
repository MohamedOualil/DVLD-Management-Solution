using DVLD.Api.Middleware;

namespace DVLD.Api.Extensions
{
    internal static class ApplicationBuilderExtensions
    {
        public static IApplicationBuilder UseSecurityAuditLogging(this IApplicationBuilder app) =>
            app.UseMiddleware<SecurityAuditLoggingMiddleware>();
    }
}
