#nullable enable
using DVLD.Contracts.Enums;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Features.Tests.RecordTestResult;
using DVLD.WinForms.Features.Tests.ScheduleTest;
using DVLD.WinForms.Shared;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Tests.Appointments
{
    public class ListTestAppointmentsPresenter : BasePresenter<IListTestAppointmentsView>
    {
        private int _localId;
        private TestTypeEnum _testTypeEnum;
        private bool _canSchedule;
        private int _loadVersion;
        private readonly ITestAppointmentsService _testAppointmentsService;
        private readonly ILogger<ListTestAppointmentsPresenter> _logger;
        private readonly Dictionary<int, TestAppointmentRowItem> _appointmentsById = new();

        public ListTestAppointmentsPresenter(
            ITestAppointmentsService testAppointmentsService,
            ILogger<ListTestAppointmentsPresenter> logger,
            IListTestAppointmentsView view,
            AppSession session,
            INavigationService navigationService) : base(view, session, navigationService)
        {
            _testAppointmentsService = testAppointmentsService;
            _logger = logger;
            View.CreateAppointmentRequested += View_CreateAppointmentRequested;
            View.RecordResultRequested += OnRecordResultRequested;
        }

        private void OnRecordResultRequested(object? sender, int appointmentId)
        {
            if (IsDisposed || appointmentId <= 0 || !_appointmentsById.TryGetValue(appointmentId, out var row))
                return;

            if (row.CanRecordResult)
            {
                _navigationService.NavigateTo<RecordTestResultPresenter, IRecordTestResultView>(
                    presenter => presenter.LoadAsync(_localId, _testTypeEnum, appointmentId));
                return;
            }

            View.ShowAppointmentDetails(new TestAppointmentDetailsDialogData(
                row.TestAppointmentId,
                GetTestDisplayName(_testTypeEnum),
                row.LocalDate,
                row.StatusLabel,
                row.PaidFees,
                row.ResultLabel));
        }

        private void View_CreateAppointmentRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || !_canSchedule) return;
            _navigationService.NavigateTo<ScheduleTestPresenter, IScheduleTestView>(
                presenter => presenter.LoadTestInfoAsync(_localId, _testTypeEnum));
        }

        public async Task LoadTestAppointmentsAsync(int localApplicationId, TestTypeEnum testTypeEnum)
        {
            if (IsDisposed || localApplicationId <= 0)
                return;

            _localId = localApplicationId;
            _testTypeEnum = testTypeEnum;
            _canSchedule = false;
            int version = ++_loadVersion;
            CancellationToken ct = ResetLoadToken();
            View.SetSchedulingAvailability(false, "Loading appointment information…");
            try
            {
                var response = await _testAppointmentsService.GetListScreenAsync(localApplicationId, testTypeEnum, ct);
                if (IsDisposed || ct.IsCancellationRequested || version != _loadVersion) return;

                if (!response.IsSuccess || response.Data is null)
                {
                    _logger.LogWarning("Incomplete appointment page response. LocalApplicationId={LocalApplicationId}", localApplicationId);
                    _appointmentsById.Clear();
                    View.DisplayTestAppointments(Array.Empty<TestAppointmentRowItem>());
                    View.SetSchedulingAvailability(false, response.Error.ToDisplayMessage("Unable to load appointment information. Go back and try again."));
                    return;
                }

                var screen = response.Data;
                bool isApplicationCancelled = string.Equals(screen.Application.Status?.Trim(), "Cancelled", StringComparison.OrdinalIgnoreCase);

                var rows = screen.Appointments
                    .OrderBy(a => a.AppointmentDate)
                    .Select(a =>
                    {
                        string statusLabel = a.TestStatus == "Locked" ? "Completed" : "Scheduled";
                        string resultLabel = a.TestResult switch
                        {
                            "Success" => "Passed",
                            "Failure" => "Failed",
                            "Not Taken" => "Not taken",
                            _ => a.TestResult
                        };
                        DateTime localDate = DateTime.SpecifyKind(a.AppointmentDate, DateTimeKind.Utc).ToLocalTime();
                        bool canRecord = !isApplicationCancelled && statusLabel == "Scheduled";
                        return new TestAppointmentRowItem(a.TestAppointmentId, localDate, statusLabel, a.PaidFees, resultLabel, canRecord);
                    })
                    .ToList();

                _appointmentsById.Clear();
                foreach (var row in rows)
                    _appointmentsById[row.TestAppointmentId] = row;

                View.DisplayApplication(screen.Application, testTypeEnum);
                View.DisplayProgress(screen.Roadmap);
                View.DisplayTestAppointments(rows);

                _canSchedule = screen.CanScheduleNewAppointment;
                View.SetSchedulingAvailability(_canSchedule, screen.SchedulingStatusMessage);
            }
            catch (OperationCanceledException ex) when (IsCallerCancellation(ex, ct))
            {
                // Superseded or disposed.
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to load appointments. LocalApplicationId={LocalApplicationId}", localApplicationId);
                if (!IsDisposed && version == _loadVersion)
                {
                    _appointmentsById.Clear();
                    View.DisplayTestAppointments(Array.Empty<TestAppointmentRowItem>());
                    View.SetSchedulingAvailability(false, "Unable to load appointments. Go back and try again.");
                }
            }
        }

        private static string GetTestDisplayName(TestTypeEnum testType) => testType switch
        {
            TestTypeEnum.VisionTest => "Vision Test",
            TestTypeEnum.WrittenTest => "Written Test",
            TestTypeEnum.StreetTest => "Street Test",
            _ => "Test"
        };

        protected override void OnDisposing()
        {
            ++_loadVersion;
            View.CreateAppointmentRequested -= View_CreateAppointmentRequested;
            View.RecordResultRequested -= OnRecordResultRequested;
        }
    }
}
