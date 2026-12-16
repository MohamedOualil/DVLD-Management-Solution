#nullable enable
using DVLD.Contracts.Common;
using DVLD.Contracts.Enums;
using DVLD.Contracts.InternationalLicenses;
using DVLD.Contracts.Licenses;
using DVLD.WinForms.Shared.Infrastructure;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Licenses;

public interface ILicensesService
{
    Task<ApiResponse<int>> IssueDrivingLicenseAsync(IssueNewLicenseRequest request, CancellationToken cancellationToken = default);
    Task<ApiResponse<GetLicenseDetailResponse>> GetLicenseDetailAsync(int licenseId, CancellationToken cancellationToken = default);
    Task<ApiResponse<int>> RenewLicenseAsync(int licenseId, string? notes, CancellationToken cancellationToken = default);
    Task<ApiResponse<int>> ReplaceLicenseAsync(int licenseId, ReplacmentTypeEnum replacementType, string? notes, CancellationToken cancellationToken = default);
    Task<ApiResponse<int>> DetainLicenseAsync(int licenseId, decimal fineFees, string? notes, CancellationToken cancellationToken = default);
    Task<ApiResponse<int>> ReleaseDetainedLicenseAsync(int licenseId, string? notes, CancellationToken cancellationToken = default);
    Task<ApiResponse<PagedList<DetainedLicenseListItemDto>>> GetAllDetainedLicensesAsync(int pageNumber, int pageSize, string? searchTerm, int statusFilter, CancellationToken cancellationToken = default);
    Task<ApiResponse<int>> IssueInternationalLicenseAsync(int localLicenseId, CancellationToken cancellationToken = default);
    Task<ApiResponse<GetInternationalLicenseResponse>> GetInternationalLicenseAsync(int internationalLicenseId, CancellationToken cancellationToken = default);
    Task<ApiResponse<PagedList<InternationalLicenseListItemDto>>> GetAllInternationalLicensesAsync(int pageNumber, int pageSize, string? searchTerm, int statusFilter, CancellationToken cancellationToken = default);
}
