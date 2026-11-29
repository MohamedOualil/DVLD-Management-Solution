#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.LocalLicenseApplications;
using DVLD.Contracts.Tests;
using System;
using System.Collections.Generic;

namespace DVLD.WinForms.Features.Tests.Appointments
{
    public sealed record TestAppointmentRowItem(
        int TestAppointmentId,
        DateTime LocalDate,
        string StatusLabel,
        decimal PaidFees,
        string ResultLabel,
        bool CanRecordResult);

    public sealed record TestAppointmentDetailsDialogData(
        int TestAppointmentId,
        string TestName,
        DateTime LocalDate,
        string StatusLabel,
        decimal PaidFees,
        string ResultLabel);

    public interface IListTestAppointmentsView
    {
        event EventHandler CreateAppointmentRequested;
        event EventHandler<int>? RecordResultRequested;

        void DisplayApplication(LocalApplicationBannerDto application, TestTypeEnum testType);
        void DisplayProgress(TestRoadmapResponse roadmap);
        void DisplayTestAppointments(IEnumerable<TestAppointmentRowItem> testAppointments);
        void ShowAppointmentDetails(TestAppointmentDetailsDialogData details);
        void SetSchedulingAvailability(bool allowed, string message);
        void DisplayMessage(string message);
    }
}
