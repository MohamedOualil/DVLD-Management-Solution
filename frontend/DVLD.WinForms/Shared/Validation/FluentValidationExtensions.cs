#nullable enable
using DVLD.Contracts.Validation;
using FluentValidation;
using System;
using System.Globalization;
using System.Linq;

namespace DVLD.WinForms.Shared.Validation
{
    public static class FluentValidationExtensions
    {
        public static ValidationResult ToValidationResult(this FluentValidation.Results.ValidationResult result)
        {
            if (result.IsValid)
                return ValidationResult.Success();

            return ValidationResult.Failure(result.Errors.Select(failure => new ValidationError(
                string.IsNullOrWhiteSpace(failure.ErrorCode) ? $"Validation.{failure.PropertyName}" : failure.ErrorCode,
                failure.ErrorMessage,
                string.IsNullOrWhiteSpace(failure.PropertyName) ? null : failure.PropertyName)));
        }

        public static IRuleBuilderOptions<T, string?> MustBeValidOptionalPersonName<T>(
            this IRuleBuilder<T, string?> ruleBuilder,
            string fieldDisplayName,
            string errorCodePrefix) =>
            ruleBuilder
                .Must(v => string.IsNullOrWhiteSpace(v) || v.Trim().Length <= SharedValidationRules.MaxNameLength)
                .WithErrorCode($"{errorCodePrefix}TooLong")
                .WithMessage($"{fieldDisplayName} cannot exceed {SharedValidationRules.MaxNameLength} characters.")
                .Must(SharedValidationRules.IsValidPersonName)
                .WithErrorCode($"{errorCodePrefix}InvalidFormat")
                .WithMessage($"{fieldDisplayName} may only contain letters, spaces, hyphens, or apostrophes.");

        public static IRuleBuilderOptions<T, string?> MustBeValidRequiredPersonName<T>(
            this IRuleBuilder<T, string?> ruleBuilder,
            string fieldDisplayName,
            string errorCodePrefix) =>
            ruleBuilder
                .Must(v => !string.IsNullOrWhiteSpace(v))
                .WithErrorCode($"{errorCodePrefix}Required")
                .WithMessage($"{fieldDisplayName} is required.")
                .Must(v => v!.Trim().Length is >= SharedValidationRules.MinRequiredNameLength and <= SharedValidationRules.MaxNameLength)
                .WithErrorCode($"{errorCodePrefix}InvalidLength")
                .WithMessage($"{fieldDisplayName} must be between {SharedValidationRules.MinRequiredNameLength} and {SharedValidationRules.MaxNameLength} characters.")
                .Must(SharedValidationRules.IsValidPersonName)
                .WithErrorCode($"{errorCodePrefix}InvalidFormat")
                .WithMessage($"{fieldDisplayName} may only contain letters, spaces, hyphens, or apostrophes.");

        public static bool TryParseStrictNonNegativeDecimal(string? rawValue, out decimal parsedValue)
        {
            const NumberStyles strictStyles =
                NumberStyles.AllowLeadingWhite |
                NumberStyles.AllowTrailingWhite |
                NumberStyles.AllowDecimalPoint;

            if (decimal.TryParse(rawValue, strictStyles, CultureInfo.InvariantCulture, out parsedValue) && parsedValue >= 0m)
                return true;

            parsedValue = 0m;
            return false;
        }
    }
}

