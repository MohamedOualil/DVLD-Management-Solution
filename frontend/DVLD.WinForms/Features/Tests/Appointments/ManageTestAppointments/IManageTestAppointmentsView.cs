#nullable enable
using DVLD.Contracts.Enums;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Events;
using System;

namespace DVLD.WinForms.Features.Tests.Appointments.ManageTestAppointments
{
    public sealed record TestAppointmentQueueRowItem(
        int LocalApplicationId,
        int PersonId,
        string FullName,
        string NationalNo,
        string DrivingClass,
        DateTime ApplicationDate,
        string StageLabel,
        int PassedTests,
        bool CanManageTests,
        string PrimaryActionText,
        TestTypeEnum NextTestType,
        bool CanOpenVision,
        bool CanOpenWritten,
        bool CanOpenStreet);

    public interface IManageTestAppointmentsView : ILoadablePagedListView<TestAppointmentQueueRowItem>
    {
        event EventHandler<ScheduleTestEventArgs>? ManageAppointmentsRequested;
        event EventHandler<int>? ViewApplicationDetailsRequested;
        event EventHandler<int>? ViewLicenseHistoryRequested;

        int StageFilterIndex { get; }
        int StatusFilterIndex { get; }

        void SetKpiSummary(int totalActiveExams, int visionQueue, int writtenQueue, int streetQueue);
        void ShowWarning(string message);
    }
}
