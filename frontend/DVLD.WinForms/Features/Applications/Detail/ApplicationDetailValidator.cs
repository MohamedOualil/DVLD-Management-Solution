#nullable enable
using DVLD.Contracts.Enums;
using FluentValidation;
using System;

namespace DVLD.WinForms.Features.Applications.Detail
{
    public sealed record ApplicationDetailEditData(int LicenseClassId);

    public sealed class ApplicationDetailValidator : AbstractValidator<ApplicationDetailEditData>
    {
        public ApplicationDetailValidator()
        {
            RuleFor(x => x.LicenseClassId)
                .Must(id => Enum.IsDefined(typeof(LicenseClassEnum), id))
                .WithErrorCode("Application.InvalidLicenseClass")
                .WithMessage("Select a valid licence class.");
        }
    }
}
