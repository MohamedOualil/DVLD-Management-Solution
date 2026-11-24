using DVLD.Contracts.Auth;
using Microsoft.AspNetCore.Mvc;

namespace DVLD.Api.Common
{
    internal static class ApiProblemDetailsFactory
    {
        public static ProblemDetails Create(
            int statusCode,
            string title,
            IReadOnlyList<ErrorDetail> errorDetails,
            string? instance = null)
        {
            string type = GetProblemType(statusCode);
            bool hasFieldErrors = errorDetails.Any(e => !string.IsNullOrWhiteSpace(e.Field));

            if (hasFieldErrors || (statusCode == StatusCodes.Status400BadRequest && errorDetails.Count > 0))
            {
                Dictionary<string, string[]> errors = errorDetails
                    .Where(e => !string.IsNullOrWhiteSpace(e.Message))
                    .GroupBy(e => e.Field ?? string.Empty, StringComparer.OrdinalIgnoreCase)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.Message).Distinct().ToArray(),
                        StringComparer.OrdinalIgnoreCase);

                var validationProblem = new ValidationProblemDetails(errors)
                {
                    Type = type,
                    Title = title,
                    Status = statusCode,
                    Detail = errorDetails.Count == 1
                        ? errorDetails[0].Message
                        : "One or more validation errors occurred.",
                    Instance = instance
                };
                validationProblem.Extensions["errorDetails"] = errorDetails;
                return validationProblem;
            }

            var problem = new ProblemDetails
            {
                Type = type,
                Title = title,
                Status = statusCode,
                Detail = errorDetails.Count > 0
                    ? string.Join(" ", errorDetails.Select(e => e.Message).Where(m => !string.IsNullOrWhiteSpace(m)))
                    : null,
                Instance = instance
            };
            problem.Extensions["errorDetails"] = errorDetails;
            return problem;
        }

        private static string GetProblemType(int statusCode) => statusCode switch
        {
            StatusCodes.Status400BadRequest => "https://tools.ietf.org/html/rfc9110#section-15.5.1",
            StatusCodes.Status401Unauthorized => "https://tools.ietf.org/html/rfc9110#section-15.5.2",
            StatusCodes.Status403Forbidden => "https://tools.ietf.org/html/rfc9110#section-15.5.4",
            StatusCodes.Status404NotFound => "https://tools.ietf.org/html/rfc9110#section-15.5.5",
            StatusCodes.Status409Conflict => "https://tools.ietf.org/html/rfc9110#section-15.5.10",
            StatusCodes.Status429TooManyRequests => "https://tools.ietf.org/html/rfc6585#section-4",
            _ => "https://tools.ietf.org/html/rfc9110#section-15.6.1"
        };
    }
}

