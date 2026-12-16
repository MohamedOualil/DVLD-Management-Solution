#nullable enable
using DVLD.Contracts.Common;
using DVLD.Contracts.Enums;
using DVLD.Contracts.InternationalLicenses;
using DVLD.Contracts.Licenses;
using DVLD.WinForms.Shared.Infrastructure;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Licenses;

public class LicensesService(IApiClient apiClient) : ILicensesService
{
    public Task<ApiResponse<int>> IssueDrivingLicenseAsync(IssueNewLicenseRequest request, CancellationToken cancellationToken = default)
        => apiClient.PostAsync<int>("licenses", request, cancellationToken);

    public Task<ApiResponse<GetLicenseDetailResponse>> GetLicenseDetailAsync(int licenseId, CancellationToken cancellationToken = default)
        => apiClient.GetAsync<GetLicenseDetailResponse>($"licenses/{licenseId}/detail", cancellationToken);

    public Task<ApiResponse<int>> RenewLicenseAsync(int licenseId, string? notes, CancellationToken cancellationToken = default)
        => apiClient.PostAsync<int>("licenses/renew", new RenewLicenseRequest(licenseId, notes), cancellationToken);

    public Task<ApiResponse<int>> ReplaceLicenseAsync(int licenseId, ReplacmentTypeEnum replacementType, string? notes, CancellationToken cancellationToken = default)
        => apiClient.PostAsync<int>("licenses/replace", new ReplaceLicenseRequest(licenseId, replacementType, notes), cancellationToken);

    public Task<ApiResponse<int>> DetainLicenseAsync(int licenseId, decimal fineFees, string? notes, CancellationToken cancellationToken = default)
        => apiClient.PostAsync<int>("licenses/detain", new DetainLicenseRequest(licenseId, fineFees, notes), cancellationToken);

    public Task<ApiResponse<int>> ReleaseDetainedLicenseAsync(int licenseId, string? notes, CancellationToken cancellationToken = default)
        => apiClient.PostAsync<int>("licenses/release", new ReleaseLicenseRequest(licenseId, notes), cancellationToken);

    public Task<ApiResponse<PagedList<DetainedLicenseListItemDto>>> GetAllDetainedLicensesAsync(
        int pageNumber,
        int pageSize,
        string? searchTerm,
        int statusFilter,
        CancellationToken cancellationToken = default)
    {
        string query = $"licenses/detained?pageNumber={pageNumber}&pageSize={pageSize}";
        if (!string.IsNullOrWhiteSpace(searchTerm))
            query += $"&searchTerm={Uri.EscapeDataString(searchTerm.Trim())}";
        if (statusFilter > 0)
            query += $"&releaseStatus={statusFilter}";

        return apiClient.GetAsync<PagedList<DetainedLicenseListItemDto>>(query, cancellationToken);
    }

    public Task<ApiResponse<int>> IssueInternationalLicenseAsync(int localLicenseId, CancellationToken cancellationToken = default)
        => apiClient.PostAsync<int>("international-licenses", new IssueInternationalLicenseRequest(localLicenseId), cancellationToken);

    public Task<ApiResponse<GetInternationalLicenseResponse>> GetInternationalLicenseAsync(int internationalLicenseId, CancellationToken cancellationToken = default)
        => apiClient.GetAsync<GetInternationalLicenseResponse>($"international-licenses/{internationalLicenseId}", cancellationToken);

    public Task<ApiResponse<PagedList<InternationalLicenseListItemDto>>> GetAllInternationalLicensesAsync(
        int pageNumber,
        int pageSize,
        string? searchTerm,
        int statusFilter,
        CancellationToken cancellationToken = default)
    {
        string query = $"international-licenses?pageNumber={pageNumber}&pageSize={pageSize}";
        if (!string.IsNullOrWhiteSpace(searchTerm))
            query += $"&searchTerm={Uri.EscapeDataString(searchTerm.Trim())}";
        if (statusFilter > 0)
            query += $"&statusFilter={statusFilter}";

        return apiClient.GetAsync<PagedList<InternationalLicenseListItemDto>>(query, cancellationToken);
    }
}
