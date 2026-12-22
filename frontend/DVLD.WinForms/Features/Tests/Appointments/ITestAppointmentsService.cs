#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.Tests;
using DVLD.WinForms.Shared.Infrastructure;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Tests.Appointments
{
    public interface ITestAppointmentsService
    {
        Task<ApiResponse<ManageTestAppointmentsQueueResponse>> GetQueueAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm,
            int stageFilter,
            int statusFilter,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<ListTestAppointmentsScreenResponse>> GetListScreenAsync(
            int localApplicationId,
            TestTypeEnum testType,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<ScheduleTestScreenResponse>> GetScheduleTestContextAsync(
            int localApplicationId,
            TestTypeEnum testType,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<RecordTestResultScreenResponse>> GetRecordContextAsync(
            int appointmentId,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<object>> RescheduleAppointmentAsync(
            int appointmentId,
            DateTime appointmentDate,
            CancellationToken cancellationToken = default);
    }
}
