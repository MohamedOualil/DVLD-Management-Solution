#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.LocalLicenseApplications;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Notifications;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Applications.IssueDrivingLicense;

public partial class IssueDrivingLicenseControl : UserControl, IIssueDrivingLicenseView
{
    public event EventHandler? SaveRequested;
    public event EventHandler? ViewPersonRequested;
    public event EventHandler? HasChangesRequested;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Notes => notesTextBox.Text.Trim();

    public IssueDrivingLicenseControl()
    {
        InitializeComponent();
        DoubleBuffered = true;
        notesTextBox.MaxLength = 500;

        applicantBanner.ViewPersonRequested += (_, _) => ViewPersonRequested?.Invoke(this, EventArgs.Empty);
        pageActionFooter.PrimaryActionRequested += (_, _) => SaveRequested?.Invoke(this, EventArgs.Empty);
    }

    public void ResetApplication()
    {
        applicantBanner.Reset();
        applicationMetadataCard.Reset();
        notesTextBox.Clear();
        notesTextBox.Enabled = false;

        pageHeader.BadgeText = "● Loading";
        pageHeader.BadgeTone = HeaderBadgeTone.Neutral;

        SetIssueAvailability(false, "Loading application information…");
        DisplayEligibility(false, "Loading application information…", "Please wait.", HeaderBadgeTone.Info);
    }

    public void DisplayApplication(IssueDrivingLicenseScreenResponse application)
    {
        ArgumentNullException.ThrowIfNull(application);

        applicantBanner.Bind(application);
        applicationMetadataCard.Bind(application);

        if (Enum.TryParse<ApplicationStatusEnum>(application.Status, ignoreCase: true, out var status) &&
            Enum.IsDefined(typeof(ApplicationStatusEnum), status))
        {
            pageHeader.SetApplicationStatus(status);
        }
        else
        {
            pageHeader.BadgeText = $"● {application.Status}";
            pageHeader.BadgeTone = HeaderBadgeTone.Info;
        }
    }

    public void DisplayEligibility(bool eligible, string title, string description)
    {
        DisplayEligibility(eligible, title, description, eligible ? HeaderBadgeTone.Success : HeaderBadgeTone.Warning);
    }

    private void DisplayEligibility(bool eligible, string title, string description, HeaderBadgeTone tone)
    {
        eligibilityBanner.SetBanner(title, description, tone);
        notesTextBox.Enabled = eligible;
    }

    public void SetIssueAvailability(bool enabled, string message)
    {
        pageActionFooter.SetState(enabled, message, isWarningOrError: !enabled);
    }

    public void ShowSuccess(string message)
    {
        if (FindForm() is { } form)
            Notifier.ShowSuccess(form, message);
    }

    public void ShowError(string message)
    {
        if (FindForm() is { } form)
            Notifier.ShowError(form, message);
    }

    public void ShowWarning(string message)
    {
        if (FindForm() is { } form)
            Notifier.ShowWarning(form, message);
    }

    private void notesTextBox_TextChanged(object? sender, EventArgs e)
    {
        HasChangesRequested?.Invoke(this, EventArgs.Empty);
    }
}
