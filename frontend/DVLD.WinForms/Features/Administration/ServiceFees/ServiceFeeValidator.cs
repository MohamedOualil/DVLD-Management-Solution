#nullable enable
using DVLD.Contracts.Enums;
using DVLD.WinForms.Shared.Validation;
using FluentValidation;

namespace DVLD.WinForms.Features.Administration.ServiceFees
{
    public sealed class ServiceFeeValidator : AbstractValidator<ServiceFeeData>
    {
        public ServiceFeeValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.Title)
                .Must(v => !string.IsNullOrWhiteSpace(v))
                .WithErrorCode("Fees.TitleRequired")
                .WithMessage("Display title cannot be empty.")
                .Must(v => v!.Trim().Length <= 100)
                .WithErrorCode("Fees.TitleTooLong")
                .WithMessage("Display title cannot exceed 100 characters.");

            RuleFor(x => x.Amount)
                .Must(v => FluentValidationExtensions.TryParseStrictNonNegativeDecimal(v, out _))
                .WithErrorCode("Fees.InvalidAmount")
                .WithMessage("Enter a valid non-negative decimal amount (for example 15.00).");

            RuleFor(x => x.Description)
                .Must(v => string.IsNullOrWhiteSpace(v) || v.Trim().Length <= 500)
                .WithErrorCode("Fees.DescriptionTooLong")
                .WithMessage("Description cannot exceed 500 characters.")
                .When(x => x.Category == FeeCategory.TestExam);
        }
    }
}
