#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.Licenses;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Helpers;
using DVLD.WinForms.Shared.Notifications;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Licenses.ReplaceLicense
{
    public partial class ReplaceLicenseControl : UserControl, IReplaceLicenseView
    {
        private readonly ScreenStateComponent _screenState;
        private bool _canEditInputs;

        public event EventHandler<string>? FindLicenseRequested;
        public event EventHandler<GetLicenseDetailResponse>? ViewLicenseCardRequested;
        public event EventHandler? ReplacementTypeChanged;
        public event EventHandler? SaveRequested;
        public event EventHandler? ResetRequested;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ReplacmentTypeEnum SelectedReplacementType =>
            rbLost.Checked ? ReplacmentTypeEnum.Lost : ReplacmentTypeEnum.Demaged;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Notes => txtNotes.Text.Trim();

        public ReplaceLicenseControl()
        {
            InitializeComponent();
            DoubleBuffered = true;
            txtNotes.MaxLength = 500;

            licenseLookup.LicenseSearchRequested += (_, licenseIdText) => FindLicenseRequested?.Invoke(this, licenseIdText);
            licenseLookup.ViewLicenseCardRequested += (_, license) => ViewLicenseCardRequested?.Invoke(this, license);
            pageActionFooter.PrimaryActionRequested += (_, _) => SaveRequested?.Invoke(this, EventArgs.Empty);
            pageActionFooter.SecondaryActionRequested += (_, _) => ResetRequested?.Invoke(this, EventArgs.Empty);
            replaceCard.SizeChanged += (_, _) => LayoutSummaryTiles();

            rbDamaged.CheckedChanged += OnReasonRadioChanged;
            rbLost.CheckedChanged += OnReasonRadioChanged;
            LayoutSummaryTiles();

            _screenState = new ScreenStateComponent(this)
                .UseFooter(pageActionFooter, savingText: "Issuing…")
                .LockWhileSaving(licenseLookup)
                .OnSavingChanged(isSaving =>
                {
                    rbDamaged.Enabled = !isSaving && _canEditInputs;
                    rbLost.Enabled = !isSaving && _canEditInputs;
                    txtNotes.Enabled = !isSaving && _canEditInputs;
                });
        }

        private void LayoutSummaryTiles()
        {
            if (replaceCard is null || damagedBox is null || lostBox is null || feeBox is null || appDateBox is null)
                return;

            int innerWidth = Math.Max(180, replaceCard.ClientSize.Width - 36);
            const int gap = 10;
            int halfWidth = (innerWidth - gap) / 2;

            damagedBox.Left = 18;
            damagedBox.Width = halfWidth;
            lostBox.Left = damagedBox.Right + gap;
            lostBox.Width = innerWidth - halfWidth - gap;

            feeBox.Left = 18;
            feeBox.Width = halfWidth;
            appDateBox.Left = feeBox.Right + gap;
            appDateBox.Width = innerWidth - halfWidth - gap;
        }

        private void OnReasonRadioChanged(object? sender, EventArgs e)
        {
            if (sender is not RadioButton rb || !rb.Checked)
                return;

            if (rb == rbDamaged && rbLost.Checked)
                rbLost.Checked = false;
            else if (rb == rbLost && rbDamaged.Checked)
                rbDamaged.Checked = false;

            ApplyReasonOptionVisuals();
            ReplacementTypeChanged?.Invoke(this, EventArgs.Empty);
        }

        private void ApplyReasonOptionVisuals()
        {
            bool damagedSelected = rbDamaged.Checked;
            damagedBox.BorderThickness = damagedSelected ? 2 : 1;
            damagedBox.BorderColor = damagedSelected ? UITheme.PrimaryBlue : UITheme.SubtleBorder;
            damagedBox.FillColor = damagedSelected ? UITheme.InfoBg : UITheme.InputSurface;
            rbDamaged.ForeColor = damagedSelected ? UITheme.InfoText : UITheme.BodyInk;

            bool lostSelected = rbLost.Checked;
            lostBox.BorderThickness = lostSelected ? 2 : 1;
            lostBox.BorderColor = lostSelected ? UITheme.PrimaryBlue : UITheme.SubtleBorder;
            lostBox.FillColor = lostSelected ? UITheme.InfoBg : UITheme.InputSurface;
            rbLost.ForeColor = lostSelected ? UITheme.InfoText : UITheme.BodyInk;
        }

        public void SetSearching(bool isSearching) => licenseLookup.SetSearching(isSearching);

        public void SetSaving(bool isSaving) => _screenState.SetSaving(isSaving);

        public void DisplayLicense(GetLicenseDetailResponse license) => licenseLookup.Bind(license);

        public void SetEligibility(bool eligible, string title, string description, HeaderBadgeTone tone)
        {
            _canEditInputs = eligible;
            statusBanner.SetBanner(title, description, tone);
            rbDamaged.Enabled = eligible;
            rbLost.Enabled = eligible;
            txtNotes.Enabled = eligible;
            pageActionFooter.SetState(
                eligible,
                eligible ? "Select Damaged or Lost reason and click Issue Replacement." : description,
                isWarningOrError: !eligible);
        }

        public void DisplayReplacementSummary(
            DateTime? applicationDate,
            int? oldLicenseId,
            decimal? fee,
            string createdBy,
            int? newLicenseId = null,
            decimal? damagedFee = null,
            decimal? lostFee = null)
        {
            var culture = CultureInfo.CurrentCulture;
            lblApplicationDate.Text = applicationDate.HasValue ? applicationDate.Value.ToString("dd MMM yyyy", culture) : "—";
            lblReplacementFee.Text = fee.HasValue ? fee.Value.ToString("C2", culture) : "—";
            lblCreatedBy.Text = string.IsNullOrWhiteSpace(createdBy) ? "—" : createdBy;

            rbDamaged.Text = damagedFee.HasValue
                ? $"Damaged ({damagedFee.Value.ToString("C2", culture)})"
                : "Damaged";
            rbLost.Text = lostFee.HasValue
                ? $"Lost ({lostFee.Value.ToString("C2", culture)})"
                : "Lost";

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
            else if (oldLicenseId is > 0)
            {
                lblNewLicensePill.Text = $"Replacing #{oldLicenseId}";
                lblNewLicensePill.FillColor = UITheme.InfoBg;
                lblNewLicensePill.BorderColor = UITheme.InfoBorder;
                lblNewLicensePill.ForeColor = UITheme.InfoText;
                lblNewLicensePill.DisabledState.FillColor = UITheme.InfoBg;
                lblNewLicensePill.DisabledState.BorderColor = UITheme.InfoBorder;
                lblNewLicensePill.DisabledState.ForeColor = UITheme.InfoText;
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
            rbDamaged.Enabled = false;
            rbLost.Enabled = false;
            txtNotes.Clear();
            txtNotes.Enabled = false;
            DisplayReplacementSummary(null, null, null, "—");
        }

        public void ResetView()
        {
            ResetLicenseSelection();
            rbDamaged.Checked = true;
            ApplyReasonOptionVisuals();
            statusBanner.SetBanner(
                "Awaiting License Selection",
                "Search for an active, non-detained local driving licence to process replacement.",
                HeaderBadgeTone.Info);
            pageActionFooter.SetState(false, "Find an active local license to issue a replacement.");
            licenseLookup.FocusSearchInput();
        }

        public void ShowSearchError(string message) => licenseLookup.ShowSearchError(message);

        public void ClearSearchError() => licenseLookup.ClearSearchError();

        public void ShowSuccess(string message) => Notifier.ShowSuccess(this, message);
    }
}
