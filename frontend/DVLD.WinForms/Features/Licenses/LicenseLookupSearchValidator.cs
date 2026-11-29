#nullable enable
using FluentValidation;

namespace DVLD.WinForms.Features.Licenses;

public sealed record LicenseLookupSearchData(string LicenseIdText);

public sealed class LicenseLookupSearchValidator : AbstractValidator<LicenseLookupSearchData>
{
    public LicenseLookupSearchValidator()
    {
        RuleFor(x => x.LicenseIdText)
            .Must(text => int.TryParse(text?.Trim(), out int licenseId) && licenseId > 0)
            .WithErrorCode("License.InvalidId")
            .WithMessage("Enter a valid positive License ID number (e.g., 1024).");
    }
}
