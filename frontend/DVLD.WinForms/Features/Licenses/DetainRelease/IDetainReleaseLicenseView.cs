#nullable enable
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Controls;
using System;

namespace DVLD.WinForms.Features.Licenses.DetainRelease
{
    public interface IDetainReleaseLicenseView : ILicenseLookupView, IValidatableView
    {
        string FineAmountText { get; }
        string Notes { get; }

        void ConfigureDetainMode(DateTime detainDate, string createdBy, int? detainId = null);
        void ConfigureReleaseMode(DateTime actionDate, decimal releaseAppFee, string createdBy, int? releaseApplicationId = null, decimal? fineFees = null);
        void SetEligibility(bool canSubmit, string primaryActionText, string title, string description, HeaderBadgeTone tone);
    }
}
