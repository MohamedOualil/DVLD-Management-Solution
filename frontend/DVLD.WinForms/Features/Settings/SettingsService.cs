using DVLD.Contracts.Common;
using DVLD.Contracts.Persons;
using DVLD.Contracts.Users;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Features.Persons;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Settings
{
    public interface ISettingsService
    {
        Task<ApiResponse<PersonResponse>> GetPersonAsync(int personId, CancellationToken cancellationToken = default);
        Task<ApiResponse<object>> UpdatePersonAsync(int personId, UpdatePersonRequest request, string? photoFilePath = null, byte[]? photoBytes = null, string? photoFileName = null, CancellationToken cancellationToken = default);
        Task<ApiResponse<object>> ChangePasswordAsync(int userId, ChangePasswordRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedList<UsersListResponse>>> GetUsersListAsync(int pageNumber, int pageSize, string? searchName, bool? isActive, CancellationToken cancellationToken = default);
        Task<ApiResponse<UserResponse>> GetUserAsync(int userId, CancellationToken cancellationToken = default);
        Task<ApiResponse<int>> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<object>> UpdateUserAsync(int userId, UpdateUserRequest request, CancellationToken cancellationToken = default);
    }

    public class SettingsService(IApiClient apiClient, IPersonService personService) : ISettingsService
    {
        private readonly IApiClient _apiClient = apiClient;
        private readonly IPersonService _personService = personService;

        public Task<ApiResponse<PersonResponse>> GetPersonAsync(int personId, CancellationToken cancellationToken = default)
        {
            return _personService.GetPerson(personId, cancellationToken);
        }

        public Task<ApiResponse<object>> UpdatePersonAsync(
            int personId,
            UpdatePersonRequest request,
            string? photoFilePath = null,
            byte[]? photoBytes = null,
            string? photoFileName = null,
            CancellationToken cancellationToken = default)
        {
            return _personService.UpdatePersonAsync(
                personId,
                request,
                photoFilePath,
                photoBytes,
                photoFileName,
                cancellationToken);
        }

        public Task<ApiResponse<object>> ChangePasswordAsync(int userId, ChangePasswordRequest request, CancellationToken cancellationToken = default)
        {
            return _apiClient.PatchAsync<object>($"users/{userId}/change-password", request, cancellationToken);
        }

        public Task<ApiResponse<PagedList<UsersListResponse>>> GetUsersListAsync(
            int pageNumber, int pageSize, string? searchName, bool? isActive, CancellationToken cancellationToken = default)
        {
            string query = $"users?PageNumber={pageNumber}&PageSize={pageSize}";
            if (!string.IsNullOrWhiteSpace(searchName))
                query += $"&SearchTerm={System.Uri.EscapeDataString(searchName.Trim())}";
            if (isActive.HasValue)
                query += $"&IsActive={isActive.Value.ToString().ToLowerInvariant()}";

            return _apiClient.GetAsync<PagedList<UsersListResponse>>(query, cancellationToken);
        }

        public Task<ApiResponse<UserResponse>> GetUserAsync(int userId, CancellationToken cancellationToken = default)
        {
            return _apiClient.GetAsync<UserResponse>($"users/{userId}", cancellationToken);
        }

        public Task<ApiResponse<int>> CreateUserAsync(CreateUserRequest request, CancellationToken cancellationToken = default)
        {
            return _apiClient.PostAsync<int>("users", request, cancellationToken);
        }

        public Task<ApiResponse<object>> UpdateUserAsync(int userId, UpdateUserRequest request, CancellationToken cancellationToken = default)
        {
            return _apiClient.PutAsync<object>($"users/{userId}", request, cancellationToken);
        }
    }
}
