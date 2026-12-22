#nullable enable
using DVLD.Contracts.Common;
using DVLD.Contracts.Enums;
using DVLD.Contracts.LocalLicenseApplications;
using DVLD.WinForms.Shared.Infrastructure;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Applications
{
    public interface IApplicationsService
    {
        Task<ApiResponse<PagedList<GetAllLocalApplicationsResponse>>> GetAllLocalApplicationsAsync(
            int pageNumber, int pageSize, string searchTerm, int statusId, CancellationToken cancellationToken = default);

        Task<ApiResponse<LocalApplicationDetailScreenResponse>> GetDetailScreenAsync(int localApplicationId, CancellationToken cancellationToken = default);
        Task<ApiResponse<IssueDrivingLicenseScreenResponse>> GetIssueContextAsync(int localApplicationId, CancellationToken cancellationToken = default);
        Task<ApiResponse> CancelApplication(int applicationId, CancellationToken cancellationToken = default);
        Task<ApiResponse> UpdateDrivingLicenseApplication(int localApplicationId, LicenseClassEnum licenseType, CancellationToken cancellationToken = default);
        Task<ApiResponse> DeleteApplication(int localId, CancellationToken cancellationToken = default);
        Task<ApiResponse<ApplicantSummaryRespond>> GetApplicantSummary(int personId, int applicationTypeId, CancellationToken cancellationToken = default);
        Task<ApiResponse<int>> CreateApplication(CreateLocalDrivingLicenseApplicationRequest request, CancellationToken cancellationToken = default);
    }
}
