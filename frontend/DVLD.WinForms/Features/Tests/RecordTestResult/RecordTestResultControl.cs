#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.LocalLicenseApplications;
using DVLD.Contracts.Tests;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Helpers;
using DVLD.WinForms.Shared.Notifications;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Tests.RecordTestResult
{
    public partial class RecordTestResultControl : UserControl, IRecordTestResultView
    {
        private readonly ScreenStateComponent _screenState;
        private bool _canRecord;
        private bool _suppressDirtyNotifications;

        public event EventHandler? SaveRequested;
        public event EventHandler? HasChangesRequested;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool? Passed => PassRadioButton.Checked ? true : FailRadioButton.Checked ? false : null;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Notes => NotesTextBox.Text.Trim();

        public RecordTestResultControl()
        {
            InitializeComponent();
            DoubleBuffered = true;
            pageHeader.BadgeText = "● Loading";
            pageHeader.BadgeTone = HeaderBadgeTone.Info;

            PassRadioButton.CheckedChanged += OutcomeRadio_CheckedChanged;
            FailRadioButton.CheckedChanged += OutcomeRadio_CheckedChanged;
            pageActionFooter.PrimaryActionRequested += (_, _) => SaveRequested?.Invoke(this, EventArgs.Empty);

            outcomeCard.SizeChanged += (_, _) => LayoutOutcomeOptionBoxes();
            detailsCard.SizeChanged += (_, _) => LayoutDetailSummaryTiles();
            LayoutOutcomeOptionBoxes();
            LayoutDetailSummaryTiles();

            _screenState = new ScreenStateComponent(this)
                .UseFooter(pageActionFooter, savingText: "Saving…")
                .OnSavingChanged(isSaving =>
                {
                    PassRadioButton.Enabled = _canRecord && !isSaving;
                    FailRadioButton.Enabled = _canRecord && !isSaving;
                    NotesTextBox.Enabled = _canRecord && !isSaving;

                    if (!isSaving)
                    {
                        bool isLoading = !_canRecord && statusBanner.Description.StartsWith("Loading", StringComparison.OrdinalIgnoreCase);
                        pageActionFooter.SetState(
                            _canRecord,
                            _canRecord
                                ? "Select Pass or Fail, add optional notes, then save the test result."
                                : statusBanner.Description,
                            isWarningOrError: !_canRecord && !isLoading);
                    }
                });

            SetRecordingAvailability(false, "Loading appointment information…");
        }

        private void LayoutOutcomeOptionBoxes()
        {
            const int margin = 18;
            const int gap = 14;
            int available = outcomeCard.ClientSize.Width - (margin * 2) - gap;
            if (available < 120)
                return;

            int leftWidth = available / 2;
            int rightWidth = available - leftWidth;
            passOptionBox.SetBounds(margin, passOptionBox.Top, leftWidth, passOptionBox.Height);
            failOptionBox.SetBounds(margin + leftWidth + gap, failOptionBox.Top, rightWidth, failOptionBox.Height);
        }

        private void LayoutDetailSummaryTiles()
        {
            const int margin = 18;
            const int gap = 12;
            int available = detailsCard.ClientSize.Width - (margin * 2) - gap;
            if (available < 120)
                return;

            int leftWidth = available / 2;
            int rightWidth = available - leftWidth;
            apptIdBox.SetBounds(margin, apptIdBox.Top, leftWidth, apptIdBox.Height);
            attemptBox.SetBounds(margin + leftWidth + gap, attemptBox.Top, rightWidth, attemptBox.Height);
        }

        private void OutcomeRadio_CheckedChanged(object? sender, EventArgs e)
        {
            if (sender == PassRadioButton && PassRadioButton.Checked)
                FailRadioButton.Checked = false;
            else if (sender == FailRadioButton && FailRadioButton.Checked)
                PassRadioButton.Checked = false;

            passOptionBox.BorderThickness = PassRadioButton.Checked ? 2 : 1;
            passOptionBox.BorderColor = PassRadioButton.Checked
                ? Color.FromArgb(22, 163, 74)
                : Color.FromArgb(187, 247, 208);

            failOptionBox.BorderThickness = FailRadioButton.Checked ? 2 : 1;
            failOptionBox.BorderColor = FailRadioButton.Checked
                ? Color.FromArgb(220, 38, 38)
                : Color.FromArgb(254, 202, 202);

            if (!_suppressDirtyNotifications)
                HasChangesRequested?.Invoke(this, EventArgs.Empty);
        }

        public void DisplayScreen(RecordTestResultScreenResponse screen)
        {
            ArgumentNullException.ThrowIfNull(screen);

            applicantBanner.Bind(screen.Application);

            string status = screen.TestStatus == "Locked" ? "Completed" : "Scheduled";

            pageHeader.Configure(
                $"Record {screen.TestName} Result",
                $"Appointment #{screen.TestAppointmentId} · Attempt {screen.AttemptNumber}",
                $"● {status}",
                status == "Completed" ? HeaderBadgeTone.Success : HeaderBadgeTone.Info,
                showBackButton: false,
                iconText: "TR");

            lblTestName.Text = screen.TestName;
            lblAppointmentTestType.Text = screen.TestName;
            lblAppointmentId.Text = $"#{screen.TestAppointmentId}";
            lblAppointmentDate.Text = DateTime.SpecifyKind(screen.AppointmentDate, DateTimeKind.Utc)
                .ToLocalTime()
                .ToString("dd MMM yyyy, HH:mm");
            lblAttempt.Text = screen.AttemptNumber.ToString();
            lblPaidFees.Text = screen.PaidFees.ToString("C");
            lblAppointmentStatus.Text = status;
            lblAppointmentStatus.ForeColor = status == "Completed"
                ? Color.FromArgb(21, 128, 61)
                : Color.FromArgb(13, 148, 136);

            _suppressDirtyNotifications = true;
            try
            {
                PassRadioButton.Checked = false;
                FailRadioButton.Checked = false;
                NotesTextBox.Clear();
            }
            finally
            {
                _suppressDirtyNotifications = false;
            }
        }

        public void SetRecordingAvailability(bool allowed, string message)
        {
            _canRecord = allowed;
            bool isLoading = !allowed && message.StartsWith("Loading", StringComparison.OrdinalIgnoreCase);
            statusBanner.SetMessage(
                message,
                allowed || isLoading ? HeaderBadgeTone.Info : HeaderBadgeTone.Warning,
                allowed ? "Ready to Record Outcome" : (isLoading ? "Loading Appointment" : "Recording Restricted"));
            SetSaving(false);
        }

        public void SetSaving(bool isSaving) => _screenState.SetSaving(isSaving);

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

        private void NotesTextBox_TextChanged(object? sender, EventArgs e)
        {
            if (!_suppressDirtyNotifications)
                HasChangesRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
