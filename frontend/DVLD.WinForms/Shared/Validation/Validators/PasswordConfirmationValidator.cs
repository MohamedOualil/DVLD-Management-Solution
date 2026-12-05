#nullable enable
using DVLD.Contracts.Validation;
using FluentValidation;
using System;

namespace DVLD.WinForms.Shared.Validation.Validators
{
    public sealed record PasswordConfirmationInput(
        string? CurrentPassword,
        string NewPassword,
        string ConfirmPassword,
        bool RequireCurrentPassword);

    public sealed class PasswordConfirmationValidator : AbstractValidator<PasswordConfirmationInput>
    {
        public PasswordConfirmationValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.CurrentPassword)
                .Must(v => !string.IsNullOrWhiteSpace(v))
                .WithErrorCode("User.CurrentPasswordRequired")
                .WithMessage("Your current password is required.")
                .When(x => x.RequireCurrentPassword);

            RuleFor(x => x.NewPassword)
                .Must(v => !string.IsNullOrWhiteSpace(v))
                .WithErrorCode("User.PasswordRequired")
                .WithMessage("Password is required.")
                .MinimumLength(SharedValidationRules.MinPasswordLength)
                .WithErrorCode("User.PasswordTooShort")
                .WithMessage($"Password must be at least {SharedValidationRules.MinPasswordLength} characters long.");

            RuleFor(x => x.ConfirmPassword)
                .Must(v => !string.IsNullOrWhiteSpace(v))
                .WithErrorCode("User.ConfirmPasswordRequired")
                .WithMessage("Please confirm your password.")
                .Must((input, confirm) => string.IsNullOrEmpty(input.NewPassword) ||
                                          string.Equals(input.NewPassword, confirm, StringComparison.Ordinal))
                .WithErrorCode("User.PasswordConfirmationMismatch")
                .WithMessage("New password and confirmation do not match.");
        }
    }
}
