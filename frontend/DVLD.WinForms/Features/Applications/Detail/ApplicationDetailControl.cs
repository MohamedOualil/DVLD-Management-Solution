#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.Persons;
using DVLD.Contracts.Tests;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Dialogs;
using DVLD.WinForms.Shared.Enums;
using DVLD.WinForms.Shared.Helpers;
using DVLD.WinForms.Shared.Notifications;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Applications.Detail
{
    public partial class ApplicationDetailControl : UserControl, IApplicationDetailView
    {
        private static readonly Image EditWhiteIcon = Properties.Resources.icons8_edit_white_32;

        private ApplicationStatusEnum _applicationStatus = ApplicationStatusEnum.New;
        private StatusMode _mode = StatusMode.ViewMode;
        private bool _isLoaded;
        private readonly ScreenStateComponent _screenState;

        public event EventHandler? EditRequested;
        public event EventHandler? CancelEditRequested;
        public event EventHandler? CancelApplicationRequested;
        public event EventHandler? ShowLicenseRequested;
        public event EventHandler? SaveRequested;

        public ApplicationDetailControl()
        {
            InitializeComponent();
            DoubleBuffered = true;

            EditButton.Image = EditWhiteIcon;

            WireFooterEvents();
            ApplyModeAndStatus();

            _screenState = new ScreenStateComponent(this)
                .UseFooter(pageActionFooter, loadingText: "Loading…", allowCancelWhileLoading: false)
                .LockWhileLoading(pageLayout)
                .UseWaitCursor()
                .OnLoadingChanged(isLoading =>
                {
                    if (isLoading && _mode == StatusMode.EditMode)
                        pageActionFooter.SetBusy(true, "Saving…");

                    if (!isLoading)
                        ApplyModeAndStatus();
                });
        }

        private void WireFooterEvents()
        {
            pageActionFooter.PrimaryActionRequested += (_, _) =>
            {
                if (_mode == StatusMode.EditMode)
                    SaveRequested?.Invoke(this, EventArgs.Empty);
                else
                    ShowLicenseRequested?.Invoke(this, EventArgs.Empty);
            };

            pageActionFooter.SecondaryActionRequested += (_, _) =>
                CancelEditRequested?.Invoke(this, EventArgs.Empty);
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ApplicationId
        {
            get => applicationMetadataCard.ApplicationId.TrimStart('#');
            set => applicationMetadataCard.ApplicationId = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string LocalApplicationId
        {
            get => applicationMetadataCard.LocalApplicationId.TrimStart('#');
            set => applicationMetadataCard.LocalApplicationId = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string StatusDate { set => applicationMetadataCard.StatusDateText = value; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CreatedBy { set => applicationMetadataCard.CreatedBy = value; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ApplicationType { set => applicationMetadataCard.ApplicationType = value; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Fees { set => applicationMetadataCard.PaidFeesText = value; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int ApplicationLicenseClass
        {
            get => applicationMetadataCard.SelectedLicenseClassId;
            set => applicationMetadataCard.SelectedLicenseClassId = value;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ApplicationStatusEnum ApplicationStatus
        {
            set
            {
                _applicationStatus = value;
                applicationMetadataCard.ApplicationStatus = value;

                var tone = value switch
                {
                    ApplicationStatusEnum.Completed => HeaderBadgeTone.Success,
                    ApplicationStatusEnum.Cancelled => HeaderBadgeTone.Danger,
                    _ => HeaderBadgeTone.Info
                };
                var (fill, border, fore) = UITheme.GetBadgeColors(tone);

                statusButton.Text = $"● {value}";
                statusButton.FillColor = fill;
                statusButton.BorderColor = border;
                statusButton.ForeColor = fore;
                statusButton.DisabledState.FillColor = fill;
                statusButton.DisabledState.BorderColor = border;
                statusButton.DisabledState.ForeColor = fore;

                ApplyModeAndStatus();
            }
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

        public void SetLoading(bool isLoading) => _screenState.SetLoading(isLoading);

        public void SetLoadedState(bool isLoaded)
        {
            _isLoaded = isLoaded;
            ApplyModeAndStatus();
        }

        public void LoadPersonInfo(PersonResponse personDto)
        {
            personDetailControl1.PersonInitialized(personDto);
        }

        public void LoadTestRoadmap(TestRoadmapResponse testResultsRoadmapDto)
        {
            testRoadmapControl.Bind(testResultsRoadmapDto);
        }

        public void SetMode(StatusMode mode)
        {
            _mode = mode;
            ApplyModeAndStatus();
        }

        private void ApplyModeAndStatus()
        {
            bool isEdit = _mode == StatusMode.EditMode;
            bool canModify = _isLoaded && _applicationStatus == ApplicationStatusEnum.New;
            bool isCompleted = _isLoaded && _applicationStatus == ApplicationStatusEnum.Completed;

            applicationMetadataCard.IsLicenseClassEditable = isEdit;
            EditButton.Visible = !isEdit;
            CancelButton.Visible = !isEdit;
            EditButton.Enabled = canModify;
            CancelButton.Enabled = canModify;

            if (isEdit)
            {
                pageActionFooter.ShowSecondaryButton = true;
                pageActionFooter.SecondaryButtonText = "Cancel Edit";
                pageActionFooter.PrimaryButtonText = "Save Changes";
                pageActionFooter.SetState(true, "Choose a new licence class and click Save Changes to apply.");
            }
            else
            {
                pageActionFooter.ShowSecondaryButton = false;
                pageActionFooter.PrimaryButtonText = "Show Licence";
                pageActionFooter.SetState(
                    isCompleted,
                    isCompleted
                        ? "Application completed — open the issued driving licence card."
                        : "Licence details are available after the application is completed.");
            }
        }

        public bool ConfirmCancel(int localApplicationId)
        {
            return ConfirmDialog.Confirm(
                FindForm(),
                "Cancel Application",
                "Cancelling this application marks it as permanently cancelled and prevents further test scheduling.",
                confirmText: "Cancel Application",
                cancelText: "Keep Active",
                tone: ConfirmDialogTone.Warning,
                detailBadge: $"Local Application #{localApplicationId}");
        }

        private void CancelButton_Click(object? sender, EventArgs e)
        {
            CancelApplicationRequested?.Invoke(this, EventArgs.Empty);
        }

        private void EditButton_Click(object? sender, EventArgs e)
        {
            EditRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
