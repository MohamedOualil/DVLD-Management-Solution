#nullable enable
using DVLD.Contracts.Tests;
using DVLD.WinForms.Shared.Infrastructure;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Tests
{
    public class TestService(IApiClient apiClient) : ITestService
    {
        private readonly IApiClient _apiClient = apiClient;

        public Task<ApiResponse<RecordTestResultResponse>> RecordTestResultAsync(
            TakeTestRequest request,
            CancellationToken cancellationToken = default)
            => _apiClient.PostAsync<RecordTestResultResponse>($"test-appointments/{request.TestAppointmentId}/take", request, cancellationToken);

        public Task<ApiResponse<int>> CreateAppointmentAsync(
            CreateTestRequest request,
            CancellationToken cancellationToken = default)
            => _apiClient.PostAsync<int>("test-appointments", request, cancellationToken);
    }
}
