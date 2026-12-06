#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.LocalLicenseApplications;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Features.Licenses;
using DVLD.WinForms.Features.Licenses.LicenseDetails;
using DVLD.WinForms.Shared.Enums;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Applications.Detail
{
    public class ApplicationDetailPresenter : BasePresenter<IApplicationDetailView>
    {
        private readonly IApplicationsService _applicationsService;
        private readonly ILicensesService _licensesService;
        private readonly IFormFeedback _feedback;

        private int _localApplicationId;
        private int _applicationId;
        private int? _issuedLicenseId;
        private int _originalLicenseClassId;
        private ApplicationStatusEnum _applicationStatus = ApplicationStatusEnum.New;
        private bool _isLoading;
        private bool _isSaving;

        public ApplicationDetailPresenter(
            IApplicationDetailView view,
            AppSession appSession,
            INavigationService navigationService,
            IApplicationsService applicationsService,
            ILicensesService licensesService,
            IFormFeedback feedback)
            : base(view, appSession, navigationService)
        {
            _applicationsService = applicationsService;
            _licensesService = licensesService;
            _feedback = feedback;

            View.EditRequested += OnEditRequested;
            View.CancelEditRequested += OnCancelEditRequested;
            View.CancelApplicationRequested += OnCancelApplicationRequested;
            View.SaveRequested += OnSaveRequested;
            View.ShowLicenseRequested += OnShowLicenseRequested;
        }

        private void OnEditRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || _isLoading || _isSaving || _localApplicationId <= 0)
                return;

            if (_applicationStatus != ApplicationStatusEnum.New)
                return;

            View.SetMode(StatusMode.EditMode);
        }

        private void OnCancelEditRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || _isLoading || _isSaving)
                return;

            if (_originalLicenseClassId > 0)
                View.ApplicationLicenseClass = _originalLicenseClassId;

            View.SetMode(StatusMode.ViewMode);
        }

        private void SetLoadingState(bool isLoading)
        {
            _isLoading = isLoading;
            View.SetLoading(isLoading);
        }

        private void SetSavingState(bool isSaving)
        {
            _isSaving = isSaving;
            View.SetLoading(isSaving);
        }

        private async void OnShowLicenseRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || _isLoading || _isSaving || _localApplicationId <= 0)
                return;

            if (_issuedLicenseId is null or <= 0)
            {
                View.ShowWarning("No issued driving licence found for this application.");
                return;
            }

            await ShowModalFromApiAsync(
                () => _licensesService.GetLicenseDetailAsync(_issuedLicenseId.Value),
                license => _navigationService.ShowDialog<LicenseCardForm>(form => form.DisplayLicense(license)),
                View.ShowError,
                "Unable to load licence details.",
                "Unable to load licence details. Please try again.",
                setLoading: SetLoadingState);
        }

        private async void OnSaveRequested(object? sender, EventArgs e)
        {
            await OnSaveEditApplication();
        }

        private async void OnCancelApplicationRequested(object? sender, EventArgs e)
        {
            await OnCancelApplication();
        }

        private async Task OnSaveEditApplication()
        {
            if (IsDisposed || _isLoading || _isSaving || _localApplicationId <= 0)
                return;

            int classId = View.ApplicationLicenseClass;
            if (!_feedback.Validate(new ApplicationDetailEditData(classId), out string errorMessage))
            {
                View.ShowWarning(errorMessage);
                return;
            }

            SetSavingState(true);
            ApiResponse response = await _applicationsService.UpdateDrivingLicenseApplication(
                _localApplicationId,
                (LicenseClassEnum)classId);

            if (IsDisposed)
                return;

            SetSavingState(false);

            if (!response.IsSuccess)
            {
                View.ShowError(response.GetErrorMessage(
                    "Unable to save changes.",
                    "Unable to confirm whether the changes were saved. Reload the application before trying again."));
                return;
            }

            _originalLicenseClassId = classId;
            View.SetMode(StatusMode.ViewMode);
            View.ApplicationLicenseClass = classId;
            View.ShowSuccess("Application changes saved successfully.");
        }

        private async Task OnCancelApplication()
        {
            if (IsDisposed || _isLoading || _isSaving || _applicationId <= 0)
                return;

            if (!View.ConfirmCancel(_localApplicationId))
                return;

            SetSavingState(true);
            ApiResponse response = await _applicationsService.CancelApplication(_applicationId);
            if (IsDisposed)
                return;

            SetSavingState(false);

            if (!response.IsSuccess)
            {
                View.ShowError(response.GetErrorMessage(
                    "Unable to cancel the application.",
                    "Unable to confirm whether the application was cancelled. Reload it before trying again."));
                return;
            }

            _applicationStatus = ApplicationStatusEnum.Cancelled;
            View.ApplicationStatus = ApplicationStatusEnum.Cancelled;
            View.SetMode(StatusMode.ViewMode);
            SyncShellHeader();
            View.ShowSuccess("Application cancelled.");
        }

        public async Task LoadApplicationDetails(int localApplicationId, StatusMode mode)
        {
            if (IsDisposed || _isLoading || _isSaving)
                return;

            _localApplicationId = 0;
            _applicationId = 0;
            _issuedLicenseId = null;
            View.SetLoadedState(false);
            View.SetMode(StatusMode.ViewMode);

            if (localApplicationId <= 0)
            {
                ShowLoadError("Select a valid local application.");
                return;
            }

            CancellationToken ct = ResetLoadToken();
            SetLoadingState(true);

            ApiResponse<LocalApplicationDetailScreenResponse> response =
                await _applicationsService.GetDetailScreenAsync(localApplicationId, ct);

            if (IsDisposed || response.IsCancelled || ct.IsCancellationRequested)
                return;

            SetLoadingState(false);

            if (!response.IsSuccess || response.Data is null)
            {
                ShowLoadError(response.GetErrorMessage(
                    "Unable to load application details.",
                    "Unable to load application information. Please try again."));
                return;
            }

            LocalApplicationDetailScreenResponse screen = response.Data;

            if (screen.LocalApplicationId != localApplicationId ||
                screen.TestRoadmap.LocalApplicationId != localApplicationId)
            {
                ShowLoadError("The returned details do not match the selected application.");
                return;
            }

            if (screen.ApplicationId <= 0 || screen.Applicant.PersonId <= 0)
            {
                ShowLoadError("The application contains invalid information.");
                return;
            }

            if (!Enum.TryParse<ApplicationStatusEnum>(screen.Status, ignoreCase: true, out var status) ||
                !Enum.IsDefined(typeof(ApplicationStatusEnum), status))
            {
                ShowLoadError("The application has an unknown status.");
                return;
            }

            if (!Enum.IsDefined(typeof(LicenseClassEnum), screen.LicenseClassId))
            {
                ShowLoadError("The application has an unknown licence class.");
                return;
            }

            _applicationStatus = status;
            View.ApplicationStatus = status;
            View.StatusDate = screen.LastStatusDate?.ToString("dd/MM/yyyy") ?? "—";
            View.CreatedBy = screen.CreatedBy;
            View.ApplicationId = screen.ApplicationId.ToString();
            View.LocalApplicationId = screen.LocalApplicationId.ToString();
            View.ApplicationType = screen.ApplicationType;
            View.ApplicationLicenseClass = screen.LicenseClassId;
            View.Fees = screen.PaidFees.ToString("C");

            View.LoadPersonInfo(screen.Applicant);
            View.LoadTestRoadmap(screen.TestRoadmap);

            _localApplicationId = screen.LocalApplicationId;
            _applicationId = screen.ApplicationId;
            _issuedLicenseId = screen.IssuedLicenseId;
            _originalLicenseClassId = screen.LicenseClassId;

            SyncShellHeader();
            View.SetLoadedState(true);
            View.SetMode(status == ApplicationStatusEnum.New ? mode : StatusMode.ViewMode);
        }

        private void SyncShellHeader()
        {
            if (IsDisposed || _localApplicationId <= 0)
                return;

            var (badgeText, badgeTone) = _applicationStatus switch
            {
                ApplicationStatusEnum.Completed => ("Completed", HeaderBadgeTone.Success),
                ApplicationStatusEnum.Cancelled => ("Cancelled", HeaderBadgeTone.Danger),
                _ => ("New Application", HeaderBadgeTone.Info)
            };

            _navigationService.SetPageHeader(
                title: $"Application #{_localApplicationId}",
                badgeText: badgeText,
                badgeTone: badgeTone);
        }

        private void ShowLoadError(string message)
        {
            if (IsDisposed)
                return;

            View.SetLoadedState(false);
            View.ShowError(message);
        }

        protected override void OnDisposing()
        {
            View.EditRequested -= OnEditRequested;
            View.CancelEditRequested -= OnCancelEditRequested;
            View.CancelApplicationRequested -= OnCancelApplicationRequested;
            View.SaveRequested -= OnSaveRequested;
            View.ShowLicenseRequested -= OnShowLicenseRequested;
        }
    }
}
