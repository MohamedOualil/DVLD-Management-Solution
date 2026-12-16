#nullable enable
using DVLD.Contracts.Enums;
using FluentValidation;
using System;

namespace DVLD.WinForms.Features.Applications.AddLocalDrivingLicenseApplication
{
    public sealed record NewLocalDrivingLicenseData(int PersonId, int LicenseClassId);

    public sealed class NewLocalDrivingLicenseValidator : AbstractValidator<NewLocalDrivingLicenseData>
    {
        public NewLocalDrivingLicenseValidator()
        {
            RuleLevelCascadeMode = CascadeMode.Stop;

            RuleFor(x => x.PersonId)
                .GreaterThan(0)
                .WithErrorCode("Application.PersonRequired")
                .WithMessage("Select a valid applicant.");

            RuleFor(x => x.LicenseClassId)
                .Must(id => Enum.IsDefined(typeof(LicenseClassEnum), id))
                .WithErrorCode("Application.InvalidLicenseClass")
                .WithMessage("Select a valid licence class.");
        }
    }
}
