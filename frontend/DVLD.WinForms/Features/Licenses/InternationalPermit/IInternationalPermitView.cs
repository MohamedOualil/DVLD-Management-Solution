#nullable enable
using DVLD.WinForms.Shared.Controls;
using System;

namespace DVLD.WinForms.Features.Licenses.InternationalPermit
{
    public interface IInternationalPermitView : ILicenseLookupView
    {
        void SetEligibility(bool eligible, string title, string description, HeaderBadgeTone tone);
        void DisplayPermitSummary(int? localLicenseId, int? driverId, DateTime? issueDate, DateTime? expiryDate, decimal? fee, string createdBy, int? internationalLicenseId = null);
    }
}
