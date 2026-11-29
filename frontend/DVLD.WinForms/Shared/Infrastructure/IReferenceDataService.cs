#nullable enable
using DVLD.Contracts.ReferenceData;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Shared.Infrastructure;

public interface IReferenceDataService
{
    Task<IReadOnlyList<CountryDto>> GetCountriesAsync(bool forceRefresh = false, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LicenseClassDto>> GetLicenseClassesAsync(bool forceRefresh = false, CancellationToken cancellationToken = default);
}
