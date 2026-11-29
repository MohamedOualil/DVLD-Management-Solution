#nullable enable
using DVLD.Contracts.Auth;
using DVLD.WinForms.Shared.Base;
using System;

namespace DVLD.WinForms.Shared.Validation
{
    public static class ValidationErrorDispatcher
    {
        public static void Apply(
            IFormErrorDisplay display,
            FormErrorSet errors,
            string actionVerb = "saving")
        {
            ArgumentNullException.ThrowIfNull(display);
            ArgumentNullException.ThrowIfNull(errors);

            display.ApplyErrors(errors, actionVerb);
        }

        public static void Apply(
            IFormErrorDisplay display,
            FluentValidation.Results.ValidationResult validation,
            string fallbackMessage = "Please review the form and try again.",
            string actionVerb = "saving")
        {
            ArgumentNullException.ThrowIfNull(display);
            ArgumentNullException.ThrowIfNull(validation);

            display.ApplyErrors(FormErrorSet.FromFluentValidation(validation, fallbackMessage), actionVerb);
        }

        public static void Apply(
            IFormErrorDisplay display,
            ValidationResult validation,
            string fallbackMessage = "Please review the form and try again.",
            string actionVerb = "saving")
        {
            ArgumentNullException.ThrowIfNull(display);
            ArgumentNullException.ThrowIfNull(validation);

            display.ApplyErrors(FormErrorSet.FromValidationResult(validation, fallbackMessage), actionVerb);
        }

        public static void Apply(
            IFormErrorDisplay display,
            ErrorResponse? errorResponse,
            string fallbackMessage,
            string actionVerb = "saving")
        {
            ArgumentNullException.ThrowIfNull(display);

            display.ApplyErrors(ApiErrorMapper.Map(errorResponse, fallbackMessage), actionVerb);
        }
    }
}
