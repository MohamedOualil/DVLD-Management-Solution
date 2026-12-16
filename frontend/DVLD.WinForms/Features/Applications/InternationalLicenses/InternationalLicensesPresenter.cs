#nullable enable
using DVLD.Contracts.Common;
using DVLD.Contracts.InternationalLicenses;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Features.Licenses;
using DVLD.WinForms.Features.Licenses.LicenseDetails;
using DVLD.WinForms.Features.Licenses.LicenseHistory;
using DVLD.WinForms.Features.Persons;
using DVLD.WinForms.Features.Persons.Detail;
using DVLD.WinForms.Shared;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Applications.InternationalLicenses
{
    public class InternationalLicensesPresenter
        : PagedListPresenterBase<IInternationalLicensesTabView, InternationalLicenseRowItem, PagedList<InternationalLicenseListItemDto>>
    {
        private readonly ILicensesService _licensesService;
        private readonly IPersonService _personService;

        public InternationalLicensesPresenter(
            IInternationalLicensesTabView view,
            ILicensesService licensesService,
            IPersonService personService,
            AppSession session,
            INavigationService navigationService)
            : base(view, session, navigationService)
        {
            _licensesService = licensesService;
            _personService = personService;

            View.ViewPersonRequested += OnViewPersonRequested;
            View.ViewLicenseRequested += OnViewLicenseRequested;
            View.ViewHistoryRequested += OnViewHistoryRequested;
        }

        protected override int PageSize => 10;
        protected override string LoadFailedFallbackMessage => "Unable to load international licenses.";
        protected override string EndpointErrorMessage => "Unable to load international licenses. Please try again.";

        protected override object CaptureFilters() => (View.SearchTerm, View.SelectedFilterIndex);

        protected override Task<ApiResponse<PagedList<InternationalLicenseListItemDto>>> FetchPageAsync(
            int pageNumber,
            int pageSize,
            object? filterSnapshot,
            CancellationToken cancellationToken)
        {
            var (searchTerm, statusFilter) = ((string SearchTerm, int SelectedFilterIndex))filterSnapshot!;
            return _licensesService.GetAllInternationalLicensesAsync(
                pageNumber,
                pageSize,
                searchTerm,
                statusFilter,
                cancellationToken);
        }

        protected override PagedList<InternationalLicenseRowItem> ExtractPage(PagedList<InternationalLicenseListItemDto> data)
        {
            var today = DateTime.Today;
            var rows = data.Items.Select(item => new InternationalLicenseRowItem(
                item.InternationalLicenseId,
                item.FullName,
                item.NationalNo,
                item.LocalLicenseId,
                item.ApplicationId,
                item.IssueDate,
                item.ExpirationDate,
                item.ExpirationDate.Date < today
                    ? "Expired"
                    : (item.IsActive ? "Active" : "Inactive"),
                item.PersonId)).ToList();

            return new PagedList<InternationalLicenseRowItem>(rows, data.TotalCount, data.PageNumber, data.PageSize);
        }

        private async void OnViewPersonRequested(object? sender, int personId)
        {
            if (personId <= 0) return;

            await ShowModalFromApiAsync(
                () => _personService.GetPerson(personId),
                person => _navigationService.ShowDialog<PersonCardForm>(form => form.DisplayPerson(person)),
                View.ShowError,
                "Unable to load driver profile.",
                networkError: "Unable to load driver profile.");
        }

        private async void OnViewLicenseRequested(object? sender, int licenseId)
        {
            if (licenseId <= 0) return;

            await ShowModalFromApiAsync(
                () => _licensesService.GetLicenseDetailAsync(licenseId),
                license => _navigationService.ShowDialog<LicenseCardForm>(form => form.DisplayLicense(license)),
                View.ShowError,
                $"License #{licenseId} details are unavailable.",
                networkError: "Unable to load license card.");
        }

        private void OnViewHistoryRequested(object? sender, int personId)
        {
            if (IsDisposed || personId <= 0) return;

            _navigationService.NavigateTo<LicenseHistoryPresenter, ILicenseHistoryView>(
                presenter => presenter.LoadAsync(personId));
        }

        protected override void OnDisposing()
        {
            View.ViewPersonRequested -= OnViewPersonRequested;
            View.ViewLicenseRequested -= OnViewLicenseRequested;
            View.ViewHistoryRequested -= OnViewHistoryRequested;
        }
    }
}
