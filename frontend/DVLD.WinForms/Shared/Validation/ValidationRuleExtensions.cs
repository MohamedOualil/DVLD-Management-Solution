#nullable enable
using DVLD.Contracts.Validation;
using FluentValidation;

namespace DVLD.WinForms.Shared.Validation
{
    public static class ValidationRuleExtensions
    {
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
    }
}
