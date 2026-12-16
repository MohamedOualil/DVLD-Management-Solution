#nullable enable
using DVLD.Contracts.Common;
using DVLD.Contracts.Drivers;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Features.Licenses.LicenseHistory;
using DVLD.WinForms.Features.Persons;
using DVLD.WinForms.Features.Persons.Detail;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Drivers
{
    public class DriversPresenter : PagedListPresenterBase<IDriversView, DriversListResponse>
    {
        private readonly IDriversService _driversService;
        private readonly IPersonService _personService;

        public DriversPresenter(
            IDriversView view,
            IDriversService driversService,
            IPersonService personService,
            AppSession session,
            INavigationService navigationService)
            : base(view, session, navigationService)
        {
            _driversService = driversService;
            _personService = personService;

            View.RefreshRequested += OnRefreshRequested;
            View.ViewPersonRequested += OnViewPersonRequested;
            View.ViewLicenseHistoryRequested += OnViewLicenseHistoryRequested;
        }

        protected override int PageSize => 15;
        protected override string LoadFailedFallbackMessage => "Unable to load drivers directory.";
        protected override string EndpointErrorMessage => "Unable to reach the drivers directory endpoint.";

        protected override object CaptureFilters() => (View.SearchTerm, View.SelectedFilterIndex);

        protected override Task<ApiResponse<PagedList<DriversListResponse>>> FetchPageAsync(
            int pageNumber,
            int pageSize,
            object? filterSnapshot,
            CancellationToken cancellationToken)
        {
            var (searchTerm, activeFilterIndex) = ((string SearchTerm, int SelectedFilterIndex))filterSnapshot!;
            return _driversService.GetDriversAsync(pageNumber, pageSize, searchTerm, activeFilterIndex, cancellationToken);
        }

        private async void OnRefreshRequested(object? sender, EventArgs e)
        {
            try
            {
                await LoadPageAsync(CurrentPage);
            }
            catch
            {
                // Handled inside LoadPageAsync
            }
        }

        private async void OnViewPersonRequested(object? sender, int personId)
        {
            if (personId <= 0) return;

            await ShowModalFromApiAsync(
                () => _personService.GetPerson(personId),
                person => _navigationService.ShowDialog<PersonCardForm>(form => form.DisplayPerson(person)),
                View.ShowError,
                "Unable to load person profile.",
                setLoading: View.SetLoading);
        }

        private void OnViewLicenseHistoryRequested(object? sender, int personId)
        {
            if (IsDisposed || personId <= 0) return;

            _navigationService.NavigateTo<LicenseHistoryPresenter, ILicenseHistoryView>(
                presenter => presenter.LoadAsync(personId));
        }

        protected override void OnDisposing()
        {
            View.RefreshRequested -= OnRefreshRequested;
            View.ViewPersonRequested -= OnViewPersonRequested;
            View.ViewLicenseHistoryRequested -= OnViewLicenseHistoryRequested;
        }
    }
}
