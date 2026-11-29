#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.LocalLicenseApplications;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Features.Licenses;
using DVLD.WinForms.Features.Licenses.LicenseDetails;
using DVLD.WinForms.Shared.Enums;
using DVLD.WinForms.Shared.Validation;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Applications.Detail
{
    public class ApplicationDetailPresenter : EditorPresenterBase<IApplicationDetailView>
    {
        private readonly IApplicationsService _applicationsService;
        private readonly ILicensesService _licensesService;
        private readonly IValidationService _validation;

        private int _localApplicationId;
        private int _applicationId;
        private int? _issuedLicenseId;
        private int _originalLicenseClassId;
        private ApplicationStatusEnum _applicationStatus = ApplicationStatusEnum.New;

        public ApplicationDetailPresenter(
            IApplicationDetailView view,
            AppSession appSession,
            INavigationService navigationService,
            IApplicationsService applicationsService,
            ILicensesService licensesService,
            IValidationService validation)
            : base(view, appSession, navigationService)
        {
            _applicationsService = applicationsService;
            _licensesService = licensesService;
            _validation = validation;

            View.EditRequested += OnEditRequested;
            View.CancelEditRequested += OnCancelEditRequested;
            View.CancelApplicationRequested += OnCancelApplicationRequested;
            View.SaveRequested += OnSaveRequested;
            View.ShowLicenseRequested += OnShowLicenseRequested;
        }

        private void OnEditRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || IsLoading || IsSaving || _localApplicationId <= 0)
                return;

            if (_applicationStatus != ApplicationStatusEnum.New)
                return;

            View.SetMode(StatusMode.EditMode);
        }

        private void OnCancelEditRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || IsLoading || IsSaving)
                return;

            if (_originalLicenseClassId > 0)
                View.ApplicationLicenseClass = _originalLicenseClassId;

            View.SetMode(StatusMode.ViewMode);
        }

        private async void OnShowLicenseRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || IsLoading || IsSaving || _localApplicationId <= 0)
                return;

            if (_issuedLicenseId is null or <= 0)
            {
                View.ShowWarning("No issued driving licence found for this application.");
                return;
            }

            IsLoading = true;
            try
            {
                await ShowModalFromApiAsync(
                    () => _licensesService.GetLicenseDetailAsync(_issuedLicenseId.Value),
                    license => _navigationService.ShowDialog<LicenseCardForm>(form => form.DisplayLicense(license)),
                    View.ShowError,
                    "Unable to load licence details.",
                    "Unable to load licence details. Please try again.",
                    setLoading: View.SetLoading);
            }
            finally
            {
                IsLoading = false;
            }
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
            if (IsDisposed || IsLoading || IsSaving || _localApplicationId <= 0)
                return;

            int classId = View.ApplicationLicenseClass;
            if (!TryValidateMessage(_validation, new ApplicationDetailEditData(classId), out string errorMessage))
            {
                View.ShowWarning(errorMessage);
                return;
            }

            await RunSavingAsync(async () =>
            {
                try
                {
                    ApiResponse result = await _applicationsService.UpdateDrivingLicenseApplication(
                        _localApplicationId,
                        (LicenseClassEnum)View.ApplicationLicenseClass);

                    if (IsDisposed) return;

                    if (!result.IsSuccess)
                    {
                        View.ShowError(result.GetErrorMessage("Unable to save changes."));
                        return;
                    }

                    _originalLicenseClassId = classId;
                    View.SetMode(StatusMode.ViewMode);
                    View.ApplicationLicenseClass = classId;
                    View.ShowSuccess("Application changes saved successfully.");
                }
                catch (Exception)
                {
                    if (!IsDisposed)
                    {
                        View.ShowError(
                            "Unable to confirm whether the changes were saved. " +
                            "Reload the application before trying again.");
                    }
                }
            }, View.SetLoading);
        }

        private async Task OnCancelApplication()
        {
            if (IsDisposed || IsLoading || IsSaving || _applicationId <= 0)
                return;

            if (!View.ConfirmCancel(_localApplicationId))
                return;

            await RunSavingAsync(async () =>
            {
                try
                {
                    ApiResponse result = await _applicationsService.CancelApplication(_applicationId);

                    if (IsDisposed) return;

                    if (!result.IsSuccess)
                    {
                        View.ShowError(result.GetErrorMessage("Unable to cancel the application."));
                        return;
                    }

                    _applicationStatus = ApplicationStatusEnum.Cancelled;
                    View.ApplicationStatus = ApplicationStatusEnum.Cancelled;
                    View.SetMode(StatusMode.ViewMode);
                    View.ShowSuccess("Application cancelled.");
                }
                catch (Exception)
                {
                    if (!IsDisposed)
                    {
                        View.ShowError(
                            "Unable to confirm whether the application was cancelled. " +
                            "Reload it before trying again.");
                    }
                }
            }, View.SetLoading);
        }

        public async Task LoadApplicationDetails(int localApplicationId, StatusMode mode)
        {
            if (IsDisposed || IsLoading || IsSaving)
                return;

            IsLoading = true;
            CancellationToken ct = ResetLoadToken();

            try
            {
                View.SetLoadedState(false);
                View.SetMode(StatusMode.ViewMode);
                View.SetLoading(true);

                await ApplicationDetailInitialized(localApplicationId, mode, ct);
            }
            finally
            {
                IsLoading = false;

                if (!IsDisposed)
                    View.SetLoading(false);
            }
        }

        private async Task ApplicationDetailInitialized(int localApplicationId, StatusMode mode, CancellationToken ct)
        {
            if (IsDisposed || IsSaving) return;

            _localApplicationId = 0;
            _applicationId = 0;
            _issuedLicenseId = null;

            if (localApplicationId <= 0)
            {
                ShowLoadError("Select a valid local application.");
                return;
            }

            try
            {
                var response = await _applicationsService.GetDetailScreenAsync(localApplicationId, ct);
                if (IsDisposed || ct.IsCancellationRequested) return;

                if (!response.IsSuccess || response.Data is null)
                {
                    ShowLoadError(response.GetErrorMessage("Unable to load application details."));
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

                View.SetLoadedState(true);
                View.SetMode(status == ApplicationStatusEnum.New ? mode : StatusMode.ViewMode);
            }
            catch (OperationCanceledException ex) when (IsCallerCancellation(ex, ct))
            {
                // Ignored when navigating away mid-load.
            }
            catch (Exception)
            {
                ShowLoadError("Unable to load application information. Please try again.");
            }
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
