using DVLD.Application.Common.Validation;
using DVLD.Domain.Common;
using FluentValidation;

namespace DVLD.Application.Users.UpdateUser
{
    public sealed class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
    {
        public UpdateUserCommandValidator()
        {
            RuleFor(x => x.UserId)
                .GreaterThan(0).WithError(DomainErrors.erUser.InvalidId);

            RuleFor(x => x.Role)
                .IsInEnum().WithError(DomainErrors.erUser.RolesRequired);
        }
    }
}
