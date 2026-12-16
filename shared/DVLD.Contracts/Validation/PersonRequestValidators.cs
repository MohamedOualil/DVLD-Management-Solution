using DVLD.Contracts.Enums;
using DVLD.Contracts.Persons;
using FluentValidation;
using System;

namespace DVLD.Contracts.Validation
{
    public sealed class CreatePersonRequestValidator : AbstractValidator<CreatePersonRequest>
    {
        public CreatePersonRequestValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.FirstName)
                .NotEmpty().WithErrorCode("Person.FirstNameRequired").WithMessage("First Name is required.")
                .Length(SharedValidationRules.MinRequiredNameLength, SharedValidationRules.MaxNameLength)
                .WithErrorCode("Person.FirstNameInvalidLength")
                .WithMessage($"First Name must be between {SharedValidationRules.MinRequiredNameLength} and {SharedValidationRules.MaxNameLength} characters.")
                .MustBeValidPersonName()
                .WithErrorCode("Person.FirstNameInvalidFormat")
                .WithMessage("First Name may only contain letters, spaces, hyphens, or apostrophes.");

            RuleFor(x => x.SecondName)
                .MaximumLength(SharedValidationRules.MaxNameLength)
                .WithErrorCode("Person.SecondNameTooLong")
                .WithMessage($"Second Name cannot exceed {SharedValidationRules.MaxNameLength} characters.")
                .MustBeValidPersonName()
                .WithErrorCode("Person.SecondNameInvalidFormat")
                .WithMessage("Second Name may only contain letters, spaces, hyphens, or apostrophes.")
                .When(x => !string.IsNullOrWhiteSpace(x.SecondName));

            RuleFor(x => x.ThirdName)
                .MaximumLength(SharedValidationRules.MaxNameLength)
                .WithErrorCode("Person.ThirdNameTooLong")
                .WithMessage($"Third Name cannot exceed {SharedValidationRules.MaxNameLength} characters.")
                .MustBeValidPersonName()
                .WithErrorCode("Person.ThirdNameInvalidFormat")
                .WithMessage("Third Name may only contain letters, spaces, hyphens, or apostrophes.")
                .When(x => !string.IsNullOrWhiteSpace(x.ThirdName));

            RuleFor(x => x.LastName)
                .NotEmpty().WithErrorCode("Person.LastNameRequired").WithMessage("Last Name is required.")
                .Length(SharedValidationRules.MinRequiredNameLength, SharedValidationRules.MaxNameLength)
                .WithErrorCode("Person.LastNameInvalidLength")
                .WithMessage($"Last Name must be between {SharedValidationRules.MinRequiredNameLength} and {SharedValidationRules.MaxNameLength} characters.")
                .MustBeValidPersonName()
                .WithErrorCode("Person.LastNameInvalidFormat")
                .WithMessage("Last Name may only contain letters, spaces, hyphens, or apostrophes.");

            RuleFor(x => x.NationalNo)
                .NotEmpty().WithErrorCode("Person.NationalNoRequired").WithMessage("National No is required.")
                .MustBeValidNationalNo()
                .WithErrorCode("Person.InvalidNationalId")
                .WithMessage("National No must be 2-20 characters (letters, numbers, or hyphens) and include at least one letter.");

            RuleFor(x => x.DateOfBirth)
                .MustBeValidDateOfBirth();

            RuleFor(x => x.Gender)
                .Must(g => g is >= byte.MinValue and <= byte.MaxValue && Enum.IsDefined((Gender)(byte)g))
                .WithErrorCode("Person.InvalidGender")
                .WithMessage("Please select a valid gender.");

            RuleFor(x => x.Phone)
                .NotEmpty().WithErrorCode("Person.PhoneRequired").WithMessage("Phone number is required.")
                .MustBeValidPhone()
                .WithErrorCode("Person.InvalidPhone")
                .WithMessage("Phone number must contain 7 to 15 digits (optional +, spaces, dashes, or parentheses).");

            RuleFor(x => x.Email)
                .MaximumLength(SharedValidationRules.MaxEmailLength)
                .WithErrorCode("Person.InvalidEmail")
                .WithMessage($"Email cannot exceed {SharedValidationRules.MaxEmailLength} characters.")
                .MustBeValidEmail()
                .WithErrorCode("Person.InvalidEmail")
                .WithMessage("Please enter a valid email address (e.g., name@example.com).")
                .When(x => !string.IsNullOrWhiteSpace(x.Email));

            RuleFor(x => x.City)
                .NotEmpty().WithErrorCode("Person.CityRequired").WithMessage("City is required.")
                .MaximumLength(SharedValidationRules.MaxAddressPartLength)
                .WithErrorCode("Person.CityTooLong")
                .WithMessage($"City cannot exceed {SharedValidationRules.MaxAddressPartLength} characters.");

            RuleFor(x => x.Street)
                .NotEmpty().WithErrorCode("Person.StreetRequired").WithMessage("Street address is required.")
                .MaximumLength(SharedValidationRules.MaxAddressPartLength)
                .WithErrorCode("Person.StreetTooLong")
                .WithMessage($"Street address cannot exceed {SharedValidationRules.MaxAddressPartLength} characters.");

            RuleFor(x => x.State)
                .NotEmpty().WithErrorCode("Person.StateRequired").WithMessage("State/Province is required.")
                .MaximumLength(SharedValidationRules.MaxAddressPartLength)
                .WithErrorCode("Person.FieldTooLong")
                .WithMessage($"State/Province cannot exceed {SharedValidationRules.MaxAddressPartLength} characters.");

            RuleFor(x => x.ZipCode)
                .NotEmpty().WithErrorCode("Person.ZipCodeRequired").WithMessage("Zip/Postal code is required.")
                .Must(z => z.Trim().Length == SharedValidationRules.ZipCodeLength)
                .WithErrorCode("Person.InvalidZipCode")
                .WithMessage("The Zip/Postal code format is invalid.");

            RuleFor(x => x.CountryId)
                .GreaterThan(0).WithErrorCode("Person.AddressCountryRequired").WithMessage("Please select a valid country.");
        }
    }

    public sealed class UpdatePersonRequestValidator : AbstractValidator<UpdatePersonRequest>
    {
        public UpdatePersonRequestValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Id)
                .GreaterThan(0).WithErrorCode("Person.InvalidId").WithMessage("The selected person could not be identified.");

            RuleFor(x => x.FirstName)
                .NotEmpty().WithErrorCode("Person.FirstNameRequired").WithMessage("First Name is required.")
                .Length(SharedValidationRules.MinRequiredNameLength, SharedValidationRules.MaxNameLength)
                .WithErrorCode("Person.FirstNameInvalidLength")
                .WithMessage($"First Name must be between {SharedValidationRules.MinRequiredNameLength} and {SharedValidationRules.MaxNameLength} characters.")
                .MustBeValidPersonName()
                .WithErrorCode("Person.FirstNameInvalidFormat")
                .WithMessage("First Name may only contain letters, spaces, hyphens, or apostrophes.");

            RuleFor(x => x.SecondName)
                .MaximumLength(SharedValidationRules.MaxNameLength)
                .WithErrorCode("Person.SecondNameTooLong")
                .WithMessage($"Second Name cannot exceed {SharedValidationRules.MaxNameLength} characters.")
                .MustBeValidPersonName()
                .WithErrorCode("Person.SecondNameInvalidFormat")
                .WithMessage("Second Name may only contain letters, spaces, hyphens, or apostrophes.")
                .When(x => !string.IsNullOrWhiteSpace(x.SecondName));

            RuleFor(x => x.ThirdName)
                .MaximumLength(SharedValidationRules.MaxNameLength)
                .WithErrorCode("Person.ThirdNameTooLong")
                .WithMessage($"Third Name cannot exceed {SharedValidationRules.MaxNameLength} characters.")
                .MustBeValidPersonName()
                .WithErrorCode("Person.ThirdNameInvalidFormat")
                .WithMessage("Third Name may only contain letters, spaces, hyphens, or apostrophes.")
                .When(x => !string.IsNullOrWhiteSpace(x.ThirdName));

            RuleFor(x => x.LastName)
                .NotEmpty().WithErrorCode("Person.LastNameRequired").WithMessage("Last Name is required.")
                .Length(SharedValidationRules.MinRequiredNameLength, SharedValidationRules.MaxNameLength)
                .WithErrorCode("Person.LastNameInvalidLength")
                .WithMessage($"Last Name must be between {SharedValidationRules.MinRequiredNameLength} and {SharedValidationRules.MaxNameLength} characters.")
                .MustBeValidPersonName()
                .WithErrorCode("Person.LastNameInvalidFormat")
                .WithMessage("Last Name may only contain letters, spaces, hyphens, or apostrophes.");

            RuleFor(x => x.DateOfBirth)
                .MustBeValidDateOfBirth();

            RuleFor(x => x.Gender)
                .Must(g => g is >= byte.MinValue and <= byte.MaxValue && Enum.IsDefined((Gender)(byte)g))
                .WithErrorCode("Person.InvalidGender")
                .WithMessage("Please select a valid gender.");

            RuleFor(x => x.Phone)
                .NotEmpty().WithErrorCode("Person.PhoneRequired").WithMessage("Phone number is required.")
                .MustBeValidPhone()
                .WithErrorCode("Person.InvalidPhone")
                .WithMessage("Phone number must contain 7 to 15 digits (optional +, spaces, dashes, or parentheses).");

            RuleFor(x => x.Email)
                .MaximumLength(SharedValidationRules.MaxEmailLength)
                .WithErrorCode("Person.InvalidEmail")
                .WithMessage($"Email cannot exceed {SharedValidationRules.MaxEmailLength} characters.")
                .MustBeValidEmail()
                .WithErrorCode("Person.InvalidEmail")
                .WithMessage("Please enter a valid email address (e.g., name@example.com).")
                .When(x => !string.IsNullOrWhiteSpace(x.Email));

            RuleFor(x => x.City)
                .NotEmpty().WithErrorCode("Person.CityRequired").WithMessage("City is required.")
                .MaximumLength(SharedValidationRules.MaxAddressPartLength)
                .WithErrorCode("Person.CityTooLong")
                .WithMessage($"City cannot exceed {SharedValidationRules.MaxAddressPartLength} characters.");

            RuleFor(x => x.Street)
                .NotEmpty().WithErrorCode("Person.StreetRequired").WithMessage("Street address is required.")
                .MaximumLength(SharedValidationRules.MaxAddressPartLength)
                .WithErrorCode("Person.StreetTooLong")
                .WithMessage($"Street address cannot exceed {SharedValidationRules.MaxAddressPartLength} characters.");

            RuleFor(x => x.State)
                .NotEmpty().WithErrorCode("Person.StateRequired").WithMessage("State/Province is required.")
                .MaximumLength(SharedValidationRules.MaxAddressPartLength)
                .WithErrorCode("Person.FieldTooLong")
                .WithMessage($"State/Province cannot exceed {SharedValidationRules.MaxAddressPartLength} characters.");

            RuleFor(x => x.ZipCode)
                .NotEmpty().WithErrorCode("Person.ZipCodeRequired").WithMessage("Zip/Postal code is required.")
                .Must(z => z.Trim().Length == SharedValidationRules.ZipCodeLength)
                .WithErrorCode("Person.InvalidZipCode")
                .WithMessage("The Zip/Postal code format is invalid.");

            RuleFor(x => x.AddressCountryId)
                .GreaterThan(0).WithErrorCode("Person.AddressCountryRequired").WithMessage("Please select a valid country.");
        }
    }
}

