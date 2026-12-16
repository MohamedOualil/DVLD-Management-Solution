#nullable enable
using DVLD.Contracts.Licenses;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Helpers;
using DVLD.WinForms.Shared.Notifications;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Licenses.DetainRelease
{
    public partial class DetainReleaseLicenseControl : UserControl, IDetainReleaseLicenseView
    {
        private readonly FormErrorComponent _errors;
        private readonly ScreenStateComponent _screenState;
        private bool _canEditInputs;
        private bool _isReleaseMode;

        public event EventHandler<string>? FindLicenseRequested;
        public event EventHandler<GetLicenseDetailResponse>? ViewLicenseCardRequested;
        public event EventHandler? SaveRequested;
        public event EventHandler? ResetRequested;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IFormErrorDisplay Errors => _errors;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FineAmountText => txtFineAmount.Text.Trim();

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Notes => txtReasonNotes.Text.Trim();

        public DetainReleaseLicenseControl()
        {
            InitializeComponent();
            DoubleBuffered = true;
            txtReasonNotes.MaxLength = 500;

            licenseLookup.LicenseSearchRequested += (_, licenseIdText) => FindLicenseRequested?.Invoke(this, licenseIdText);
            licenseLookup.ViewLicenseCardRequested += (_, license) => ViewLicenseCardRequested?.Invoke(this, license);
            pageActionFooter.PrimaryActionRequested += (_, _) => SaveRequested?.Invoke(this, EventArgs.Empty);
            pageActionFooter.SecondaryActionRequested += (_, _) => ResetRequested?.Invoke(this, EventArgs.Empty);
            detainReleaseCard.SizeChanged += (_, _) => LayoutSummaryTiles();

            _errors = new FormErrorComponent(this)
                .UseStatusBanner(statusBanner, "Operation Failed")
                .RegisterFields(
                    ("FineFees", txtFineAmount),
                    ("Notes", txtReasonNotes));

            _screenState = new ScreenStateComponent(this)
                .UseFooter(pageActionFooter, savingText: "Processing…")
                .LockWhileSaving(licenseLookup)
                .OnSavingChanged(isSaving =>
                {
                    txtFineAmount.Enabled = !isSaving && _canEditInputs && !_isReleaseMode;
                    txtReasonNotes.Enabled = !isSaving && _canEditInputs;
                });

            LayoutSummaryTiles();
        }

        private void LayoutSummaryTiles()
        {
            if (detainReleaseCard is null || dateBox is null || feeBox is null)
                return;

            int innerWidth = Math.Max(180, detainReleaseCard.ClientSize.Width - 36);
            const int gap = 10;
            int halfWidth = (innerWidth - gap) / 2;

            dateBox.Left = 18;
            dateBox.Width = halfWidth;
            feeBox.Left = dateBox.Right + gap;
            feeBox.Width = innerWidth - halfWidth - gap;
        }

        public void SetSearching(bool isSearching) => licenseLookup.SetSearching(isSearching);

        public void ShowSearchError(string message) => licenseLookup.ShowSearchError(message);

        public void ClearSearchError() => licenseLookup.ClearSearchError();

        public void SetSaving(bool isSaving) => _screenState.SetSaving(isSaving);

        public void DisplayLicense(GetLicenseDetailResponse license) => licenseLookup.Bind(license);

        public void ConfigureDetainMode(DateTime detainDate, string createdBy, int? detainId = null)
        {
            _errors.ClearFieldErrors();
            _isReleaseMode = false;
            _canEditInputs = detainId is null;
            lblDateCaption.Text = "DETAIN DATE";
            lblActionDate.Text = detainDate.ToString("dd MMM yyyy", CultureInfo.CurrentCulture);
            lblReleaseFee.Text = "N/A (Detaining)";
            lblCreatedBy.Text = string.IsNullOrWhiteSpace(createdBy) ? "—" : createdBy;
            txtFineAmount.Enabled = _canEditInputs;
            txtReasonNotes.Enabled = _canEditInputs;

            lblModePill.Text = detainId is > 0 ? $"Detain ID #{detainId}" : "● Detain Mode";
            lblModePill.FillColor = UITheme.WarningBg;
            lblModePill.BorderColor = UITheme.WarningBorder;
            lblModePill.ForeColor = UITheme.WarningText;
            lblModePill.DisabledState.FillColor = UITheme.WarningBg;
            lblModePill.DisabledState.BorderColor = UITheme.WarningBorder;
            lblModePill.DisabledState.ForeColor = UITheme.WarningText;
            pageActionFooter.PrimaryButtonText = "Detain License";
        }

        public void ConfigureReleaseMode(DateTime actionDate, decimal releaseAppFee, string createdBy, int? releaseApplicationId = null, decimal? fineFees = null)
        {
            _errors.ClearFieldErrors();
            _isReleaseMode = true;
            _canEditInputs = releaseApplicationId is null;
            var culture = CultureInfo.CurrentCulture;
            lblDateCaption.Text = "RELEASE DATE";
            lblActionDate.Text = actionDate.ToString("dd MMM yyyy", culture);
            lblReleaseFee.Text = releaseAppFee.ToString("C2", culture);
            lblCreatedBy.Text = string.IsNullOrWhiteSpace(createdBy) ? "—" : createdBy;
            if (fineFees.HasValue)
                txtFineAmount.Text = fineFees.Value.ToString("0.00", CultureInfo.InvariantCulture);
            txtFineAmount.Enabled = false;
            txtReasonNotes.Enabled = _canEditInputs;

            lblModePill.Text = releaseApplicationId is > 0 ? $"Released App #{releaseApplicationId}" : "● Release Mode";
            lblModePill.FillColor = UITheme.SuccessBg;
            lblModePill.BorderColor = UITheme.SuccessBorder;
            lblModePill.ForeColor = UITheme.SuccessText;
            lblModePill.DisabledState.FillColor = UITheme.SuccessBg;
            lblModePill.DisabledState.BorderColor = UITheme.SuccessBorder;
            lblModePill.DisabledState.ForeColor = UITheme.SuccessText;
            pageActionFooter.PrimaryButtonText = "Release License";
        }

        public void SetEligibility(bool canSubmit, string primaryActionText, string title, string description, HeaderBadgeTone tone)
        {
            if (!canSubmit)
            {
                _canEditInputs = false;
                txtFineAmount.Enabled = false;
                txtReasonNotes.Enabled = false;
            }

            pageActionFooter.PrimaryButtonText = primaryActionText;
            statusBanner.SetBanner(title, description, tone);
            pageActionFooter.SetState(canSubmit, description, isWarningOrError: !canSubmit);
        }

        public void ResetLicenseSelection()
        {
            _errors.ClearFieldErrors();
            _canEditInputs = false;
            _isReleaseMode = false;
            licenseLookup.Reset();
            txtFineAmount.Clear();
            txtFineAmount.Enabled = false;
            txtReasonNotes.Clear();
            txtReasonNotes.Enabled = false;
            lblDateCaption.Text = "ACTION DATE";
            lblActionDate.Text = "—";
            lblReleaseFee.Text = "—";
            lblCreatedBy.Text = "—";
            lblModePill.Text = "○ Mode: Auto";
            lblModePill.FillColor = UITheme.InputSurface;
            lblModePill.BorderColor = UITheme.SubtleBorder;
            lblModePill.ForeColor = UITheme.NeutralText;
            lblModePill.DisabledState.FillColor = UITheme.InputSurface;
            lblModePill.DisabledState.BorderColor = UITheme.SubtleBorder;
            lblModePill.DisabledState.ForeColor = UITheme.NeutralText;
        }

        public void ResetView()
        {
            ResetLicenseSelection();
            statusBanner.SetBanner(
                "Awaiting License Selection",
                "Search for a licence on the left to automatically switch between Detain and Release mode.",
                HeaderBadgeTone.Info);
            pageActionFooter.PrimaryButtonText = "Detain License";
            pageActionFooter.SetState(false, "Find a local license to detain or release it.");
            licenseLookup.FocusSearchInput();
        }

        public void ShowSuccess(string message) => Notifier.ShowSuccess(this, message);
    }
}
