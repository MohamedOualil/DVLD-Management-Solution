#nullable enable
using DVLD.Contracts.Dashboard;
using DVLD.WinForms.Shared.Infrastructure;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Dashboard;

public interface IDashboardService
{
    Task<ApiResponse<DashboardOverviewResponse>> GetOverviewAsync(CancellationToken cancellationToken = default);
}

public sealed class DashboardService(IApiClient apiClient) : IDashboardService
{
    public Task<ApiResponse<DashboardOverviewResponse>> GetOverviewAsync(CancellationToken cancellationToken = default)
        => apiClient.GetAsync<DashboardOverviewResponse>("dashboard/overview", cancellationToken);
}
