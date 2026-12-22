#nullable enable
using DVLD.Contracts.LocalLicenseApplications;
using System;

namespace DVLD.WinForms.Features.Applications.IssueDrivingLicense;

public interface IIssueDrivingLicenseView
{
    event EventHandler? SaveRequested;
    event EventHandler? HasChangesRequested;
    event EventHandler? ViewPersonRequested;
    string Notes { get; }
    void ResetApplication();
    void DisplayApplication(IssueDrivingLicenseScreenResponse application);
    void DisplayEligibility(bool eligible, string title, string description);
    void SetIssueAvailability(bool enabled, string message);
    void ShowSuccess(string message);
    void ShowError(string message);
    void ShowWarning(string message);
}
