using DVLD.Api.Common;
using DVLD.Application.Abstractions.Authentication;
using DVLD.Contracts.Auth;
using DVLD.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace DVLD.Api.Extensions
{
    internal static class AuthenticationExtensions
    {
        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services)
        {
            services.AddOptions<JwtSettings>()
                .BindConfiguration(JwtSettings.SectionName)
                .Validate(
                    settings => !string.IsNullOrWhiteSpace(settings.SecretKey) &&
                                Encoding.UTF8.GetByteCount(settings.SecretKey) >= 32 &&
                                !string.IsNullOrWhiteSpace(settings.Issuer) &&
                                !string.IsNullOrWhiteSpace(settings.Audience) &&
                                settings.ExpiresInMinutes > 0 &&
                                settings.RefreshTokenExpiresInDays > 0,
                    "JwtSettings is invalid or incomplete. Configure SecretKey (at least 32 bytes), Issuer, Audience, ExpiresInMinutes > 0, and RefreshTokenExpiresInDays > 0.")
                .ValidateOnStart();

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer();

            services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
                .Configure<IOptions<JwtSettings>>((options, jwtOptions) =>
                {
                    JwtSettings jwtSettings = jwtOptions.Value;

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtSettings.Issuer,
                        ValidAudience = jwtSettings.Audience,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                        ClockSkew = TimeSpan.Zero
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnTokenValidated = context =>
                        {
                            string? userIdClaim = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
                            if (int.TryParse(userIdClaim, out int userId))
                            {
                                var invalidator = context.HttpContext.RequestServices
                                    .GetRequiredService<IUserAccessInvalidator>();

                                string? iatTicksClaim = context.Principal?.FindFirstValue("iat_ticks");
                                DateTime issuedAtUtc = long.TryParse(iatTicksClaim, out long ticks)
                                    ? new DateTime(ticks, DateTimeKind.Utc)
                                    : context.SecurityToken.ValidFrom;

                                if (invalidator.IsTokenInvalidated(userId, issuedAtUtc))
                                    context.Fail("This session has been revoked.");
                            }

                            return Task.CompletedTask;
                        },
                        OnChallenge = async context =>
                        {
                            context.HandleResponse();
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;

                            var problem = ApiProblemDetailsFactory.Create(
                                StatusCodes.Status401Unauthorized,
                                "Unauthorized",
                                [
                                    new ErrorDetail
                                    {
                                        Code = "Auth.Unauthorized",
                                        Message = "Authentication is required or your session token has expired."
                                    }
                                ],
                                context.HttpContext.Request.Path);

                            await context.Response.WriteAsJsonAsync<object>(
                                problem,
                                options: null,
                                contentType: "application/problem+json");
                        },
                        OnForbidden = async context =>
                        {
                            context.Response.StatusCode = StatusCodes.Status403Forbidden;

                            var problem = ApiProblemDetailsFactory.Create(
                                StatusCodes.Status403Forbidden,
                                "Forbidden",
                                [
                                    new ErrorDetail
                                    {
                                        Code = "Auth.Forbidden",
                                        Message = "You do not have permission to perform this action."
                                    }
                                ],
                                context.HttpContext.Request.Path);

                            await context.Response.WriteAsJsonAsync<object>(
                                problem,
                                options: null,
                                contentType: "application/problem+json");
                        }
                    };
                });

            services.AddAuthorization();
            return services;
        }
    }
}
