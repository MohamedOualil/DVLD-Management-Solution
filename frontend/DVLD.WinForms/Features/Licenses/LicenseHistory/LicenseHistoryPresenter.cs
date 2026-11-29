#nullable enable
using DVLD.Contracts.InternationalLicenses;
using DVLD.Contracts.Licenses;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Features.Drivers;
using DVLD.WinForms.Features.Licenses.LicenseDetails;
using DVLD.WinForms.Shared;
using DVLD.WinForms.Shared.Notifications;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Licenses.LicenseHistory
{
    public class LicenseHistoryPresenter : BasePresenter<ILicenseHistoryView>
    {
        private const int PageSize = 10;

        private readonly IDriversService _driversService;
        private readonly ILicensesService _licensesService;
        private List<LocalLicenseHistoryRowItem> _localRows = [];
        private List<InternationalLicenseHistoryRowItem> _intlRows = [];
        private int _personId;
        private int _localPage = 1;
        private int _intlPage = 1;
        private int _localLoadVersion;
        private int _intlLoadVersion;

        public LicenseHistoryPresenter(
            ILicenseHistoryView view,
            IDriversService driversService,
            ILicensesService licensesService,
            AppSession session,
            INavigationService navigationService)
            : base(view, session, navigationService)
        {
            _driversService = driversService;
            _licensesService = licensesService;

            View.ViewLocalLicenseRequested += OnViewLocalLicenseRequested;
            View.ViewInternationalLicenseRequested += OnViewInternationalLicenseRequested;
            View.LocalPageRequested += OnLocalPageRequested;
            View.InternationalPageRequested += OnInternationalPageRequested;
            View.FilterChanged += OnFilterChanged;
            View.CloseRequested += OnCloseRequested;
        }

        public async Task LoadAsync(int personId)
        {
            if (IsDisposed || personId <= 0)
                return;

            _personId = personId;
            _localPage = 1;
            _intlPage = 1;
            int localVer = ++_localLoadVersion;
            int intlVer = ++_intlLoadVersion;
            CancellationToken ct = ResetLoadToken();
            View.SetLocalLoading(true);
            View.SetInternationalLoading(true);

            try
            {
                var response = await _driversService.GetDriverLicenseHistoryScreenAsync(
                    _personId,
                    _localPage,
                    PageSize,
                    _intlPage,
                    PageSize,
                    ct);
                if (IsDisposed || ct.IsCancellationRequested || localVer != _localLoadVersion || intlVer != _intlLoadVersion)
                    return;

                if (!response.IsSuccess || response.Data is null)
                {
                    _localRows = [];
                    _intlRows = [];
                    ApplyFilterAndDisplay();
                    View.DisplayLocalPagination(1, 1, 0);
                    View.DisplayInternationalPagination(1, 1, 0);
                    View.ShowError(response.Error.ToDisplayMessage("Unable to load driver profile and license history."));
                    return;
                }

                DriverLicenseHistoryScreenResponse screen = response.Data;
                View.DisplayPerson(screen.Person);

                _localRows = MapLocalRows(screen.LocalLicenses.Items);
                _intlRows = MapInternationalRows(screen.InternationalLicenses.Items);
                ApplyFilterAndDisplay();

                View.DisplayLocalPagination(
                    screen.LocalLicenses.PageNumber,
                    Math.Max(1, screen.LocalLicenses.TotalPages),
                    screen.LocalLicenses.TotalCount);

                View.DisplayInternationalPagination(
                    screen.InternationalLicenses.PageNumber,
                    Math.Max(1, screen.InternationalLicenses.TotalPages),
                    screen.InternationalLicenses.TotalCount);
            }
            catch (OperationCanceledException ex) when (IsCallerCancellation(ex, ct))
            {
                // Superseded or disposed.
            }
            catch
            {
                if (!IsDisposed && localVer == _localLoadVersion && intlVer == _intlLoadVersion)
                    View.ShowError("Unable to load license history.");
            }
            finally
            {
                if (!IsDisposed)
                {
                    if (localVer == _localLoadVersion)
                        View.SetLocalLoading(false);
                    if (intlVer == _intlLoadVersion)
                        View.SetInternationalLoading(false);
                }
            }
        }

        private async void OnLocalPageRequested(object? sender, int pageNumber)
        {
            if (IsDisposed || _personId <= 0) return;

            _localPage = Math.Max(1, pageNumber);
            int localVer = ++_localLoadVersion;
            CancellationToken ct = ResetLoadToken();
            View.SetLocalLoading(true);

            try
            {
                var response = await _driversService.GetDriverLicenseHistoryScreenAsync(
                    _personId,
                    _localPage,
                    PageSize,
                    _intlPage,
                    PageSize,
                    ct);
                if (IsDisposed || ct.IsCancellationRequested || localVer != _localLoadVersion) return;

                if (!response.IsSuccess || response.Data is null)
                {
                    View.ShowError(response.Error.ToDisplayMessage("Unable to load local license history page."));
                    return;
                }

                var local = response.Data.LocalLicenses;
                int totalPages = Math.Max(1, local.TotalPages);
                if (_localPage > totalPages)
                {
                    _localPage = totalPages;
                    response = await _driversService.GetDriverLicenseHistoryScreenAsync(
                        _personId,
                        _localPage,
                        PageSize,
                        _intlPage,
                        PageSize,
                        ct);
                    if (IsDisposed || ct.IsCancellationRequested || localVer != _localLoadVersion) return;
                    if (!response.IsSuccess || response.Data is null)
                    {
                        View.ShowError(response.Error.ToDisplayMessage("Unable to load local license history page."));
                        return;
                    }

                    local = response.Data.LocalLicenses;
                    totalPages = Math.Max(1, local.TotalPages);
                }

                _localRows = MapLocalRows(local.Items);
                ApplyFilterAndDisplay();
                View.DisplayLocalPagination(local.PageNumber, totalPages, local.TotalCount);
            }
            catch (OperationCanceledException ex) when (IsCallerCancellation(ex, ct))
            {
                // Superseded or disposed.
            }
            catch
            {
                if (!IsDisposed && localVer == _localLoadVersion)
                    View.ShowError("Unable to reach the server to load local license history.");
            }
            finally
            {
                if (!IsDisposed && localVer == _localLoadVersion)
                    View.SetLocalLoading(false);
            }
        }

        private async void OnInternationalPageRequested(object? sender, int pageNumber)
        {
            if (IsDisposed || _personId <= 0) return;

            _intlPage = Math.Max(1, pageNumber);
            int intlVer = ++_intlLoadVersion;
            CancellationToken ct = ResetLoadToken();
            View.SetInternationalLoading(true);

            try
            {
                var response = await _driversService.GetDriverLicenseHistoryScreenAsync(
                    _personId,
                    _localPage,
                    PageSize,
                    _intlPage,
                    PageSize,
                    ct);
                if (IsDisposed || ct.IsCancellationRequested || intlVer != _intlLoadVersion) return;

                if (!response.IsSuccess || response.Data is null)
                {
                    View.ShowError(response.Error.ToDisplayMessage("Unable to load international permit history page."));
                    return;
                }

                var intl = response.Data.InternationalLicenses;
                int totalPages = Math.Max(1, intl.TotalPages);
                if (_intlPage > totalPages)
                {
                    _intlPage = totalPages;
                    response = await _driversService.GetDriverLicenseHistoryScreenAsync(
                        _personId,
                        _localPage,
                        PageSize,
                        _intlPage,
                        PageSize,
                        ct);
                    if (IsDisposed || ct.IsCancellationRequested || intlVer != _intlLoadVersion) return;
                    if (!response.IsSuccess || response.Data is null)
                    {
                        View.ShowError(response.Error.ToDisplayMessage("Unable to load international permit history page."));
                        return;
                    }

                    intl = response.Data.InternationalLicenses;
                    totalPages = Math.Max(1, intl.TotalPages);
                }

                _intlRows = MapInternationalRows(intl.Items);
                ApplyFilterAndDisplay();
                View.DisplayInternationalPagination(intl.PageNumber, totalPages, intl.TotalCount);
            }
            catch (OperationCanceledException ex) when (IsCallerCancellation(ex, ct))
            {
                // Superseded or disposed.
            }
            catch
            {
                if (!IsDisposed && intlVer == _intlLoadVersion)
                    View.ShowError("Unable to reach the server to load international permit history.");
            }
            finally
            {
                if (!IsDisposed && intlVer == _intlLoadVersion)
                    View.SetInternationalLoading(false);
            }
        }

        private void OnFilterChanged(object? sender, EventArgs e)
        {
            if (!IsDisposed)
                ApplyFilterAndDisplay();
        }

        private void ApplyFilterAndDisplay()
        {
            string term = View.FilterText?.Trim() ?? string.Empty;
            bool hasTerm = !string.IsNullOrEmpty(term);

            var filteredLocal = hasTerm
                ? _localRows.Where(r => MatchesFilter(r, term)).ToList()
                : _localRows;
            var filteredIntl = hasTerm
                ? _intlRows.Where(r => MatchesFilter(r, term)).ToList()
                : _intlRows;

            string localEmpty = hasTerm && _localRows.Count > 0
                ? "No local driving licenses match your filter."
                : "No local driving licenses found for this driver.";
            string intlEmpty = hasTerm && _intlRows.Count > 0
                ? "No international permits match your filter."
                : "No international driving permits found for this driver.";

            View.DisplayLocalLicenses(filteredLocal, localEmpty);
            View.DisplayInternationalLicenses(filteredIntl, intlEmpty);

            bool hasAnyRecords = _localRows.Count > 0 || _intlRows.Count > 0;
            bool hasActive = _localRows.Any(r => r.StatusLabel.Equals("Active", StringComparison.OrdinalIgnoreCase)) ||
                             _intlRows.Any(r => r.StatusLabel.Equals("Active", StringComparison.OrdinalIgnoreCase));
            View.SetDriverStanding(hasAnyRecords, hasActive);
        }

        private static List<LocalLicenseHistoryRowItem> MapLocalRows(IEnumerable<GetLocalDrivingLicenseHistoryResponse> items)
        {
            return items.Select(item => new LocalLicenseHistoryRowItem(
                item.LicenseId,
                item.LocalId,
                item.ClassName,
                item.IssueDate,
                item.ExpirationDate,
                ResolveStatusLabel(item.IsActive, item.ExpirationDate))).ToList();
        }

        private static List<InternationalLicenseHistoryRowItem> MapInternationalRows(IEnumerable<GetInternationalDrivingLicenseHistoryResponse> items)
        {
            return items.Select(item => new InternationalLicenseHistoryRowItem(
                item.InternationalLicenseId,
                item.ApplicationId,
                item.LicenseId,
                item.IssueDate,
                item.ExpirationDate,
                ResolveStatusLabel(item.IsActive, item.ExpirationDate))).ToList();
        }

        private static string ResolveStatusLabel(bool isActive, DateTime expirationDate)
        {
            if (expirationDate.Date < DateTime.Today)
                return "Expired";

            return isActive ? "Active" : "Inactive";
        }

        private static bool MatchesFilter(LocalLicenseHistoryRowItem row, string term)
        {
            var culture = CultureInfo.CurrentCulture;
            return row.LicenseId.ToString(culture).Contains(term, StringComparison.OrdinalIgnoreCase)
                || row.LocalId.ToString(culture).Contains(term, StringComparison.OrdinalIgnoreCase)
                || row.ClassName.Contains(term, StringComparison.OrdinalIgnoreCase)
                || row.IssueDate.ToString("d", culture).Contains(term, StringComparison.OrdinalIgnoreCase)
                || row.ExpirationDate.ToString("d", culture).Contains(term, StringComparison.OrdinalIgnoreCase)
                || row.StatusLabel.Contains(term, StringComparison.OrdinalIgnoreCase);
        }

        private static bool MatchesFilter(InternationalLicenseHistoryRowItem row, string term)
        {
            var culture = CultureInfo.CurrentCulture;
            return row.InternationalLicenseId.ToString(culture).Contains(term, StringComparison.OrdinalIgnoreCase)
                || row.ApplicationId.ToString(culture).Contains(term, StringComparison.OrdinalIgnoreCase)
                || row.LicenseId.ToString(culture).Contains(term, StringComparison.OrdinalIgnoreCase)
                || row.IssueDate.ToString("d", culture).Contains(term, StringComparison.OrdinalIgnoreCase)
                || row.ExpirationDate.ToString("d", culture).Contains(term, StringComparison.OrdinalIgnoreCase)
                || row.StatusLabel.Contains(term, StringComparison.OrdinalIgnoreCase);
        }

        private async void OnViewLocalLicenseRequested(object? sender, int licenseId)
        {
            if (licenseId <= 0) return;

            await ShowModalFromApiAsync(
                () => _licensesService.GetLicenseDetailAsync(licenseId),
                license => _navigationService.ShowDialog<LicenseCardForm>(form => form.DisplayLicense(license)),
                View.ShowError,
                "Unable to load license card.",
                "Unable to reach the server to load license card.");
        }

        private async void OnViewInternationalLicenseRequested(object? sender, int internationalLicenseId)
        {
            if (internationalLicenseId <= 0) return;

            await ShowModalFromApiAsync(
                () => _licensesService.GetInternationalLicenseAsync(internationalLicenseId),
                intl => _navigationService.ShowDialog<LicenseCardForm>(form => form.DisplayInternationalLicense(intl)),
                View.ShowError,
                $"Unable to load International Driving Permit #{internationalLicenseId}.",
                $"Unable to reach the server to load International Driving Permit #{internationalLicenseId}.");
        }

        private void OnCloseRequested(object? sender, EventArgs e)
        {
            if (!IsDisposed)
                _navigationService.GoBack();
        }

        protected override void OnDisposing()
        {
            ++_localLoadVersion;
            ++_intlLoadVersion;
            View.ViewLocalLicenseRequested -= OnViewLocalLicenseRequested;
            View.ViewInternationalLicenseRequested -= OnViewInternationalLicenseRequested;
            View.LocalPageRequested -= OnLocalPageRequested;
            View.InternationalPageRequested -= OnInternationalPageRequested;
            View.FilterChanged -= OnFilterChanged;
            View.CloseRequested -= OnCloseRequested;
        }
    }
}
