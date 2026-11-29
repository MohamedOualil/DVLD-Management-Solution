#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.Tests;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Features.Tests.Appointments;
using DVLD.WinForms.Shared.Validation;
using Polly.CircuitBreaker;
using Polly.Timeout;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Tests.RecordTestResult
{
    public class RecordTestResultPresenter : EditorPresenterBase<IRecordTestResultView>
    {
        private readonly ITestAppointmentsService _appointmentsService;
        private readonly ITestService _testService;
        private readonly IValidationService _validation;
        private int _localId;
        private int _appointmentId;
        private TestTypeEnum _testType;
        private bool _ready;
        private bool _saved;

        public RecordTestResultPresenter(
            ITestAppointmentsService appointmentsService,
            ITestService testService,
            IValidationService validation,
            IRecordTestResultView view,
            AppSession session,
            INavigationService navigationService)
            : base(view, session, navigationService)
        {
            _appointmentsService = appointmentsService;
            _testService = testService;
            _validation = validation;
            View.SaveRequested += OnSaveRequested;
            View.HasChangesRequested += View_HasChangesRequested;
        }

        private void View_HasChangesRequested(object? sender, EventArgs e)
        {
            if (_ready && !_saved)
                SetDirty(View.Passed.HasValue || !string.IsNullOrWhiteSpace(View.Notes));
        }

        public async Task LoadAsync(int localApplicationId, TestTypeEnum testType, int appointmentId)
        {
            if (IsDisposed || IsSaving) return;
            _localId = localApplicationId;
            _testType = testType;
            _appointmentId = appointmentId;

            _ready = false;
            _saved = false;
            SetDirty(false);
            CancellationToken ct = ResetLoadToken();

            View.SetRecordingAvailability(false, "Loading appointment information…");
            if (appointmentId <= 0)
            {
                View.SetRecordingAvailability(false, "Invalid appointment ID.");
                return;
            }

            try
            {
                var response = await _appointmentsService.GetRecordContextAsync(appointmentId, ct);
                if (IsDisposed || ct.IsCancellationRequested) return;

                if (!response.IsSuccess || response.Data is null)
                {
                    string err = response.Error.ToDisplayMessage("Unable to load appointment information. Go back and try again.");
                    View.SetRecordingAvailability(false, err);
                    View.ShowError(err);
                    return;
                }

                RecordTestResultScreenResponse screen = response.Data;
                _localId = screen.Application.LocalId;
                _testType = (TestTypeEnum)screen.TestTypeId;

                View.DisplayScreen(screen);

                _ready = screen.CanRecordResult;
                SetDirty(false);
                View.SetRecordingAvailability(_ready, screen.AvailabilityMessage);
            }
            catch (OperationCanceledException ex) when (IsCallerCancellation(ex, ct))
            {
                // Superseded or disposed.
            }
            catch (TimeoutRejectedException)
            {
                if (!IsDisposed)
                    View.SetRecordingAvailability(false, "Loading timed out. Go back and try again.");
            }
            catch (BrokenCircuitException)
            {
                if (!IsDisposed)
                    View.SetRecordingAvailability(false, "The server is temporarily unavailable. Go back and try again.");
            }
            catch (Exception)
            {
                if (!IsDisposed)
                    View.SetRecordingAvailability(false, "Unable to load appointment information. Go back and try again.");
            }
        }

        private async void OnSaveRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || !_ready || IsSaving || _saved) return;
            var input = new RecordTestResultData(View.Passed, View.Notes);
            if (!TryValidateMessage(_validation, input, out string errorMessage) || input.Passed is not bool passed)
            {
                View.ShowWarning(string.IsNullOrEmpty(errorMessage)
                    ? "Select Pass or Fail before saving."
                    : errorMessage);
                return;
            }
            if (!_session.IsLoggedIn || _session.UserId <= 0)
            {
                View.ShowWarning("Please log in before recording a result.");
                return;
            }

            var request = new TakeTestRequest
            {
                TestAppointmentId = _appointmentId,
                Result = passed ? TestResult.Success : TestResult.Failure,
                Notes = string.IsNullOrWhiteSpace(View.Notes) ? null : View.Notes.Trim(),
            };

            await RunSavingAsync(async () =>
            {
                try
                {
                    var response = await _testService.RecordTestResultAsync(request);
                    if (IsDisposed) return;
                    if (!response.IsSuccess)
                    {
                        if (response.Error is { Status: <= 0 or 408 or >= 500 })
                        {
                            RequireRefresh();
                            return;
                        }

                        View.ShowError(response.Error.ToDisplayMessage("Could not save the test result."));
                        return;
                    }
                    if (response.Data is null || !response.Data.IsSuccess || response.Data.Value <= 0)
                    {
                        RequireRefresh();
                        return;
                    }
                    _saved = true;
                    _ready = false;
                    SetDirty(false);
                    View.SetRecordingAvailability(false, "Test result saved.");
                    View.ShowSuccess($"Test result #{response.Data.Value} saved successfully.");
                }
                catch (TimeoutRejectedException)
                {
                    if (!IsDisposed) RequireRefresh();
                }
                catch (BrokenCircuitException)
                {
                    if (!IsDisposed) RequireRefresh();
                }
                catch (Exception)
                {
                    if (!IsDisposed) RequireRefresh();
                }
            }, View.SetSaving);

            if (!IsDisposed && _saved) ReturnToAppointments();
        }

        private void RequireRefresh()
        {
            _ready = false;
            SetDirty(false);
            const string msg = "The save could not be confirmed. Go back and refresh appointments to check whether the result was saved.";
            View.SetRecordingAvailability(false, msg);
            View.ShowWarning(msg);
        }

        private void ReturnToAppointments()
        {
            _navigationService.HasChanges = false;
            _navigationService.ReplaceCurrent<ListTestAppointmentsPresenter, IListTestAppointmentsView>(
                presenter => presenter.LoadTestAppointmentsAsync(_localId, _testType));
        }

        protected override void OnDisposing()
        {
            View.SaveRequested -= OnSaveRequested;
            View.HasChangesRequested -= View_HasChangesRequested;
        }
    }
}
