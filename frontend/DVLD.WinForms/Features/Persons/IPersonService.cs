#nullable enable
using DVLD.Contracts.Common;
using DVLD.Contracts.Enums;
using DVLD.Contracts.Persons;
using DVLD.WinForms.Shared.Infrastructure;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Persons
{
    public interface IPersonService
    {
        Task<ApiResponse<PersonResponse>> LookupPersonAsync(string query, CancellationToken cancellationToken = default);
        Task<ApiResponse<PersonResponse>> GetPerson(int personId, CancellationToken cancellationToken = default);
        Task<ApiResponse<PersonResponse>> GetPersonByNationalNo(string nationalNo, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedList<GetAllPersonResponse>>> GetAllPersonsAsync(int pageNumber, int pageSize, string? searchTerm = null, Gender? gender = null, CancellationToken cancellationToken = default);
        Task<ApiResponse<int>> CreatePersonAsync(CreatePersonRequest request, string? photoFilePath = null, byte[]? photoBytes = null, string? photoFileName = null, CancellationToken cancellationToken = default);
        Task<ApiResponse<object>> UpdatePersonAsync(int personId, UpdatePersonRequest request, string? photoFilePath = null, byte[]? photoBytes = null, string? photoFileName = null, CancellationToken cancellationToken = default);
        Task<ApiResponse<object>> DeletePersonAsync(int personId, CancellationToken cancellationToken = default);
    }
}
