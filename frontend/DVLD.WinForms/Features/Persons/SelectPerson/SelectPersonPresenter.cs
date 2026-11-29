using DVLD.Contracts.Persons;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Validation;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Persons.SelectPerson
{
    public class SelectPersonPresenter : BasePresenter<ISelectPersonView>
    {
        private readonly IPersonService _personService;
        private readonly IValidationService _validation;

        private bool _isSearching;
        private bool _hasSelectedPerson;

        public event Action<int>? PersonSelected;
        public event Action? NoPersonSelected;

        public enum SearchBy
        {
            PersonId = 0,
            NationalNo = 1,
        }

        public SelectPersonPresenter(
            ISelectPersonView view,
            IPersonService personService,
            IValidationService validation,
            AppSession session,
            INavigationService navigationService) :
            base(view, session, navigationService)
        {
            _personService = personService;
            _validation = validation;

            View.SearchRequested += View_SearchRequested;
            View.SearchCriteriaChanged += View_SearchCriteriaChanged;

            View.ClearPersonInfo();
            View.SetLoading(false);
        }

        private void View_SearchCriteriaChanged(object? sender, EventArgs e)
        {
            if (IsDisposed || _isSearching)
                return;

            ClearSelection();
        }

        private async void View_SearchRequested(object? sender, EventArgs e)
        {
            try
            {
                await SearchForPersonCardAsync();
            }
            catch
            {
                // Handled inside SearchForPersonCardAsync
            }
        }

        private async Task SearchForPersonCardAsync()
        {
            if (IsDisposed || _isSearching)
                return;

            ClearSelection();
            string searchTerm = View.SearchTerm?.Trim() ?? string.Empty;
            var searchBy = (SearchBy)View.SelectedFilterIndex;

            if (!TryValidate(_validation, new SelectPersonQueryData(searchTerm, searchBy), actionVerb: "searching"))
                return;

            _ = int.TryParse(searchTerm, out int parsedPersonId);

            _isSearching = true;
            CancellationToken ct = ResetLoadToken();
            View.SetLoading(true);
            try
            {
                ApiResponse<PersonResponse> response = searchBy == SearchBy.PersonId
                    ? await _personService.GetPerson(parsedPersonId, ct)
                    : await _personService.GetPersonByNationalNo(searchTerm, ct);

                if (IsDisposed || ct.IsCancellationRequested)
                    return;

                View.SetLoading(false);

                if (!response.IsSuccess)
                {
                    View.ShowError(response.GetErrorMessage("Unable to find the applicant."));
                    return;
                }

                if (response.Data is null || response.Data.PersonId <= 0)
                {
                    View.ShowError("The search returned invalid applicant information.");
                    return;
                }

                _hasSelectedPerson = true;
                View.LoadPersonInfo(response.Data);
                PersonSelected?.Invoke(response.Data.PersonId);
            }
            catch (Exception ex) when (IsCallerCancellation(ex, ct))
            {
                return;
            }
            catch
            {
                if (!IsDisposed)
                {
                    View.SetLoading(false);
                    ClearSelection();
                    View.ShowError("Unable to complete the search. Please try again.");
                }
            }
            finally
            {
                _isSearching = false;

                if (!IsDisposed)
                    View.SetLoading(false);
            }
        }

        private void ClearSelection()
        {
            View.ClearPersonInfo();
            if (_hasSelectedPerson)
            {
                _hasSelectedPerson = false;
                NoPersonSelected?.Invoke();
            }
        }

        public void Reset()
        {
            if (IsDisposed)
                return;

            CancelAndDisposeLoadToken();
            _isSearching = false;
            _hasSelectedPerson = false;
            View.SetLoading(false);
            View.Errors.ClearErrors();
            View.ResetSearch();
        }

        protected override void OnDisposing()
        {
            View.SearchRequested -= View_SearchRequested;
            View.SearchCriteriaChanged -= View_SearchCriteriaChanged;
        }
    }
}
