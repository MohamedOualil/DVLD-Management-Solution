using DVLD.Api.Common;
using DVLD.Api.Options;
using DVLD.Contracts.Auth;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Threading.RateLimiting;

namespace DVLD.Api.Extensions
{
    internal static class RateLimitingExtensions
    {
        public static IServiceCollection AddApiRateLimiting(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddOptions<ApiRateLimitingOptions>()
                .BindConfiguration(ApiRateLimitingOptions.SectionName)
                .Validate(
                    o => o.Global.PermitLimit > 0 && o.Global.WindowSeconds > 0 &&
                         o.Auth.PermitLimit > 0 && o.Auth.WindowSeconds > 0 && o.Auth.SegmentsPerWindow > 0 &&
                         o.User.PermitLimit > 0 && o.User.WindowSeconds > 0 &&
                         o.Public.PermitLimit > 0 && o.Public.WindowSeconds > 0,
                    "RateLimiting policy limits and windows must be greater than zero.")
                .ValidateOnStart();

            services.AddRateLimiter(_ => { });
            services.AddOptions<RateLimiterOptions>()
                .Configure<IOptions<ApiRateLimitingOptions>>((options, rateOptions) =>
                {
                    ApiRateLimitingOptions cfg = rateOptions.Value;

                    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

                    options.OnRejected = async (context, token) =>
                    {
                        string ip = context.HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                        string path = context.HttpContext.Request.Path.ToString();
                        ILogger logger = context.HttpContext.RequestServices
                            .GetRequiredService<ILoggerFactory>()
                            .CreateLogger("DVLD.Api.RateLimiting");

                        logger.LogWarning(
                            "[RATE-LIMIT] Request rejected (429 TooManyRequests). Path={Path}, IP={IP}",
                            path, ip);

                        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                        var problem = ApiProblemDetailsFactory.Create(
                            StatusCodes.Status429TooManyRequests,
                            "Too Many Requests",
                            [
                                new ErrorDetail
                                {
                                    Code = "RateLimit.Exceeded",
                                    Message = "Too many requests. Please try again later."
                                }
                            ],
                            context.HttpContext.Request.Path);

                        await context.HttpContext.Response.WriteAsJsonAsync<object>(
                            problem,
                            options: null,
                            contentType: "application/problem+json",
                            token);
                    };

                    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
                    {
                        string ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                        return RateLimitPartition.GetFixedWindowLimiter(
                            partitionKey: ip,
                            factory: _ => new FixedWindowRateLimiterOptions
                            {
                                PermitLimit = cfg.Global.PermitLimit,
                                Window = TimeSpan.FromSeconds(cfg.Global.WindowSeconds),
                                QueueLimit = cfg.Global.QueueLimit
                            });
                    });

                    options.AddPolicy("AuthLimiter", httpContext =>
                    {
                        string ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                        return RateLimitPartition.GetSlidingWindowLimiter(
                            partitionKey: ip,
                            factory: _ => new SlidingWindowRateLimiterOptions
                            {
                                PermitLimit = cfg.Auth.PermitLimit,
                                Window = TimeSpan.FromSeconds(cfg.Auth.WindowSeconds),
                                SegmentsPerWindow = cfg.Auth.SegmentsPerWindow,
                                QueueLimit = cfg.Auth.QueueLimit
                            });
                    });

                    options.AddPolicy("UserLimiter", httpContext =>
                    {
                        string userId = httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "anonymous";
                        return RateLimitPartition.GetFixedWindowLimiter(
                            partitionKey: userId,
                            factory: _ => new FixedWindowRateLimiterOptions
                            {
                                PermitLimit = cfg.User.PermitLimit,
                                Window = TimeSpan.FromSeconds(cfg.User.WindowSeconds),
                                QueueLimit = cfg.User.QueueLimit
                            });
                    });

                    options.AddPolicy("PublicLimiter", httpContext =>
                    {
                        string ip = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                        return RateLimitPartition.GetFixedWindowLimiter(
                            partitionKey: ip,
                            factory: _ => new FixedWindowRateLimiterOptions
                            {
                                PermitLimit = cfg.Public.PermitLimit,
                                Window = TimeSpan.FromSeconds(cfg.Public.WindowSeconds),
                                QueueLimit = cfg.Public.QueueLimit
                            });
                    });
                });

            return services;
        }
    }
}
