#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.Tests;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Features.Tests.Appointments;
using DVLD.WinForms.Shared;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Tests.ScheduleTest
{
    public class ScheduleTestPresenter : BasePresenter<IScheduleTestView>
    {
        private readonly ITestAppointmentsService _testAppointmentsService;
        private readonly ITestService _testService;
        private readonly IFormFeedback _feedback;

        private int _localApplicationId;
        private TestTypeEnum _testType;
        private bool _isReady;
        private bool _saved;
        private bool _isSaving;

        public ScheduleTestPresenter(
            ITestAppointmentsService testAppointmentsService,
            ITestService testService,
            IFormFeedback feedback,
            IScheduleTestView view,
            AppSession session,
            INavigationService navigationService) : base(view, session, navigationService)
        {
            _testAppointmentsService = testAppointmentsService;
            _testService = testService;
            _feedback = feedback;

            View.SaveRequested += OnSaveRequested;
            View.HasChangesRequested += OnHasChangesRequested;
        }

        private void SetSavingState(bool isSaving)
        {
            _isSaving = isSaving;
            View.SetSaving(isSaving);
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

            ApiResponse<ScheduleTestScreenResponse> response = await _testAppointmentsService.GetScheduleTestContextAsync(
                localApplicationId,
                testTypeEnum,
                ct);
            if (IsDisposed || response.IsCancelled || ct.IsCancellationRequested)
                return;

            if (!response.IsSuccess || response.Data is null)
            {
                string msg = response.GetErrorMessage(
                    "Could not load the test information.",
                    "Could not connect to the API. Please try again.");
                View.SetSchedulingAvailability(false, msg);
                View.ShowError(msg);
                return;
            }

            ScheduleTestScreenResponse screen = response.Data;
            View.DisplayTestInfo(screen);
            _isReady = screen.CanSchedule;
            SetDirty(false);
        }

        private async void OnSaveRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || _isSaving || _saved)
                return;

            if (!_isReady)
            {
                View.ShowWarning("This test cannot be scheduled right now.");
                return;
            }

            DateTime appointmentDate = View.AppointmentDate;
            if (!_feedback.Validate(new ScheduleTestData(appointmentDate), View.Errors))
                return;

            if (!_session.IsLoggedIn || _session.UserId <= 0)
            {
                View.ShowWarning("Please log in before scheduling a test.");
                return;
            }

            var request = new CreateTestRequest
            {
                LocalApplicationId = _localApplicationId,
                AppointmentDate = appointmentDate,
                TestType = _testType
            };

            SetSavingState(true);
            ApiResponse<int> response = await _testService.CreateAppointmentAsync(request);
            if (IsDisposed)
                return;

            if (response.IsUncertain || (response.IsSuccess && response.Data <= 0))
            {
                LockIndeterminateSave("Could not confirm whether the appointment was saved. Refresh the appointments list before trying again.");
                SetSavingState(false);
                return;
            }

            if (!response.IsSuccess)
            {
                SetSavingState(false);
                _feedback.ShowApiError(response, View.Errors, "Could not save the appointment.");
                return;
            }

            _isSaving = false;
            _saved = true;
            _isReady = false;
            SetDirty(false);
            View.SetSchedulingAvailability(false, "Appointment saved.");
            View.ShowSuccess($"Appointment #{response.Data} saved successfully.");
            ReturnToAppointments();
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
