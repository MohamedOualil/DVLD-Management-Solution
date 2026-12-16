#nullable enable
using DVLD.Contracts.Validation;
using DVLD.WinForms.Shared.Validation;
using FluentValidation;

namespace DVLD.WinForms.Features.Settings
{
    public sealed class ProfileSettingsValidator : AbstractValidator<OperatorProfileData>
    {
        public ProfileSettingsValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.FirstName).MustBeValidRequiredPersonName("First Name", "Person.FirstName");
            RuleFor(x => x.SecondName).MustBeValidOptionalPersonName("Second Name", "Person.SecondName");
            RuleFor(x => x.ThirdName).MustBeValidOptionalPersonName("Third Name", "Person.ThirdName");
            RuleFor(x => x.LastName).MustBeValidRequiredPersonName("Last Name", "Person.LastName");

            RuleFor(x => x.Phone)
                .Must(v => !string.IsNullOrWhiteSpace(v))
                .WithErrorCode("Person.PhoneRequired")
                .WithMessage("Phone number is required.")
                .MustBeValidPhone()
                .WithErrorCode("Person.InvalidPhone")
                .WithMessage("Phone number must contain 7 to 15 digits (optional +, spaces, dashes, or parentheses).");

            RuleFor(x => x.Email)
                .MustBeValidEmail()
                .WithErrorCode("Person.InvalidEmail")
                .WithMessage("Please enter a valid email address (e.g., name@example.com).")
                .When(x => !string.IsNullOrWhiteSpace(x.Email));

            RuleFor(x => x.City)
                .Must(v => !string.IsNullOrWhiteSpace(v))
                .WithErrorCode("Person.CityRequired")
                .WithMessage("City is required.")
                .Must(v => v!.Trim().Length <= SharedValidationRules.MaxAddressPartLength)
                .WithErrorCode("Person.CityTooLong")
                .WithMessage($"City cannot exceed {SharedValidationRules.MaxAddressPartLength} characters.");

            RuleFor(x => x.State)
                .Must(v => !string.IsNullOrWhiteSpace(v))
                .WithErrorCode("Person.StateRequired")
                .WithMessage("State / Province is required.")
                .Must(v => v!.Trim().Length <= SharedValidationRules.MaxAddressPartLength)
                .WithErrorCode("Person.StateTooLong")
                .WithMessage($"State / Province cannot exceed {SharedValidationRules.MaxAddressPartLength} characters.");

            RuleFor(x => x.Street)
                .Must(v => !string.IsNullOrWhiteSpace(v))
                .WithErrorCode("Person.StreetRequired")
                .WithMessage("Street address is required.")
                .Must(v => v!.Trim().Length <= SharedValidationRules.MaxAddressPartLength)
                .WithErrorCode("Person.StreetTooLong")
                .WithMessage($"Street address cannot exceed {SharedValidationRules.MaxAddressPartLength} characters.");
        }
    }
}
