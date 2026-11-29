#nullable enable
using DVLD.Contracts.Tests;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using System;

namespace DVLD.WinForms.Features.Tests.ScheduleTest
{
    public interface IScheduleTestView : IValidatableView
    {
        void DisplayTestInfo(ScheduleTestScreenResponse testInfo);
        void SetLoading(bool isLoading);
        void SetSchedulingAvailability(bool allowed, string? message);
        void ShowSuccess(string message);
        void ShowError(string message);
        void ShowWarning(string message);
        void SetSaving(bool isSaving);
        event EventHandler SaveRequested;
        event EventHandler? HasChangesRequested;

        DateTime AppointmentDate { get; }
    }
}
