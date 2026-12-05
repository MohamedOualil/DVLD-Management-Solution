#nullable enable
using DVLD.Contracts.Licenses;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Helpers;
using DVLD.WinForms.Shared.Notifications;
using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Licenses.InternationalPermit
{
    public partial class InternationalPermitControl : UserControl, IInternationalPermitView
    {
        private readonly ScreenStateComponent _screenState;

        public event EventHandler<string>? FindLicenseRequested;
        public event EventHandler<GetLicenseDetailResponse>? ViewLicenseCardRequested;
        public event EventHandler? SaveRequested;
        public event EventHandler? ResetRequested;

        public InternationalPermitControl()
        {
            InitializeComponent();
            DoubleBuffered = true;

            licenseLookup.LicenseSearchRequested += (_, licenseIdText) => FindLicenseRequested?.Invoke(this, licenseIdText);
            licenseLookup.ViewLicenseCardRequested += (_, license) => ViewLicenseCardRequested?.Invoke(this, license);
            pageActionFooter.PrimaryActionRequested += (_, _) => SaveRequested?.Invoke(this, EventArgs.Empty);
            pageActionFooter.SecondaryActionRequested += (_, _) => ResetRequested?.Invoke(this, EventArgs.Empty);
            permitCard.SizeChanged += (_, _) => LayoutSummaryTiles();
            LayoutSummaryTiles();

            _screenState = new ScreenStateComponent(this)
                .UseFooter(pageActionFooter, savingText: "Issuing…")
                .LockWhileSaving(licenseLookup);
        }

        private void LayoutSummaryTiles()
        {
            if (permitCard is null || localIdBox is null || driverIdBox is null || issueDateBox is null || expiryDateBox is null)
                return;

            int innerWidth = Math.Max(180, permitCard.ClientSize.Width - 36);
            const int gap = 10;
            int halfWidth = (innerWidth - gap) / 2;

            localIdBox.Left = 18;
            localIdBox.Width = halfWidth;
            driverIdBox.Left = localIdBox.Right + gap;
            driverIdBox.Width = innerWidth - halfWidth - gap;

            issueDateBox.Left = 18;
            issueDateBox.Width = halfWidth;
            expiryDateBox.Left = issueDateBox.Right + gap;
            expiryDateBox.Width = innerWidth - halfWidth - gap;
        }

        public void SetSearching(bool isSearching) => licenseLookup.SetSearching(isSearching);

        public void ShowSearchError(string message) => licenseLookup.ShowSearchError(message);

        public void ClearSearchError() => licenseLookup.ClearSearchError();

        public void SetSaving(bool isSaving) => _screenState.SetSaving(isSaving);

        public void DisplayLicense(GetLicenseDetailResponse license) => licenseLookup.Bind(license);

        public void SetEligibility(bool eligible, string title, string description, HeaderBadgeTone tone)
        {
            statusBanner.SetBanner(title, description, tone);
            pageActionFooter.SetState(
                eligible,
                eligible ? "Local licence verified — click Issue International Permit to submit." : description,
                isWarningOrError: !eligible);
        }

        public void DisplayPermitSummary(
            int? localLicenseId,
            int? driverId,
            DateTime? issueDate,
            DateTime? expiryDate,
            decimal? fee,
            string createdBy,
            int? internationalLicenseId = null)
        {
            var culture = CultureInfo.CurrentCulture;
            lblLocalLicenseId.Text = localLicenseId is > 0 ? $"#{localLicenseId}" : "—";
            lblDriverId.Text = driverId is > 0 ? $"#{driverId}" : "—";
            lblIssueDate.Text = issueDate.HasValue ? issueDate.Value.ToString("dd MMM yyyy", culture) : "—";
            lblExpirationDate.Text = expiryDate.HasValue ? expiryDate.Value.ToString("dd MMM yyyy", culture) : "—";
            lblApplicationFee.Text = fee.HasValue ? fee.Value.ToString("C2", culture) : "—";
            lblCreatedByInline.Text = string.IsNullOrWhiteSpace(createdBy) ? "Officer: —" : $"Officer: {createdBy}";

            if (internationalLicenseId is > 0)
            {
                lblPermitIdPill.Text = $"Permit #{internationalLicenseId}";
                lblPermitIdPill.FillColor = UITheme.SuccessBg;
                lblPermitIdPill.BorderColor = UITheme.SuccessBorder;
                lblPermitIdPill.ForeColor = UITheme.SuccessText;
                lblPermitIdPill.DisabledState.FillColor = UITheme.SuccessBg;
                lblPermitIdPill.DisabledState.BorderColor = UITheme.SuccessBorder;
                lblPermitIdPill.DisabledState.ForeColor = UITheme.SuccessText;
            }
            else
            {
                lblPermitIdPill.Text = "Permit: Pending";
                lblPermitIdPill.FillColor = UITheme.InputSurface;
                lblPermitIdPill.BorderColor = UITheme.SubtleBorder;
                lblPermitIdPill.ForeColor = UITheme.NeutralText;
                lblPermitIdPill.DisabledState.FillColor = UITheme.InputSurface;
                lblPermitIdPill.DisabledState.BorderColor = UITheme.SubtleBorder;
                lblPermitIdPill.DisabledState.ForeColor = UITheme.NeutralText;
            }
        }

        public void ResetLicenseSelection()
        {
            licenseLookup.Reset();
            DisplayPermitSummary(null, null, null, null, null, "—");
        }

        public void ResetView()
        {
            ResetLicenseSelection();
            statusBanner.SetBanner(
                "Awaiting Local License Lookup",
                "Search for an active Class 3 (Ordinary) local driving licence to verify eligibility.",
                HeaderBadgeTone.Info);
            pageActionFooter.SetState(false, "Find an eligible Class 3 local license to issue an international permit.");
            licenseLookup.FocusSearchInput();
        }

        public void ShowSuccess(string message) => Notifier.ShowSuccess(this, message);
    }
}
