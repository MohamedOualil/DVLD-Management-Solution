#nullable enable
using DVLD.Contracts.Common;
using DVLD.Contracts.Drivers;
using DVLD.Contracts.Licenses;
using DVLD.WinForms.Shared.Infrastructure;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Drivers
{
    public interface IDriversService
    {
        Task<ApiResponse<PagedList<DriversListResponse>>> GetDriversAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            int activeFilter = 0,
            CancellationToken cancellationToken = default);

        Task<ApiResponse<DriverLicenseHistoryScreenResponse>> GetDriverLicenseHistoryScreenAsync(
            int personId,
            int localPageNumber = 1,
            int localPageSize = 10,
            int internationalPageNumber = 1,
            int internationalPageSize = 10,
            CancellationToken cancellationToken = default);
    }
}
