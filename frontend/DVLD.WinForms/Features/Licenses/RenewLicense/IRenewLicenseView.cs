#nullable enable
using DVLD.WinForms.Shared.Controls;
using System;

namespace DVLD.WinForms.Features.Licenses.RenewLicense
{
    public interface IRenewLicenseView : ILicenseLookupView
    {
        string Notes { get; }

        void SetEligibility(bool eligible, string title, string description, HeaderBadgeTone tone);
        void DisplayRenewalSummary(DateTime? applicationDate, DateTime? newExpirationDate, decimal? appFee, decimal? licenseFee, string createdBy, int? newLicenseId = null);
    }
}
