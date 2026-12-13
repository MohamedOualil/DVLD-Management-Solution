#nullable enable
using DVLD.Contracts.Common;
using DVLD.Contracts.Enums;
using DVLD.Contracts.Persons;
using DVLD.WinForms.Shared.Infrastructure;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Persons
{
    internal static class PersonMultipartMapper
    {
        public static IReadOnlyList<KeyValuePair<string, string?>> BuildCreateFields(CreatePersonRequest request) =>
        [
            new(nameof(CreatePersonRequest.FirstName), request.FirstName),
            new(nameof(CreatePersonRequest.SecondName), request.SecondName),
            new(nameof(CreatePersonRequest.ThirdName), request.ThirdName),
            new(nameof(CreatePersonRequest.LastName), request.LastName),
            new(nameof(CreatePersonRequest.NationalNo), request.NationalNo),
            new(nameof(CreatePersonRequest.CountryId), request.CountryId.ToString(CultureInfo.InvariantCulture)),
            new(nameof(CreatePersonRequest.DateOfBirth), request.DateOfBirth.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
            new(nameof(CreatePersonRequest.Gender), request.Gender.ToString(CultureInfo.InvariantCulture)),
            new(nameof(CreatePersonRequest.Street), request.Street),
            new(nameof(CreatePersonRequest.City), request.City),
            new(nameof(CreatePersonRequest.State), request.State),
            new(nameof(CreatePersonRequest.ZipCode), request.ZipCode),
            new(nameof(CreatePersonRequest.AddressCountryId), request.AddressCountryId.ToString(CultureInfo.InvariantCulture)),
            new(nameof(CreatePersonRequest.Phone), request.Phone),
            new(nameof(CreatePersonRequest.Email), request.Email),
        ];

        public static IReadOnlyList<KeyValuePair<string, string?>> BuildUpdateFields(UpdatePersonRequest request) =>
        [
            new(nameof(UpdatePersonRequest.Id), request.Id.ToString(CultureInfo.InvariantCulture)),
            new(nameof(UpdatePersonRequest.FirstName), request.FirstName),
            new(nameof(UpdatePersonRequest.SecondName), request.SecondName),
            new(nameof(UpdatePersonRequest.ThirdName), request.ThirdName),
            new(nameof(UpdatePersonRequest.LastName), request.LastName),
            new(nameof(UpdatePersonRequest.NationalNo), request.NationalNo),
            new(nameof(UpdatePersonRequest.CountryId), request.CountryId.ToString(CultureInfo.InvariantCulture)),
            new(nameof(UpdatePersonRequest.DateOfBirth), request.DateOfBirth.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
            new(nameof(UpdatePersonRequest.Gender), request.Gender.ToString(CultureInfo.InvariantCulture)),
            new(nameof(UpdatePersonRequest.Street), request.Street),
            new(nameof(UpdatePersonRequest.City), request.City),
            new(nameof(UpdatePersonRequest.State), request.State),
            new(nameof(UpdatePersonRequest.ZipCode), request.ZipCode),
            new(nameof(UpdatePersonRequest.AddressCountryId), request.AddressCountryId.ToString(CultureInfo.InvariantCulture)),
            new(nameof(UpdatePersonRequest.Phone), request.Phone),
            new(nameof(UpdatePersonRequest.Email), request.Email),
            new(nameof(UpdatePersonRequest.RemovePhoto), request.RemovePhoto ? "true" : "false"),
        ];
    }

    public class PersonService(IApiClient apiClient) : IPersonService
    {
        private readonly IApiClient _apiClient = apiClient;

        public Task<ApiResponse<PersonResponse>> LookupPersonAsync(string query, CancellationToken cancellationToken = default)
            => _apiClient.GetAsync<PersonResponse>(
                $"persons/lookup?query={Uri.EscapeDataString(query.Trim())}",
                cancellationToken);

        public Task<ApiResponse<PersonResponse>> GetPerson(int personId, CancellationToken cancellationToken = default)
            => _apiClient.GetAsync<PersonResponse>($"persons/{personId}", cancellationToken);

        public Task<ApiResponse<PersonResponse>> GetPersonByNationalNo(string nationalNo, CancellationToken cancellationToken = default)
            => _apiClient.GetAsync<PersonResponse>(
                $"persons/by-national-no/{Uri.EscapeDataString((nationalNo ?? string.Empty).Trim())}",
                cancellationToken);

        public Task<ApiResponse<PagedList<GetAllPersonResponse>>> GetAllPersonsAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            Gender? gender = null,
            CancellationToken cancellationToken = default)
        {
            string query = $"persons?PageNumber={pageNumber}&PageSize={pageSize}";
            if (!string.IsNullOrWhiteSpace(searchTerm))
                query += $"&SearchTerm={Uri.EscapeDataString(searchTerm.Trim())}";
            if (gender.HasValue)
                query += $"&Gender={(byte)gender.Value}";

            return _apiClient.GetAsync<PagedList<GetAllPersonResponse>>(query, cancellationToken);
        }

        public Task<ApiResponse<int>> CreatePersonAsync(
            CreatePersonRequest request,
            string? photoFilePath = null,
            byte[]? photoBytes = null,
            string? photoFileName = null,
            CancellationToken cancellationToken = default)
        {
            bool hasPhoto = photoBytes is { Length: > 0 } || !string.IsNullOrWhiteSpace(photoFilePath);
            return _apiClient.PostMultipartFormAsync<int>(
                "persons",
                PersonMultipartMapper.BuildCreateFields(request),
                hasPhoto ? "photo" : null,
                photoFilePath,
                photoBytes,
                photoFileName,
                cancellationToken);
        }

        public Task<ApiResponse<object>> UpdatePersonAsync(
            int personId,
            UpdatePersonRequest request,
            string? photoFilePath = null,
            byte[]? photoBytes = null,
            string? photoFileName = null,
            CancellationToken cancellationToken = default)
        {
            bool hasPhoto = photoBytes is { Length: > 0 } || !string.IsNullOrWhiteSpace(photoFilePath);
            return _apiClient.PutMultipartFormAsync<object>(
                $"persons/{personId}",
                PersonMultipartMapper.BuildUpdateFields(request),
                hasPhoto ? "photo" : null,
                photoFilePath,
                photoBytes,
                photoFileName,
                cancellationToken);
        }

        public Task<ApiResponse<object>> DeletePersonAsync(int personId, CancellationToken cancellationToken = default)
            => _apiClient.DeleteAsync<object>($"persons/{personId}", cancellationToken);
    }
}
