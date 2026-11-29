#nullable enable
using DVLD.Contracts.Enums;
using DVLD.WinForms.Shared.Controls;
using System;

namespace DVLD.WinForms.Features.Licenses.ReplaceLicense
{
    public interface IReplaceLicenseView : ILicenseLookupView
    {
        event EventHandler? ReplacementTypeChanged;

        ReplacmentTypeEnum SelectedReplacementType { get; }
        string Notes { get; }

        void SetEligibility(bool eligible, string title, string description, HeaderBadgeTone tone);
        void DisplayReplacementSummary(DateTime? applicationDate, int? oldLicenseId, decimal? fee, string createdBy, int? newLicenseId = null, decimal? damagedFee = null, decimal? lostFee = null);
    }
}
