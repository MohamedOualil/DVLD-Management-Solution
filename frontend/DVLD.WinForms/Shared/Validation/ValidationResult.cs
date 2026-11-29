#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace DVLD.WinForms.Shared.Validation
{
    public sealed record ValidationError(string Code, string Message, string? Field = null)
    {
        public override string ToString() => Message;
    }

    public sealed record ValidationResult
    {
        public bool IsValid { get; }
        public IReadOnlyList<ValidationError> Errors { get; }

        public ValidationError? Error => Errors.Count > 0 ? Errors[0] : null;
        public string? ErrorMessage => Error?.Message;

        private ValidationResult(bool isValid, IReadOnlyList<ValidationError> errors)
        {
            IsValid = isValid;
            Errors = errors;
        }

        public static ValidationResult Success() => new(true, Array.Empty<ValidationError>());

        public static ValidationResult Failure(ValidationError error)
        {
            ArgumentNullException.ThrowIfNull(error);
            return new(false, new[] { error });
        }

        public static ValidationResult Failure(IEnumerable<ValidationError> errors)
        {
            ArgumentNullException.ThrowIfNull(errors);
            ValidationError[] materialized = errors.Where(e => e is not null).ToArray();
            return materialized.Length == 0
                ? Success()
                : new(false, materialized);
        }

        public static ValidationResult Combine(params ValidationResult[] results)
        {
            var collected = new List<ValidationError>();
            foreach (ValidationResult result in results)
            {
                if (!result.IsValid)
                    collected.AddRange(result.Errors);
            }

            return collected.Count == 0
                ? Success()
                : new(false, collected);
        }

        public (Dictionary<string, string> FieldErrors, List<string> GlobalErrors) PartitionByField()
        {
            var fieldErrors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var globalErrors = new List<string>();

            foreach (ValidationError error in Errors)
            {
                if (!string.IsNullOrWhiteSpace(error.Field))
                {
                    fieldErrors.TryAdd(error.Field, error.Message);
                }
                else if (!string.IsNullOrWhiteSpace(error.Message))
                {
                    globalErrors.Add(error.Message);
                }
            }

            return (fieldErrors, globalErrors);
        }
    }
}
