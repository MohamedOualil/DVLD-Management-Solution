using DVLD.Application.Common.Validation;
using DVLD.Domain.Common;
using FluentValidation;

namespace DVLD.Application.Users.Login
{
    public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            RuleFor(x => x.Username)
                .NotEmpty().WithError(DomainErrors.erUser.UserNameRequired);

            RuleFor(x => x.Password)
                .NotEmpty().WithError(DomainErrors.erUser.PasswordRequired);
        }
    }
}
