using DVLD.Application.Common.Validation;
using DVLD.Domain.Common;
using FluentValidation;

namespace DVLD.Application.Users.AddUser
{
    public sealed class AddUserCommandValidator : AbstractValidator<AddUserCommand>
    {
        public AddUserCommandValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.PersonId)
                .GreaterThan(0).WithError(DomainErrors.erPerson.InvalidId);

            RuleFor(x => x.UserName)
                .NotEmpty().WithError(DomainErrors.erUser.UserNameRequired)
                .MaximumLength(20).WithError(DomainErrors.erPerson.FieldTooLong);

            RuleFor(x => x.Password)
                .NotEmpty().WithError(DomainErrors.erUser.PasswordRequired)
                .MinimumLength(6).WithError(DomainErrors.erUser.PasswordTooShort);

            RuleFor(x => x.Roles)
                .IsInEnum().WithError(DomainErrors.erUser.RolesRequired);
        }
    }
}
