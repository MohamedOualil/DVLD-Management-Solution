using DVLD.Contracts.Auth;
using DVLD.Contracts.Users;
using FluentValidation;

namespace DVLD.Contracts.Validation
{
    public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
    {
        public LoginRequestValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithErrorCode("User.UsernameRequired").WithMessage("Username is required.");

            RuleFor(x => x.Password)
                .NotEmpty().WithErrorCode("User.PasswordRequired").WithMessage("Password is required.");
        }
    }

    public sealed class CreateUserRequestValidator : AbstractValidator<CreateUserRequest>
    {
        public CreateUserRequestValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.PersonId)
                .GreaterThan(0).WithErrorCode("Person.InvalidId").WithMessage("Please link a valid citizen record.");

            RuleFor(x => x.Username)
                .NotEmpty().WithErrorCode("User.UsernameRequired").WithMessage("Username is required.")
                .MaximumLength(SharedValidationRules.MaxUsernameLength)
                .WithErrorCode("User.UsernameTooLong")
                .WithMessage($"Username cannot exceed {SharedValidationRules.MaxUsernameLength} characters.");

            RuleFor(x => x.Password)
                .NotEmpty().WithErrorCode("User.PasswordRequired").WithMessage("Password is required.")
                .MinimumLength(SharedValidationRules.MinPasswordLength)
                .WithErrorCode("User.PasswordTooShort")
                .WithMessage($"Password must be at least {SharedValidationRules.MinPasswordLength} characters long.");
        }
    }

    public sealed class ChangePasswordRequestValidator : AbstractValidator<ChangePasswordRequest>
    {
        public ChangePasswordRequestValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithErrorCode("User.NewPasswordRequired").WithMessage("A new password is required.")
                .MinimumLength(SharedValidationRules.MinPasswordLength)
                .WithErrorCode("User.PasswordTooShort")
                .WithMessage($"Password must be at least {SharedValidationRules.MinPasswordLength} characters long.");
        }
    }
}

