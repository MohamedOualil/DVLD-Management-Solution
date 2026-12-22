#nullable enable
using DVLD.Contracts.Common;
using DVLD.Contracts.Enums;
using DVLD.Contracts.LocalLicenseApplications;
using DVLD.WinForms.Shared.Infrastructure;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Applications
{
    public class ApplicationsService(IApiClient apiClient) : IApplicationsService
    {
        private readonly IApiClient _apiClient = apiClient;

        public Task<ApiResponse<PagedList<GetAllLocalApplicationsResponse>>> GetAllLocalApplicationsAsync(
            int pageNumber,
            int pageSize,
            string searchTerm,
            int statusId,
            CancellationToken cancellationToken = default)
        {
            string endpoint = $"local-applications?pageNumber={pageNumber}&pageSize={pageSize}";
            if (!string.IsNullOrWhiteSpace(searchTerm))
                endpoint += $"&searchTerm={Uri.EscapeDataString(searchTerm.Trim())}";
            if (statusId > 0)
                endpoint += $"&statusId={statusId}";

            return _apiClient.GetAsync<PagedList<GetAllLocalApplicationsResponse>>(endpoint, cancellationToken);
        }

        public Task<ApiResponse<LocalApplicationDetailScreenResponse>> GetDetailScreenAsync(
            int localApplicationId,
            CancellationToken cancellationToken = default)
            => _apiClient.GetAsync<LocalApplicationDetailScreenResponse>($"local-applications/{localApplicationId}/details", cancellationToken);

        public Task<ApiResponse<IssueDrivingLicenseScreenResponse>> GetIssueContextAsync(
            int localApplicationId,
            CancellationToken cancellationToken = default)
            => _apiClient.GetAsync<IssueDrivingLicenseScreenResponse>($"local-applications/{localApplicationId}/issue-context", cancellationToken);

        public Task<ApiResponse<ApplicantSummaryRespond>> GetApplicantSummary(
            int personId,
            int applicationTypeId,
            CancellationToken cancellationToken = default)
            => _apiClient.GetAsync<ApplicantSummaryRespond>($"local-applications/applicant-summary?personId={personId}&applicationTypeId={applicationTypeId}", cancellationToken);

        public async Task<ApiResponse> UpdateDrivingLicenseApplication(
            int localApplicationId,
            LicenseClassEnum licenseType,
            CancellationToken cancellationToken = default)
            => await _apiClient.PutAsync<object>(
                $"local-applications/{localApplicationId}",
                new UpdateLocalDrivingLicenseApplicationRequest { LicenseClass = licenseType },
                cancellationToken);

        public async Task<ApiResponse> CancelApplication(
            int applicationId,
            CancellationToken cancellationToken = default)
            => await _apiClient.PostAsync<object>($"applications/{applicationId}/cancel", cancellationToken: cancellationToken);

        public Task<ApiResponse<int>> CreateApplication(
            CreateLocalDrivingLicenseApplicationRequest request,
            CancellationToken cancellationToken = default)
            => _apiClient.PostAsync<int>("local-applications", request, cancellationToken);

        public async Task<ApiResponse> DeleteApplication(
            int localId,
            CancellationToken cancellationToken = default)
            => await _apiClient.DeleteAsync<object>($"local-applications/{localId}", cancellationToken);
    }
}
