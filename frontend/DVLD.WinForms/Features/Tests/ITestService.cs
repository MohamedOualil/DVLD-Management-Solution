#nullable enable
using DVLD.Contracts.Tests;
using DVLD.WinForms.Shared.Infrastructure;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Tests
{
    public interface ITestService
    {
        Task<ApiResponse<RecordTestResultResponse>> RecordTestResultAsync(TakeTestRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<int>> CreateAppointmentAsync(CreateTestRequest request, CancellationToken cancellationToken = default);
    }
}
