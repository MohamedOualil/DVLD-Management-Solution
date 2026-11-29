#nullable enable
using DVLD.Contracts.Administration;
using DVLD.Contracts.Common;
using DVLD.Contracts.Enums;
using DVLD.WinForms.Shared.Infrastructure;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Administration
{
    public class AdministrationService(IApiClient apiClient) : IAdministrationService
    {
        public Task<ApiResponse<List<ServiceFeeItemDto>>> GetAllFeeTypesAsync(CancellationToken cancellationToken = default)
            => apiClient.GetAsync<List<ServiceFeeItemDto>>("administration/service-fees", cancellationToken);

        public Task<ApiResponse<ServiceFeeItemDto>> UpdateFeeTypeAsync(
            int id,
            FeeCategory category,
            UpdateServiceFeeRequest request,
            CancellationToken cancellationToken = default)
        {
            string endpoint = category == FeeCategory.ApplicationService
                ? $"administration/application-types/{id}"
                : $"administration/test-types/{id}";

            return apiClient.PutAsync<ServiceFeeItemDto>(endpoint, request, cancellationToken);
        }

        public Task<ApiResponse<PagedList<AuditLogItemDto>>> GetAuditLogsAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm,
            string? statusFilter,
            DateTime? fromDate,
            DateTime? toDate,
            CancellationToken cancellationToken = default)
        {
            string query = $"administration/audit-logs?pageNumber={pageNumber}&pageSize={pageSize}";

            if (!string.IsNullOrWhiteSpace(searchTerm))
                query += $"&searchTerm={Uri.EscapeDataString(searchTerm.Trim())}";

            if (!string.IsNullOrWhiteSpace(statusFilter) &&
                !statusFilter.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                query += $"&status={Uri.EscapeDataString(statusFilter.Trim())}";
            }

            if (fromDate.HasValue)
                query += $"&fromDate={fromDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}";

            if (toDate.HasValue)
                query += $"&toDate={toDate.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}";

            return apiClient.GetAsync<PagedList<AuditLogItemDto>>(query, cancellationToken);
        }
    }
}
