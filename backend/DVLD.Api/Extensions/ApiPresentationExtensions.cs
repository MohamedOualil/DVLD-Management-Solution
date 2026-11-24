using DVLD.Api.Common;
using DVLD.Api.Options;
using DVLD.Api.Services;
using DVLD.Application.Abstractions;
using DVLD.Contracts.Auth;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace DVLD.Api.Extensions
{
    internal static class ApiPresentationExtensions
    {
        public const string CorsPolicyName = "DVLDApiPolicy";

        public static IServiceCollection AddApiPresentation(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddExceptionHandler<GlobalExceptionHandler>();
            services.AddProblemDetails();

            services.AddControllers();
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    List<ErrorDetail> errors = context.ModelState
                        .Where(kvp => kvp.Value?.Errors.Count > 0)
                        .SelectMany(kvp => kvp.Value!.Errors.Select(err => new ErrorDetail
                        {
                            Code = $"Validation.{kvp.Key}",
                            Message = string.IsNullOrWhiteSpace(err.ErrorMessage)
                                ? "The submitted value is invalid."
                                : err.ErrorMessage,
                            Field = string.IsNullOrWhiteSpace(kvp.Key) ? null : kvp.Key
                        }))
                        .ToList();

                    ProblemDetails problem = ApiProblemDetailsFactory.Create(
                        StatusCodes.Status400BadRequest,
                        "Bad Request",
                        errors,
                        context.HttpContext.Request.Path);

                    return new BadRequestObjectResult(problem);
                };
            });

            services.AddHealthChecks();
            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUserService, CurrentUserService>();

            services.AddOptions<ApiCorsOptions>()
                .BindConfiguration(ApiCorsOptions.SectionName)
                .Validate(
                    o => o.AllowedOrigins is { Length: > 0 },
                    "Cors:AllowedOrigins must configure at least one allowed origin.")
                .ValidateOnStart();

            services.AddCors();
            services.AddOptions<CorsOptions>()
                .Configure<IOptions<ApiCorsOptions>>((cors, apiCors) =>
                {
                    cors.AddPolicy(CorsPolicyName, policy =>
                    {
                        policy.WithOrigins(apiCors.Value.AllowedOrigins)
                            .AllowAnyHeader()
                            .AllowAnyMethod();
                    });
                });

            return services;
        }
    }
}
