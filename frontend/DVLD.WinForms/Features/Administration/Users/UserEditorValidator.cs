#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.Validation;
using FluentValidation;
using System;

namespace DVLD.WinForms.Features.Administration.Users
{
    public sealed class UserPersonLookupValidator : AbstractValidator<UserPersonLookupData>
    {
        public UserPersonLookupValidator()
        {
            RuleFor(x => x.Query)
                .Must(q => !string.IsNullOrWhiteSpace(q))
                .WithErrorCode("Person.LookupQueryRequired")
                .WithMessage("Enter a Person ID or National No to locate a citizen.")
                .OverridePropertyName("PersonId");
        }
    }

    public sealed class UserEditorCreateValidator : AbstractValidator<UserEditorCreateData>
    {
        public UserEditorCreateValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.PersonId)
                .GreaterThan(0)
                .WithErrorCode("Person.LinkedPersonRequired")
                .WithMessage("Link a valid citizen record using Find Citizen first.");

            RuleFor(x => x.Username)
                .Must(v => !string.IsNullOrWhiteSpace(v))
                .WithErrorCode("User.UsernameRequired")
                .WithMessage("Username is required.")
                .Must(v => v!.Trim().Length <= SharedValidationRules.MaxUsernameLength)
                .WithErrorCode("User.UsernameTooLong")
                .WithMessage($"Username cannot exceed {SharedValidationRules.MaxUsernameLength} characters.");

            RuleFor(x => x.Password)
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
                .Must((input, confirm) => string.IsNullOrEmpty(input.Password) ||
                                          string.Equals(input.Password, confirm, StringComparison.Ordinal))
                .WithErrorCode("User.PasswordConfirmationMismatch")
                .WithMessage("New password and confirmation do not match.");
        }
    }

    public sealed class UserEditorEditValidator : AbstractValidator<UserEditorEditData>
    {
        public UserEditorEditValidator()
        {
            RuleFor(x => x)
                .Must(x => !x.IsSelfEdit || (x.SelectedRole == Role.Admin && x.IsActive))
                .WithErrorCode("User.SelfModificationBlocked")
                .WithMessage("You cannot demote or deactivate your own signed-in administrator account.");
        }
    }
}
