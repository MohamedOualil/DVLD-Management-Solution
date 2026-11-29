#nullable enable
using DVLD.Contracts.Tests;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Helpers;
using DVLD.WinForms.Shared.Notifications;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Tests.ScheduleTest
{
    public partial class ScheduleTestControl : UserControl, IScheduleTestView
    {
        private readonly FormErrorComponent _errors;
        private bool _schedulingAllowed;
        private bool _isSaving;
        private bool _suppressDirtyNotifications;

        public event EventHandler? SaveRequested;
        public event EventHandler? HasChangesRequested;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IFormErrorDisplay Errors => _errors;

        public ScheduleTestControl()
        {
            InitializeComponent();
            DoubleBuffered = true;

            tpAppointmentDate.Format = DateTimePickerFormat.Custom;
            tpAppointmentDate.CustomFormat = "dd/MM/yyyy HH:mm";

            _suppressDirtyNotifications = true;
            try
            {
                tpAppointmentDate.Value = DateTime.Now.AddDays(1);
            }
            finally
            {
                _suppressDirtyNotifications = false;
            }

            tpAppointmentDate.Enabled = false;
            pageHeader.BadgeText = "● Loading";
            pageHeader.BadgeTone = HeaderBadgeTone.Info;
            pageActionFooter.SetState(false, "Loading appointment details…", isWarningOrError: false);

            _errors = new FormErrorComponent(this)
                .UseToastGlobalError()
                .UseFooter(pageActionFooter, canSubmitProvider: () => _schedulingAllowed, isBusyProvider: () => _isSaving)
                .RegisterField("AppointmentDate", tpAppointmentDate, aliases: ["Date", "AppointmentDateUtc"]);

            tpAppointmentDate.ValueChanged += (_, _) =>
            {
                if (!_suppressDirtyNotifications)
                    HasChangesRequested?.Invoke(this, EventArgs.Empty);
            };
            appointmentCard.SizeChanged += (_, _) => LayoutBookingSummaryTiles();
            LayoutBookingSummaryTiles();

            pageActionFooter.PrimaryActionRequested += (_, _) => SaveRequested?.Invoke(this, EventArgs.Empty);
        }

        private void LayoutBookingSummaryTiles()
        {
            const int margin = 18;
            const int gap = 12;
            int available = appointmentCard.ClientSize.Width - (margin * 2) - gap;
            if (available < 120)
                return;

            int leftWidth = available / 2;
            int rightWidth = available - leftWidth;
            feesBox.SetBounds(margin, feesBox.Top, leftWidth, feesBox.Height);
            trialsBox.SetBounds(margin + leftWidth + gap, trialsBox.Top, rightWidth, trialsBox.Height);
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime AppointmentDate =>
            DateTime.SpecifyKind(
                tpAppointmentDate.Value,
                DateTimeKind.Local).ToUniversalTime();

        public void DisplayTestInfo(ScheduleTestScreenResponse testInfo)
        {
            ArgumentNullException.ThrowIfNull(testInfo);
            _errors.ClearFieldErrors();

            pageHeader.Configure(
                $"Schedule {testInfo.TestName}",
                $"Select an appointment slot for Local Application #{testInfo.LocalId}",
                testInfo.IsRetake ? $"● Retake #{testInfo.TrialsCount + 1}" : "● First Attempt",
                testInfo.IsRetake ? HeaderBadgeTone.Warning : HeaderBadgeTone.Info,
                showBackButton: false,
                iconText: "ST");

            applicantBanner.PersonId = testInfo.PersonId;
            applicantBanner.FullName = testInfo.FullName;
            applicantBanner.NationalNo = testInfo.NationalNo;
            applicantBanner.LocalApplicationId = testInfo.LocalId.ToString();
            applicantBanner.LicenseClassName = testInfo.LicenseClassName;
            applicantBanner.Photo = testInfo.PersonPhoto;
            applicantBanner.DateOfBirthText = testInfo.DateOfBirth == default
                ? $"{testInfo.Age} yrs"
                : $"{testInfo.DateOfBirth.ToString("dd MMM yyyy", CultureInfo.InvariantCulture)} • {testInfo.Age} yrs";

            applicationMetadataCard.LocalApplicationId = testInfo.LocalId.ToString();
            applicationMetadataCard.ApplicationId = testInfo.ApplicationId > 0 ? testInfo.ApplicationId.ToString() : "—";
            applicationMetadataCard.ApplicationType = testInfo.ApplicationType;
            applicationMetadataCard.PaidFeesText = testInfo.TotalFees.ToString("C");
            applicationMetadataCard.ApplicationDateText = DateTime.Today.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
            applicationMetadataCard.StatusDateText = "Active";
            applicationMetadataCard.CreatedBy = "Examination Desk";
            applicationMetadataCard.SelectLicenseClassByName(testInfo.LicenseClassName);

            lblTestName.Text = testInfo.TestName;
            lblFees.Text = testInfo.IsRetake
                ? $"{testInfo.TotalFees:C} (Test {testInfo.TestFees:C} + Retake {testInfo.RetakeApplicationFee:C})"
                : testInfo.TotalFees.ToString("C");
            lblTrail.Text = testInfo.TrialsCount == 1
                ? "1 prior attempt"
                : $"{testInfo.TrialsCount} prior attempts";

            SetSchedulingAvailability(testInfo.CanSchedule, testInfo.RestrictionMessage);
        }

        public void SetLoading(bool isLoading)
        {
            if (!isLoading)
                return;

            _schedulingAllowed = false;
            tpAppointmentDate.Enabled = false;
            pageHeader.BadgeText = "● Loading";
            pageHeader.BadgeTone = HeaderBadgeTone.Info;
            pageActionFooter.SetState(false, "Loading appointment details…", isWarningOrError: false);
        }

        public void SetSchedulingAvailability(bool allowed, string? message)
        {
            _schedulingAllowed = allowed;
            tpAppointmentDate.Enabled = allowed;
            pageActionFooter.SetState(
                allowed,
                allowed
                    ? "Select a future appointment date and time, then save."
                    : (string.IsNullOrWhiteSpace(message) ? "Scheduling is restricted for this test." : message),
                isWarningOrError: !allowed);
        }

        public void SetSaving(bool isSaving)
        {
            _isSaving = isSaving;
            tpAppointmentDate.Enabled = !isSaving && _schedulingAllowed;
            pageActionFooter.SetBusy(isSaving, "Saving…");
            if (!isSaving)
                pageActionFooter.PrimaryButtonEnabled = _schedulingAllowed;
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
    }
}
