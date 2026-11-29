#nullable enable
using DVLD.Contracts.ReferenceData;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Shared.Infrastructure;

public sealed class ReferenceDataService(IApiClient apiClient) : IReferenceDataService
{
    private static readonly SemaphoreSlim CountriesLock = new(1, 1);
    private static readonly SemaphoreSlim LicenseClassesLock = new(1, 1);
    private static IReadOnlyList<CountryDto>? _cachedCountries;
    private static IReadOnlyList<LicenseClassDto>? _cachedLicenseClasses;

    public async Task<IReadOnlyList<CountryDto>> GetCountriesAsync(
        bool forceRefresh = false,
        CancellationToken cancellationToken = default)
    {
        if (!forceRefresh && _cachedCountries is { Count: > 0 } cached)
            return cached;

        await CountriesLock.WaitAsync(cancellationToken);
        try
        {
            if (!forceRefresh && _cachedCountries is { Count: > 0 } doubleChecked)
                return doubleChecked;

            var response = await apiClient.GetAsync<List<CountryDto>>("reference-data/countries", cancellationToken);
            if (response.IsSuccess && response.Data is { Count: > 0 })
            {
                _cachedCountries = response.Data.AsReadOnly();
                return _cachedCountries;
            }

            return _cachedCountries ?? Array.Empty<CountryDto>();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch
        {
            return _cachedCountries ?? Array.Empty<CountryDto>();
        }
        finally
        {
            CountriesLock.Release();
        }
    }

    public async Task<IReadOnlyList<LicenseClassDto>> GetLicenseClassesAsync(
        bool forceRefresh = false,
        CancellationToken cancellationToken = default)
    {
        if (!forceRefresh && _cachedLicenseClasses is { Count: > 0 } cached)
            return cached;

        await LicenseClassesLock.WaitAsync(cancellationToken);
        try
        {
            if (!forceRefresh && _cachedLicenseClasses is { Count: > 0 } doubleChecked)
                return doubleChecked;

            var response = await apiClient.GetAsync<List<LicenseClassDto>>("reference-data/license-classes", cancellationToken);
            if (response.IsSuccess && response.Data is { Count: > 0 })
            {
                _cachedLicenseClasses = response.Data.AsReadOnly();
                return _cachedLicenseClasses;
            }

            return _cachedLicenseClasses ?? Array.Empty<LicenseClassDto>();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch
        {
            return _cachedLicenseClasses ?? Array.Empty<LicenseClassDto>();
        }
        finally
        {
            LicenseClassesLock.Release();
        }
    }
}
