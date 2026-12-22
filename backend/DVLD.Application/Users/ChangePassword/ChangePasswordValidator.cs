using DVLD.Application.Common.Validation;
using DVLD.Domain.Common;
using FluentValidation;

namespace DVLD.Application.Users.ChangePassword
{
    public sealed class ChangePasswordValidator : AbstractValidator<ChangePasswordCommand>
    {
        public ChangePasswordValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.UserId)
                .GreaterThan(0).WithError(DomainErrors.erUser.InvalidId);

            RuleFor(x => x.NewPassword)
                .NotEmpty().WithError(DomainErrors.erUser.NewPassword)
                .MinimumLength(6).WithError(DomainErrors.erUser.PasswordTooShort);
        }
    }
}
