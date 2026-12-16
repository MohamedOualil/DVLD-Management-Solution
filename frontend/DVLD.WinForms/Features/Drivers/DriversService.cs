#nullable enable
using DVLD.Contracts.Common;
using DVLD.Contracts.Drivers;
using DVLD.Contracts.Licenses;
using DVLD.WinForms.Shared.Infrastructure;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Drivers
{
    public class DriversService(IApiClient apiClient) : IDriversService
    {
        public Task<ApiResponse<PagedList<DriversListResponse>>> GetDriversAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            int activeFilter = 0,
            CancellationToken cancellationToken = default)
        {
            string query = $"drivers?PageNumber={pageNumber}&PageSize={pageSize}";
            if (!string.IsNullOrWhiteSpace(searchTerm))
                query += $"&SearchTerm={Uri.EscapeDataString(searchTerm.Trim())}";
            if (activeFilter > 0)
                query += $"&ActiveFilter={activeFilter}";

            return apiClient.GetAsync<PagedList<DriversListResponse>>(query, cancellationToken);
        }

        public Task<ApiResponse<DriverLicenseHistoryScreenResponse>> GetDriverLicenseHistoryScreenAsync(
            int personId,
            int localPageNumber = 1,
            int localPageSize = 10,
            int internationalPageNumber = 1,
            int internationalPageSize = 10,
            CancellationToken cancellationToken = default)
        {
            string query = $"drivers/person/{personId}/license-history" +
                           $"?localPageNumber={localPageNumber}&localPageSize={localPageSize}" +
                           $"&internationalPageNumber={internationalPageNumber}&internationalPageSize={internationalPageSize}";

            return apiClient.GetAsync<DriverLicenseHistoryScreenResponse>(query, cancellationToken);
        }
    }
}
