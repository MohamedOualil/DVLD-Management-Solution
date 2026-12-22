using DVLD.Domain.Common;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;

namespace DVLD.Application.Common.Behaviors
{
    public sealed class ValidationBehavior<TRequest, TResponse>(
        IEnumerable<IValidator<TRequest>> validators)
        : IPipelineBehavior<TRequest, TResponse>
        where TRequest : notnull
        where TResponse : Result
    {
        private static readonly ConcurrentDictionary<Type, Func<IReadOnlyList<Error>, object>> FailureFactories = new();

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            if (!validators.Any())
                return await next();

            var context = new ValidationContext<TRequest>(request);
            ValidationResult[] results = await Task.WhenAll(
                validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            List<Error> errors = results
                .SelectMany(r => r.Errors)
                .Where(f => f is not null)
                .DistinctBy(f => (f.PropertyName, f.ErrorCode, f.ErrorMessage))
                .Select(MapToDomainError)
                .ToList();

            if (errors.Count == 0)
                return await next();

            return CreateFailureResult(errors);
        }

        private static Error MapToDomainError(ValidationFailure failure)
        {
            string code = string.IsNullOrWhiteSpace(failure.ErrorCode)
                ? $"Validation.{failure.PropertyName}"
                : failure.ErrorCode;

            string? field = string.IsNullOrWhiteSpace(failure.PropertyName)
                ? null
                : failure.PropertyName;

            return new Error(code, failure.ErrorMessage, ErrorType.BadRequest, field);
        }

        private static TResponse CreateFailureResult(IReadOnlyList<Error> errors)
        {
            if (typeof(TResponse) == typeof(Result))
                return (TResponse)Result.Failure(errors);

            Func<IReadOnlyList<Error>, object> factory = FailureFactories.GetOrAdd(
                typeof(TResponse),
                static responseType =>
                {
                    MethodInfo? failureMethod = responseType.GetMethod(
                        nameof(Result<object>.Failure),
                        BindingFlags.Public | BindingFlags.Static,
                        binder: null,
                        types: [typeof(IReadOnlyList<Error>)],
                        modifiers: null);

                    if (failureMethod is null)
                        throw new InvalidOperationException($"Type '{responseType.FullName}' does not define static Failure(IReadOnlyList<Error>).");

                    ParameterExpression param = Expression.Parameter(typeof(IReadOnlyList<Error>), "errors");
                    UnaryExpression body = Expression.Convert(Expression.Call(failureMethod, param), typeof(object));
                    return Expression.Lambda<Func<IReadOnlyList<Error>, object>>(body, param).Compile();
                });

            return (TResponse)factory(errors);
        }
    }
}

