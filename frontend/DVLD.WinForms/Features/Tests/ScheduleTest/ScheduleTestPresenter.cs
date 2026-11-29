#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.Tests;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Features.Tests.Appointments;
using DVLD.WinForms.Shared;
using DVLD.WinForms.Shared.Validation;
using Polly.CircuitBreaker;
using Polly.Timeout;
using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Tests.ScheduleTest
{
    public class ScheduleTestPresenter : EditorPresenterBase<IScheduleTestView>
    {
        private readonly ITestAppointmentsService _testAppointmentsService;
        private readonly ITestService _testService;
        private readonly IValidationService _validation;

        private int _localApplicationId;
        private TestTypeEnum _testType;
        private bool _isReady;
        private bool _saved;

        public ScheduleTestPresenter(
            ITestAppointmentsService testAppointmentsService,
            ITestService testService,
            IValidationService validation,
            IScheduleTestView view,
            AppSession session,
            INavigationService navigationService) : base(view, session, navigationService)
        {
            _testAppointmentsService = testAppointmentsService;
            _testService = testService;
            _validation = validation;

            View.SaveRequested += OnSaveRequested;
            View.HasChangesRequested += OnHasChangesRequested;
        }

        private void OnHasChangesRequested(object? sender, EventArgs e)
        {
            if (_isReady && !_saved)
                SetDirty(true);
        }

        public async Task LoadTestInfoAsync(int localApplicationId, TestTypeEnum testTypeEnum)
        {
            if (IsDisposed)
                return;

            _localApplicationId = localApplicationId;
            _testType = testTypeEnum;
            _isReady = false;
            _saved = false;
            SetDirty(false);

            CancellationToken ct = ResetLoadToken();
            View.SetLoading(true);

            try
            {
                var response = await _testAppointmentsService.GetScheduleTestContextAsync(
                    localApplicationId,
                    testTypeEnum,
                    ct);
                if (IsDisposed || ct.IsCancellationRequested) return;

                if (!response.IsSuccess || response.Data is null)
                {
                    string err = response.Error.ToDisplayMessage("Could not load the test information.");
                    View.SetSchedulingAvailability(false, err);
                    View.ShowError(err);
                    return;
                }

                ScheduleTestScreenResponse screen = response.Data;
                View.DisplayTestInfo(screen);
                _isReady = screen.CanSchedule;
                SetDirty(false);
            }
            catch (OperationCanceledException ex) when (IsCallerCancellation(ex, ct))
            {
                // Superseded or disposed.
            }
            catch (TimeoutRejectedException)
            {
                if (!IsDisposed)
                {
                    const string msg = "Loading timed out. Please try again.";
                    View.SetSchedulingAvailability(false, msg);
                    View.ShowError(msg);
                }
            }
            catch (BrokenCircuitException)
            {
                if (!IsDisposed)
                {
                    const string msg = "The server is temporarily unavailable. Please try again shortly.";
                    View.SetSchedulingAvailability(false, msg);
                    View.ShowError(msg);
                }
            }
            catch (HttpRequestException)
            {
                if (!IsDisposed)
                {
                    const string msg = "Could not connect to the API. Please try again.";
                    View.SetSchedulingAvailability(false, msg);
                    View.ShowError(msg);
                }
            }
            catch (TaskCanceledException)
            {
                if (!IsDisposed)
                {
                    const string msg = "Loading timed out. Please try again.";
                    View.SetSchedulingAvailability(false, msg);
                    View.ShowError(msg);
                }
            }
            catch (Exception)
            {
                if (!IsDisposed)
                {
                    const string msg = "An unexpected error occurred while loading test information.";
                    View.SetSchedulingAvailability(false, msg);
                    View.ShowError(msg);
                }
            }
        }

        private async void OnSaveRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || IsSaving || _saved)
                return;

            if (!_isReady)
            {
                View.ShowWarning("This test cannot be scheduled right now.");
                return;
            }

            DateTime appointmentDate = View.AppointmentDate;
            if (!TryValidate(_validation, new ScheduleTestData(appointmentDate)))
                return;

            if (!_session.IsLoggedIn || _session.UserId <= 0)
            {
                View.ShowWarning("Please log in before scheduling a test.");
                return;
            }

            await RunSavingAsync(async () =>
            {
                try
                {
                    var request = new CreateTestRequest
                    {
                        LocalApplicationId = _localApplicationId,
                        AppointmentDate = appointmentDate,
                        TestType = _testType
                    };

                    var response = await _testService.CreateAppointmentAsync(request);
                    if (IsDisposed) return;

                    if (!response.IsSuccess)
                    {
                        if (response.Error is { Status: <= 0 or 408 or >= 500 })
                        {
                            LockIndeterminateSave("The appointment save could not be confirmed. Refresh the appointments list before trying again.");
                            return;
                        }

                        ApplyApiError(response.Error, "Could not save the appointment.");
                        return;
                    }

                    _saved = true;
                    _isReady = false;
                    SetDirty(false);
                    View.SetSchedulingAvailability(false, "Appointment saved.");
                    View.ShowSuccess($"Appointment #{response.Data} saved successfully.");
                }
                catch (TimeoutRejectedException)
                {
                    LockIndeterminateSave("The request timed out. Refresh the appointments list before trying again to check whether it was saved.");
                }
                catch (BrokenCircuitException)
                {
                    LockIndeterminateSave("The connection was interrupted. Refresh the appointments list before trying again to verify whether the appointment was saved.");
                }
                catch (HttpRequestException)
                {
                    LockIndeterminateSave("Could not confirm whether the appointment was saved due to a connection error. Refresh the appointments list before trying again.");
                }
                catch (TaskCanceledException)
                {
                    LockIndeterminateSave("The request timed out. Refresh the appointments list before trying again to check whether it was saved.");
                }
                catch (Exception)
                {
                    LockIndeterminateSave("An unexpected error occurred. Refresh the appointments list before trying again.");
                }
            }, View.SetSaving);

            if (!IsDisposed && _saved)
            {
                ReturnToAppointments();
            }
        }

        private void LockIndeterminateSave(string message)
        {
            if (IsDisposed)
                return;

            _isReady = false;
            SetDirty(false);
            View.SetSchedulingAvailability(false, message);
            View.ShowWarning(message);
        }

        protected override void OnDisposing()
        {
            View.SaveRequested -= OnSaveRequested;
            View.HasChangesRequested -= OnHasChangesRequested;
        }

        private void ReturnToAppointments()
        {
            _navigationService.HasChanges = false;
            _navigationService.ReplaceCurrent<
                ListTestAppointmentsPresenter,
                IListTestAppointmentsView>(presenter =>
                    presenter.LoadTestAppointmentsAsync(_localApplicationId, _testType));
        }
    }
}
