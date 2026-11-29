#nullable enable
using DVLD.Contracts.Licenses;
using System;

namespace DVLD.WinForms.Features.Licenses
{
    public interface ILicenseLookupView
    {
        event EventHandler<string>? FindLicenseRequested;
        event EventHandler<GetLicenseDetailResponse>? ViewLicenseCardRequested;
        event EventHandler? SaveRequested;
        event EventHandler? ResetRequested;

        void SetSearching(bool isSearching);
        void SetSaving(bool isSaving);
        void ShowSearchError(string message);
        void ClearSearchError();
        void DisplayLicense(GetLicenseDetailResponse license);
        void ResetLicenseSelection();
        void ResetView();
        void ShowSuccess(string message);
    }
}
