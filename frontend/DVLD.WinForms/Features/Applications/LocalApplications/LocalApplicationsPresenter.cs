#nullable enable
using DVLD.Contracts.Common;
using DVLD.Contracts.Enums;
using DVLD.Contracts.LocalLicenseApplications;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Features.Applications.Detail;
using DVLD.WinForms.Features.Applications.IssueDrivingLicense;
using DVLD.WinForms.Features.Licenses;
using DVLD.WinForms.Features.Licenses.LicenseDetails;
using DVLD.WinForms.Features.Licenses.LicenseHistory;
using DVLD.WinForms.Features.Tests.Appointments;
using DVLD.WinForms.Shared;
using DVLD.WinForms.Shared.Enums;
using DVLD.WinForms.Shared.Events;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Applications.LocalApplications
{
    public class LocalApplicationsPresenter : PagedListPresenterBase<ILocalApplicationsTabView, GetAllLocalApplicationsResponse>
    {
        private readonly IApplicationsService _applicationsService;
        private readonly ILicensesService _licensesService;
        private readonly Dictionary<int, GetAllLocalApplicationsResponse> _loadedApps = new();

        public LocalApplicationsPresenter(
            ILocalApplicationsTabView view,
            IApplicationsService applicationsService,
            ILicensesService licensesService,
            AppSession session,
            INavigationService navigationService)
            : base(view, session, navigationService)
        {
            _applicationsService = applicationsService;
            _licensesService = licensesService;

            View.OpeningActionMenu += OnOpeningActionMenu;
            View.ApplicationDetailsRequested += OnApplicationDetailsRequested;
            View.CancelApplicationRequested += OnCancelApplicationRequested;
            View.DeleteApplicationRequested += OnDeleteApplicationRequested;
            View.ScheduleTestRequested += OnScheduleTestRequested;
            View.IssueDrivingLicenseRequested += OnIssueDrivingLicenseRequested;
            View.ViewLicenseRequested += OnViewLicenseRequested;
            View.LicenseHistoryRequested += OnLicenseHistoryRequested;
        }

        protected override int PageSize => 10;
        protected override string LoadFailedFallbackMessage => "Could not load applications.";
        protected override string EndpointErrorMessage => "Could not load applications. Please try again.";

        protected override object CaptureFilters() => (View.SearchTerm, View.SelectedFilterIndex);

        protected override Task<ApiResponse<PagedList<GetAllLocalApplicationsResponse>>> FetchPageAsync(
            int pageNumber,
            int pageSize,
            object? filterSnapshot,
            CancellationToken cancellationToken)
        {
            var (searchTerm, statusId) = ((string SearchTerm, int SelectedFilterIndex))filterSnapshot!;
            return _applicationsService.GetAllLocalApplicationsAsync(
                pageNumber,
                pageSize,
                searchTerm,
                statusId,
                cancellationToken);
        }

        protected override void OnPageLoaded(
            PagedList<GetAllLocalApplicationsResponse> data,
            PagedList<GetAllLocalApplicationsResponse> page)
        {
            _loadedApps.Clear();
            foreach (var item in page.Items)
                _loadedApps[item.LocalApplicationId] = item;
        }

        protected override void OnPageCleared()
        {
            _loadedApps.Clear();
        }

        private void OnOpeningActionMenu(object? sender, ApplicationMenuEventArgs e)
        {
            View.IsEditOptionEnabled = false;
            View.IsDeleteOptionEnabled = false;
            View.IsCancelOptionEnabled = false;
            View.IsScheduleTestOptionEnabled = false;
            View.IsIssueLicenseOptionEnabled = false;
            View.IsViewLicenseOptionEnabled = false;
            View.IsScheduleVisionTestEnabled = false;
            View.IsScheduleWrittenTestEnabled = false;
            View.IsScheduleStreetTestEnabled = false;

            switch (e.Status)
            {
                case ApplicationStatusEnum.Cancelled:
                    break;

                case ApplicationStatusEnum.Completed:
                    View.IsViewLicenseOptionEnabled = true;
                    break;

                case ApplicationStatusEnum.New:
                    View.IsEditOptionEnabled = true;
                    View.IsDeleteOptionEnabled = true;
                    View.IsCancelOptionEnabled = true;
                    View.IsScheduleTestOptionEnabled = e.PassedTests != PassedTestEnum.PassAllTest;
                    ApplyTestMenuPermissions(e.PassedTests);
                    break;
            }
        }

        private void ApplyTestMenuPermissions(PassedTestEnum passedTests)
        {
            switch (passedTests)
            {
                case PassedTestEnum.NoTestPass:
                    View.IsScheduleVisionTestEnabled = true;
                    break;
                case PassedTestEnum.VisionPass:
                    View.IsScheduleWrittenTestEnabled = true;
                    break;
                case PassedTestEnum.VisionWritingPass:
                    View.IsScheduleStreetTestEnabled = true;
                    break;
                case PassedTestEnum.PassAllTest:
                    View.IsIssueLicenseOptionEnabled = true;
                    break;
            }
        }

        private void OnApplicationDetailsRequested(object? sender, PageModeEventArgs e)
        {
            if (IsDisposed) return;

            _navigationService.NavigateTo<ApplicationDetailPresenter, IApplicationDetailView>(
                presenter => presenter.LoadApplicationDetails(e.Id, e.Mode));
        }

        private async void OnCancelApplicationRequested(object? sender, int localApplicationId)
        {
            if (IsDisposed || IsActionBusy || localApplicationId <= 0) return;

            int applicationId = _loadedApps.TryGetValue(localApplicationId, out var app) ? app.ApplicationId : 0;
            if (applicationId <= 0)
            {
                View.ShowError("Unable to resolve the underlying application ID.");
                return;
            }

            if (!View.ConfirmCancel(localApplicationId))
                return;

            await RunActionAsync(async () =>
            {
                try
                {
                    var result = await _applicationsService.CancelApplication(applicationId);
                    if (IsDisposed) return;

                    if (result.IsSuccess)
                        await LoadPageAsync();
                    else
                        View.ShowError(result.Error.ToDisplayMessage("Unable to cancel the application."));
                }
                catch
                {
                    if (!IsDisposed)
                        View.ShowError("Unable to reach the server to cancel the application.");
                }
            });
        }

        private async void OnDeleteApplicationRequested(object? sender, int localId)
        {
            if (IsDisposed || IsActionBusy || localId <= 0) return;

            if (!View.ConfirmDelete(localId))
                return;

            await RunActionAsync(async () =>
            {
                try
                {
                    var result = await _applicationsService.DeleteApplication(localId);
                    if (IsDisposed) return;

                    if (result.IsSuccess)
                        await LoadPageAsync();
                    else
                        View.ShowError(result.Error.ToDisplayMessage("Unable to delete the application."));
                }
                catch
                {
                    if (!IsDisposed)
                        View.ShowError("Unable to reach the server to delete the application.");
                }
            });
        }

        private void OnScheduleTestRequested(object? sender, ScheduleTestEventArgs e)
        {
            if (IsDisposed) return;

            _navigationService.NavigateTo<ListTestAppointmentsPresenter, IListTestAppointmentsView>(
                presenter => presenter.LoadTestAppointmentsAsync(e.LocalApplicationId, e.TestTypeEnum));
        }

        private void OnIssueDrivingLicenseRequested(object? sender, int localApplicationId)
        {
            if (IsDisposed) return;

            _navigationService.NavigateTo<IssueDrivingLicensePresenter, IIssueDrivingLicenseView>(
                presenter => presenter.LoadAsync(localApplicationId));
        }

        private async void OnViewLicenseRequested(object? sender, int localApplicationId)
        {
            if (IsDisposed || localApplicationId <= 0)
                return;

            int? licenseId = _loadedApps.TryGetValue(localApplicationId, out var app)
                ? app.IssuedLicenseId
                : null;

            if (licenseId is null or <= 0)
            {
                View.ShowError("No issued driving license found for this application.");
                return;
            }

            await ShowModalFromApiAsync(
                () => _licensesService.GetLicenseDetailAsync(licenseId.Value),
                license => _navigationService.ShowDialog<LicenseCardForm>(form => form.DisplayLicense(license)),
                View.ShowError,
                "Unable to load license details.",
                "Unable to load license details. Please try again.");
        }

        private void OnLicenseHistoryRequested(object? sender, int localApplicationId)
        {
            if (IsDisposed || localApplicationId <= 0)
                return;

            int personId = _loadedApps.TryGetValue(localApplicationId, out var app)
                ? app.PersonId
                : 0;

            if (personId <= 0)
            {
                View.ShowError("Unable to resolve applicant details for license history.");
                return;
            }

            _navigationService.NavigateTo<LicenseHistoryPresenter, ILicenseHistoryView>(
                presenter => presenter.LoadAsync(personId));
        }

        protected override void OnDisposing()
        {
            View.OpeningActionMenu -= OnOpeningActionMenu;
            View.ApplicationDetailsRequested -= OnApplicationDetailsRequested;
            View.CancelApplicationRequested -= OnCancelApplicationRequested;
            View.DeleteApplicationRequested -= OnDeleteApplicationRequested;
            View.ScheduleTestRequested -= OnScheduleTestRequested;
            View.IssueDrivingLicenseRequested -= OnIssueDrivingLicenseRequested;
            View.ViewLicenseRequested -= OnViewLicenseRequested;
            View.LicenseHistoryRequested -= OnLicenseHistoryRequested;
        }
    }
}
