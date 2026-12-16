#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.Tests;
using DVLD.WinForms.Shared.Infrastructure;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Tests.Appointments
{
    public class TestAppointmentsService(IApiClient apiClient) : ITestAppointmentsService
    {
        private readonly IApiClient _apiClient = apiClient;

        public Task<ApiResponse<ManageTestAppointmentsQueueResponse>> GetQueueAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm,
            int stageFilter,
            int statusFilter,
            CancellationToken cancellationToken = default)
        {
            string query = $"test-appointments/queue?PageNumber={pageNumber}&PageSize={pageSize}" +
                           $"&StageFilter={stageFilter}&StatusFilter={statusFilter}";

            if (!string.IsNullOrWhiteSpace(searchTerm))
                query += $"&SearchTerm={Uri.EscapeDataString(searchTerm.Trim())}";

            return _apiClient.GetAsync<ManageTestAppointmentsQueueResponse>(query, cancellationToken);
        }

        public Task<ApiResponse<ListTestAppointmentsScreenResponse>> GetListScreenAsync(
            int localApplicationId,
            TestTypeEnum testType,
            CancellationToken cancellationToken = default)
            => _apiClient.GetAsync<ListTestAppointmentsScreenResponse>(
                $"test-appointments/{localApplicationId}/screen?testTypeId={(int)testType}",
                cancellationToken);

        public Task<ApiResponse<ScheduleTestScreenResponse>> GetScheduleTestContextAsync(
            int localApplicationId,
            TestTypeEnum testType,
            CancellationToken cancellationToken = default)
            => _apiClient.GetAsync<ScheduleTestScreenResponse>(
                $"test-appointments/{localApplicationId}/schedule-context?testTypeId={(int)testType}",
                cancellationToken);

        public Task<ApiResponse<RecordTestResultScreenResponse>> GetRecordContextAsync(
            int appointmentId,
            CancellationToken cancellationToken = default)
            => _apiClient.GetAsync<RecordTestResultScreenResponse>(
                $"test-appointments/{appointmentId}/record-context",
                cancellationToken);

        public Task<ApiResponse<object>> RescheduleAppointmentAsync(
            int appointmentId,
            DateTime appointmentDate,
            CancellationToken cancellationToken = default)
            => _apiClient.PutAsync<object>(
                $"test-appointments/{appointmentId}",
                new RescheduleTestAppointmentRequest(appointmentDate),
                cancellationToken);
    }
}
