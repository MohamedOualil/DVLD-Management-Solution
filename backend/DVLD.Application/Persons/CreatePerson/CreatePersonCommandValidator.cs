using DVLD.Application.Common.Validation;
using DVLD.Domain.Common;
using FluentValidation;

namespace DVLD.Application.Persons.CreatePerson
{
    public sealed class CreatePersonCommandValidator : AbstractValidator<CreatePersonCommand>
    {
        public CreatePersonCommandValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.FirstName)
                .NotEmpty().WithError(DomainErrors.erPerson.FirstNameRequired)
                .MaximumLength(20).WithError(DomainErrors.erPerson.FieldTooLong)
                .MustBeValidPersonName().WithErrorCode("Person.FirstNameInvalidFormat")
                .WithMessage("First Name may only contain letters, spaces, hyphens, or apostrophes.");

            RuleFor(x => x.SecondName)
                .MaximumLength(20).WithError(DomainErrors.erPerson.FieldTooLong)
                .MustBeValidPersonName().WithErrorCode("Person.SecondNameInvalidFormat")
                .WithMessage("Second Name may only contain letters, spaces, hyphens, or apostrophes.")
                .When(x => !string.IsNullOrWhiteSpace(x.SecondName));

            RuleFor(x => x.ThirdName)
                .MaximumLength(20).WithError(DomainErrors.erPerson.FieldTooLong)
                .MustBeValidPersonName().WithErrorCode("Person.ThirdNameInvalidFormat")
                .WithMessage("Third Name may only contain letters, spaces, hyphens, or apostrophes.")
                .When(x => !string.IsNullOrWhiteSpace(x.ThirdName));

            RuleFor(x => x.LastName)
                .NotEmpty().WithError(DomainErrors.erPerson.LastNameRequired)
                .MaximumLength(20).WithError(DomainErrors.erPerson.FieldTooLong)
                .MustBeValidPersonName().WithErrorCode("Person.LastNameInvalidFormat")
                .WithMessage("Last Name may only contain letters, spaces, hyphens, or apostrophes.");

            RuleFor(x => x.NationalNo)
                .NotEmpty().WithError(DomainErrors.erPerson.NationalNoRequired)
                .MaximumLength(10).WithError(DomainErrors.erPerson.InvalidNationalId)
                .MustBeValidNationalNo().WithError(DomainErrors.erPerson.InvalidNationalId);

            RuleFor(x => x.Gender)
                .Must(g => g is 1 or 2).WithError(DomainErrors.erPerson.InvalidGender);

            RuleFor(x => x.DateOfBirth)
                .MustBeValidDateOfBirth();

            RuleFor(x => x.Email)
                .MaximumLength(150).WithError(DomainErrors.erPerson.InvalidEmail)
                .MustBeValidEmail().WithError(DomainErrors.erPerson.InvalidEmail)
                .When(x => !string.IsNullOrWhiteSpace(x.Email));

            RuleFor(x => x.Phone)
                .NotEmpty().WithError(DomainErrors.erPerson.PhoneRequired)
                .MaximumLength(20).WithError(DomainErrors.erPerson.InvalidPhone)
                .MustBeValidPhone().WithError(DomainErrors.erPerson.InvalidPhone);

            RuleFor(x => x.Street)
                .NotEmpty().WithError(DomainErrors.erPerson.StreetRequired)
                .MaximumLength(100).WithError(DomainErrors.erPerson.FieldTooLong);

            RuleFor(x => x.City)
                .NotEmpty().WithError(DomainErrors.erPerson.CityRequired)
                .MaximumLength(100).WithError(DomainErrors.erPerson.FieldTooLong);

            RuleFor(x => x.State)
                .NotEmpty().WithError(DomainErrors.erPerson.StateRequired)
                .MaximumLength(100).WithError(DomainErrors.erPerson.FieldTooLong);

            RuleFor(x => x.NationalityCountryId)
                .GreaterThan(0).WithError(DomainErrors.erPerson.AddressCountryRequired);

            RuleFor(x => x.ZipCode)
                .NotEmpty().WithError(DomainErrors.erPerson.ZipCodeRequired)
                .Must(z => z.Trim().Length == 5).WithError(DomainErrors.erPerson.InvalidZipCode);
        }
    }
}
