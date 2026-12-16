#nullable enable
using DVLD.Contracts.Common;
using DVLD.Contracts.Enums;
using DVLD.Contracts.LocalLicenseApplications;
using DVLD.Contracts.Tests;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Features.Applications.Detail;
using DVLD.WinForms.Features.Licenses.LicenseHistory;
using DVLD.WinForms.Shared;
using DVLD.WinForms.Shared.Enums;
using DVLD.WinForms.Shared.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Tests.Appointments.ManageTestAppointments
{
    public class ManageTestAppointmentsPresenter
        : PagedListPresenterBase<IManageTestAppointmentsView, TestAppointmentQueueRowItem, ManageTestAppointmentsQueueResponse>
    {
        private readonly ITestAppointmentsService _testAppointmentsService;
        private readonly Dictionary<int, TestAppointmentQueueRowItem> _loadedApps = new();

        public ManageTestAppointmentsPresenter(
            IManageTestAppointmentsView view,
            ITestAppointmentsService testAppointmentsService,
            AppSession session,
            INavigationService navigationService)
            : base(view, session, navigationService)
        {
            _testAppointmentsService = testAppointmentsService;

            View.ManageAppointmentsRequested += OnManageAppointmentsRequested;
            View.ViewApplicationDetailsRequested += OnViewApplicationDetailsRequested;
            View.ViewLicenseHistoryRequested += OnViewLicenseHistoryRequested;
        }

        protected override int PageSize => 10;
        protected override string LoadFailedFallbackMessage => "Unable to load test appointment queues.";
        protected override string EndpointErrorMessage => "Unable to load test appointments queue.";

        protected override object CaptureFilters()
        {
            int mappedStatusId = View.StatusFilterIndex switch
            {
                1 => (int)ApplicationStatusEnum.New,
                2 => (int)ApplicationStatusEnum.Cancelled,
                3 => (int)ApplicationStatusEnum.Completed,
                _ => 0
            };

            return (View.SearchTerm, View.StageFilterIndex, mappedStatusId);
        }

        protected override Task<ApiResponse<ManageTestAppointmentsQueueResponse>> FetchPageAsync(
            int pageNumber,
            int pageSize,
            object? filterSnapshot,
            CancellationToken cancellationToken)
        {
            var (searchTerm, stageFilterIndex, mappedStatusId) =
                ((string SearchTerm, int StageFilterIndex, int MappedStatusId))filterSnapshot!;
            return _testAppointmentsService.GetQueueAsync(
                pageNumber,
                pageSize,
                searchTerm,
                stageFilterIndex,
                mappedStatusId,
                cancellationToken);
        }

        protected override PagedList<TestAppointmentQueueRowItem> ExtractPage(ManageTestAppointmentsQueueResponse data)
        {
            var rows = data.Applications.Items.Select(MapQueueItem).ToList();
            return new PagedList<TestAppointmentQueueRowItem>(
                rows,
                data.Applications.TotalCount,
                data.Applications.PageNumber,
                data.Applications.PageSize);
        }

        private static TestAppointmentQueueRowItem MapQueueItem(GetAllLocalApplicationsResponse app)
        {
            bool notCancelled = app.StatusId != (int)ApplicationStatusEnum.Cancelled;
            string stageLabel = app.StatusId switch
            {
                (int)ApplicationStatusEnum.Cancelled => "Cancelled",
                (int)ApplicationStatusEnum.Completed => "Ready to Issue",
                _ => app.PassedTest switch
                {
                    0 => "Vision Test",
                    1 => "Written Test",
                    2 => "Street Test",
                    _ => "Ready to Issue"
                }
            };

            string primaryActionText = !notCancelled
                ? "Application Cancelled"
                : app.PassedTest switch
                {
                    0 => "Open Vision Appointments ↗",
                    1 => "Open Written Appointments ↗",
                    2 => "Open Street Appointments ↗",
                    _ => "Inspect Street Appointments ↗"
                };

            TestTypeEnum nextTestType = app.PassedTest switch
            {
                0 => TestTypeEnum.VisionTest,
                1 => TestTypeEnum.WrittenTest,
                _ => TestTypeEnum.StreetTest
            };

            return new TestAppointmentQueueRowItem(
                app.LocalApplicationId,
                app.PersonId,
                app.FullName,
                app.NationalNo,
                app.DrivingClass,
                app.ApplicationDate,
                stageLabel,
                app.PassedTest,
                CanManageTests: notCancelled,
                primaryActionText,
                nextTestType,
                CanOpenVision: notCancelled,
                CanOpenWritten: notCancelled && app.PassedTest >= 1,
                CanOpenStreet: notCancelled && app.PassedTest >= 2);
        }

        protected override void OnPageLoaded(
            ManageTestAppointmentsQueueResponse data,
            PagedList<TestAppointmentQueueRowItem> page)
        {
            _loadedApps.Clear();
            foreach (var item in page.Items)
                _loadedApps[item.LocalApplicationId] = item;

            View.SetKpiSummary(
                data.TotalActiveExamsCount,
                data.VisionQueueCount,
                data.WrittenQueueCount,
                data.StreetQueueCount);
        }

        protected override void OnPageCleared()
        {
            _loadedApps.Clear();
            View.SetKpiSummary(0, 0, 0, 0);
        }

        private void OnManageAppointmentsRequested(object? sender, ScheduleTestEventArgs e)
        {
            if (IsDisposed || e.LocalApplicationId <= 0) return;
            _navigationService.NavigateTo<ListTestAppointmentsPresenter, IListTestAppointmentsView>(
                presenter => presenter.LoadTestAppointmentsAsync(e.LocalApplicationId, e.TestTypeEnum));
        }

        private void OnViewApplicationDetailsRequested(object? sender, int localApplicationId)
        {
            if (IsDisposed || localApplicationId <= 0) return;
            _navigationService.NavigateTo<ApplicationDetailPresenter, IApplicationDetailView>(
                presenter => presenter.LoadApplicationDetails(localApplicationId, StatusMode.ViewMode));
        }

        private void OnViewLicenseHistoryRequested(object? sender, int localApplicationId)
        {
            if (IsDisposed || localApplicationId <= 0) return;

            if (_loadedApps.TryGetValue(localApplicationId, out var app) && app.PersonId > 0)
            {
                int personId = app.PersonId;
                _navigationService.NavigateTo<LicenseHistoryPresenter, ILicenseHistoryView>(
                    presenter => presenter.LoadAsync(personId));
            }
            else
            {
                View.ShowWarning("Unable to resolve applicant details for license history.");
            }
        }

        protected override void OnDisposing()
        {
            View.ManageAppointmentsRequested -= OnManageAppointmentsRequested;
            View.ViewApplicationDetailsRequested -= OnViewApplicationDetailsRequested;
            View.ViewLicenseHistoryRequested -= OnViewLicenseHistoryRequested;
        }
    }
}
