#nullable enable
using DVLD.Contracts.Administration;
using DVLD.Contracts.Common;
using DVLD.Contracts.Enums;
using DVLD.WinForms.Shared.Infrastructure;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Administration
{
    public interface IAdministrationService
    {
        Task<ApiResponse<List<ServiceFeeItemDto>>> GetAllFeeTypesAsync(CancellationToken cancellationToken = default);
        Task<ApiResponse<ServiceFeeItemDto>> UpdateFeeTypeAsync(int id, FeeCategory category, UpdateServiceFeeRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedList<AuditLogItemDto>>> GetAuditLogsAsync(int pageNumber, int pageSize, string? searchTerm, string? statusFilter, DateTime? fromDate, DateTime? toDate, CancellationToken cancellationToken = default);
    }
}
