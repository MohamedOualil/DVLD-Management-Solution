#nullable enable
using DVLD.WinForms.Shared.Helpers;
using FluentValidation;

namespace DVLD.WinForms.Features.Licenses.DetainRelease
{
    public sealed record DetainLicenseData(string FineFees, string Notes);

    public sealed class DetainLicenseValidator : AbstractValidator<DetainLicenseData>
    {
        public DetainLicenseValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.FineFees)
                .Must(v => DecimalInputParser.TryParseNonNegative(v, out _))
                .WithErrorCode("Detain.FineAmountInvalid")
                .WithMessage("Enter a valid numeric fine amount.")
                .Must(v => DecimalInputParser.TryParseNonNegative(v, out decimal amount) && amount > 0m)
                .WithErrorCode("Detain.FineAmountNonPositive")
                .WithMessage("Fine amount must be greater than zero.");
        }
    }
}
