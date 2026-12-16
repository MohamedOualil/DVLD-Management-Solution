#nullable enable
using DVLD.Contracts.Licenses;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Helpers;
using DVLD.WinForms.Shared.Notifications;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Licenses.RenewLicense
{
    public partial class RenewLicenseControl : UserControl, IRenewLicenseView
    {
        private readonly ScreenStateComponent _screenState;
        private bool _canEditInputs;

        public event EventHandler<string>? FindLicenseRequested;
        public event EventHandler<GetLicenseDetailResponse>? ViewLicenseCardRequested;
        public event EventHandler? SaveRequested;
        public event EventHandler? ResetRequested;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Notes => txtNotes.Text.Trim();

        public RenewLicenseControl()
        {
            InitializeComponent();
            DoubleBuffered = true;
            txtNotes.MaxLength = 500;

            licenseLookup.LicenseSearchRequested += (_, licenseIdText) => FindLicenseRequested?.Invoke(this, licenseIdText);
            licenseLookup.ViewLicenseCardRequested += (_, license) => ViewLicenseCardRequested?.Invoke(this, license);
            pageActionFooter.PrimaryActionRequested += (_, _) => SaveRequested?.Invoke(this, EventArgs.Empty);
            pageActionFooter.SecondaryActionRequested += (_, _) => ResetRequested?.Invoke(this, EventArgs.Empty);
            renewalCard.SizeChanged += (_, _) => LayoutSummaryTiles();
            LayoutSummaryTiles();

            _screenState = new ScreenStateComponent(this)
                .UseFooter(pageActionFooter, savingText: "Renewing…")
                .LockWhileSaving(licenseLookup)
                .OnSavingChanged(isSaving => txtNotes.Enabled = !isSaving && _canEditInputs);
        }

        private void LayoutSummaryTiles()
        {
            if (renewalCard is null || appDateBox is null || expiryBox is null)
                return;

            int innerWidth = Math.Max(180, renewalCard.ClientSize.Width - 36);
            const int gap = 10;
            int halfWidth = (innerWidth - gap) / 2;

            appDateBox.Left = 18;
            appDateBox.Width = halfWidth;
            expiryBox.Left = appDateBox.Right + gap;
            expiryBox.Width = innerWidth - halfWidth - gap;
        }

        public void SetSearching(bool isSearching) => licenseLookup.SetSearching(isSearching);

        public void ShowSearchError(string message) => licenseLookup.ShowSearchError(message);

        public void ClearSearchError() => licenseLookup.ClearSearchError();

        public void SetSaving(bool isSaving) => _screenState.SetSaving(isSaving);

        public void DisplayLicense(GetLicenseDetailResponse license)
        {
            licenseLookup.Bind(license);
        }

        public void SetEligibility(bool eligible, string title, string description, HeaderBadgeTone tone)
        {
            _canEditInputs = eligible;
            statusBanner.SetBanner(title, description, tone);
            txtNotes.Enabled = eligible;
            pageActionFooter.SetState(
                eligible,
                eligible ? "Eligible for renewal — click Renew License to issue a renewed credential." : description,
                isWarningOrError: !eligible);
        }

        public void DisplayRenewalSummary(
            DateTime? applicationDate,
            DateTime? newExpirationDate,
            decimal? appFee,
            decimal? licenseFee,
            string createdBy,
            int? newLicenseId = null)
        {
            var culture = CultureInfo.CurrentCulture;
            lblApplicationDate.Text = applicationDate.HasValue ? applicationDate.Value.ToString("dd MMM yyyy", culture) : "—";
            lblNewExpirationDate.Text = newExpirationDate.HasValue ? newExpirationDate.Value.ToString("dd MMM yyyy", culture) : "—";

            if (appFee.HasValue && licenseFee.HasValue)
            {
                lblTotalFees.Text = (appFee.Value + licenseFee.Value).ToString("C2", culture);
                lblFeesBreakdown.Text = $"App: {appFee.Value.ToString("C2", culture)} + License: {licenseFee.Value.ToString("C2", culture)}";
            }
            else
            {
                lblTotalFees.Text = "—";
                lblFeesBreakdown.Text = "Select a license to calculate fees";
            }

            lblCreatedBy.Text = string.IsNullOrWhiteSpace(createdBy) ? "—" : createdBy;

            if (newLicenseId is > 0)
            {
                lblNewLicensePill.Text = $"New ID: #{newLicenseId}";
                lblNewLicensePill.FillColor = UITheme.SuccessBg;
                lblNewLicensePill.BorderColor = UITheme.SuccessBorder;
                lblNewLicensePill.ForeColor = UITheme.SuccessText;
                lblNewLicensePill.DisabledState.FillColor = UITheme.SuccessBg;
                lblNewLicensePill.DisabledState.BorderColor = UITheme.SuccessBorder;
                lblNewLicensePill.DisabledState.ForeColor = UITheme.SuccessText;
            }
            else
            {
                lblNewLicensePill.Text = "New ID: Pending";
                lblNewLicensePill.FillColor = UITheme.InputSurface;
                lblNewLicensePill.BorderColor = UITheme.SubtleBorder;
                lblNewLicensePill.ForeColor = UITheme.NeutralText;
                lblNewLicensePill.DisabledState.FillColor = UITheme.InputSurface;
                lblNewLicensePill.DisabledState.BorderColor = UITheme.SubtleBorder;
                lblNewLicensePill.DisabledState.ForeColor = UITheme.NeutralText;
            }
        }

        public void ResetLicenseSelection()
        {
            _canEditInputs = false;
            licenseLookup.Reset();
            txtNotes.Clear();
            txtNotes.Enabled = false;
            DisplayRenewalSummary(null, null, null, null, "—");
        }

        public void ResetView()
        {
            ResetLicenseSelection();
            statusBanner.SetBanner(
                "Awaiting License Selection",
                "Search by License ID on the left to load driver eligibility and renewal terms.",
                HeaderBadgeTone.Info);
            pageActionFooter.SetState(false, "Find an expired local license to enable renewal.");
            licenseLookup.FocusSearchInput();
        }

        public void ShowSuccess(string message) => Notifier.ShowSuccess(this, message);
    }
}
