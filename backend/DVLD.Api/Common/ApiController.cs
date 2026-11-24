using DVLD.Contracts.Auth;
using DVLD.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace DVLD.Api.Common
{
    public abstract class ApiController : ControllerBase
    {
        protected ActionResult HandleFailure(Result result)
        {
            if (result.IsSuccess)
                throw new InvalidOperationException("HandleFailure called on a successful result.");

            ProblemDetails problemDetails = BuildProblemDetails(result.Errors);
            return new ObjectResult(problemDetails)
            {
                StatusCode = problemDetails.Status ?? StatusCodes.Status400BadRequest
            };
        }

        private ProblemDetails BuildProblemDetails(IReadOnlyList<Error> errors)
        {
            ErrorType errorType = errors.Count > 0
                ? errors[0].Type
                : ErrorType.BadRequest;

            if (errors.Any(e => e.Type == ErrorType.NotFound))
                errorType = ErrorType.NotFound;
            else if (errors.Any(e => e.Type == ErrorType.Forbidden))
                errorType = ErrorType.Forbidden;
            else if (errors.Any(e => e.Type == ErrorType.Unauthorized))
                errorType = ErrorType.Unauthorized;

            List<ErrorDetail> errorDetails = errors.Select(e => new ErrorDetail
            {
                Code = e.code,
                Message = e.Name,
                Field = e.Field
            }).ToList();

            return ApiProblemDetailsFactory.Create(
                GetStatusCode(errorType),
                GetTitle(errorType),
                errorDetails,
                HttpContext?.Request.Path);
        }

        private static int GetStatusCode(ErrorType errorType) =>
            errorType switch
            {
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.BadRequest => StatusCodes.Status400BadRequest,
                _ => StatusCodes.Status400BadRequest
            };

        private static string GetTitle(ErrorType errorType) =>
            errorType switch
            {
                ErrorType.NotFound => "Resource Not Found",
                ErrorType.Unauthorized => "Unauthorized",
                ErrorType.Forbidden => "Forbidden",
                ErrorType.Conflict => "Conflict",
                ErrorType.BadRequest => "Bad Request",
                _ => "Bad Request"
            };
    }
}
