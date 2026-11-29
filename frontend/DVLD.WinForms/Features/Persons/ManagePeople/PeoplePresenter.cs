#nullable enable
using DVLD.Contracts.Common;
using DVLD.Contracts.Enums;
using DVLD.Contracts.Persons;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Features.Persons.Detail;
using DVLD.WinForms.Shared;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Persons.ManagePeople
{
    public class PeoplePresenter : PagedListPresenterBase<IPeopleView, GetAllPersonResponse>
    {
        private readonly IPersonService _personService;

        public PeoplePresenter(
            IPeopleView view,
            IPersonService personService,
            AppSession session,
            INavigationService navigationService)
            : base(view, session, navigationService)
        {
            _personService = personService;

            View.AddPersonRequested += OnAddPersonRequested;
            View.ViewPersonRequested += OnViewPersonRequested;
            View.EditPersonRequested += OnEditPersonRequested;
            View.DeletePersonRequested += OnDeletePersonRequested;
            View.SetCanDelete(_session.IsAdmin);
        }

        protected override int PageSize => 15;
        protected override string LoadFailedFallbackMessage => "Unable to load people directory.";
        protected override string EndpointErrorMessage => "Unable to reach the people directory endpoint.";

        protected override object CaptureFilters()
        {
            Gender? gender = View.SelectedFilterIndex switch
            {
                1 => Gender.Male,
                2 => Gender.Female,
                _ => null
            };

            return (View.SearchTerm, gender);
        }

        protected override Task<ApiResponse<PagedList<GetAllPersonResponse>>> FetchPageAsync(
            int pageNumber,
            int pageSize,
            object? filterSnapshot,
            CancellationToken cancellationToken)
        {
            var (searchTerm, gender) = ((string SearchTerm, Gender? Gender))filterSnapshot!;
            return _personService.GetAllPersonsAsync(pageNumber, pageSize, searchTerm, gender, cancellationToken);
        }

        private async void OnAddPersonRequested(object? sender, EventArgs e)
        {
            await RunActionAsync(async () =>
            {
                try
                {
                    PersonEditorPresenter? editorPresenter = null;
                    bool saved = _navigationService.ShowDialog<PersonEditorPresenter, IPersonEditorView>(presenter =>
                    {
                        editorPresenter = presenter;
                        presenter.ConfigureForCreate();
                    });

                    if (!saved || IsDisposed)
                        return;

                    int createdPersonId = editorPresenter?.SavedPersonId ?? 0;
                    View.ShowSuccess(createdPersonId > 0
                        ? $"Citizen record #{createdPersonId} created successfully."
                        : "Citizen record created successfully.");
                    await LoadPageAsync(CurrentPage);
                }
                catch
                {
                    if (!IsDisposed)
                        View.ShowError("Unable to open the citizen creation dialog.");
                }
            });
        }

        private async void OnViewPersonRequested(object? sender, int personId)
        {
            if (personId <= 0) return;

            await RunActionAsync(() => ShowModalFromApiAsync(
                () => _personService.GetPerson(personId),
                person => _navigationService.ShowDialog<PersonCardForm>(form => form.DisplayPerson(person)),
                View.ShowError,
                "Unable to load person profile.",
                setLoading: View.SetLoading));
        }

        private async void OnEditPersonRequested(object? sender, int personId)
        {
            if (personId <= 0) return;

            await RunActionAsync(async () =>
            {
                try
                {
                    bool saved = _navigationService.ShowDialog<PersonEditorPresenter, IPersonEditorView>(
                        presenter => presenter.ConfigureForEdit(personId));

                    if (!saved || IsDisposed)
                        return;

                    View.ShowSuccess($"Citizen record #{personId} updated successfully.");
                    await LoadPageAsync(CurrentPage);
                }
                catch
                {
                    if (!IsDisposed)
                        View.ShowError("Unable to open the citizen edit dialog.");
                }
            });
        }

        private async void OnDeletePersonRequested(object? sender, int personId)
        {
            if (IsDisposed || IsActionBusy || personId <= 0 || !_session.IsAdmin)
                return;

            if (!View.ConfirmDelete(personId))
                return;

            await RunActionAsync(async () =>
            {
                View.SetLoading(true);
                try
                {
                    var response = await _personService.DeletePersonAsync(personId);
                    if (IsDisposed) return;

                    if (response.IsSuccess)
                    {
                        View.ShowSuccess($"Citizen record #{personId} deleted successfully.");
                        await LoadPageAsync(CurrentPage);
                    }
                    else
                    {
                        View.ShowError(response.Error.ToDisplayMessage("Unable to delete person record."));
                    }
                }
                catch
                {
                    if (!IsDisposed)
                        View.ShowError("Unable to reach the server to delete person record.");
                }
                finally
                {
                    if (!IsDisposed)
                        View.SetLoading(false);
                }
            });
        }

        protected override void OnDisposing()
        {
            View.AddPersonRequested -= OnAddPersonRequested;
            View.ViewPersonRequested -= OnViewPersonRequested;
            View.EditPersonRequested -= OnEditPersonRequested;
            View.DeletePersonRequested -= OnDeletePersonRequested;
        }
    }
}
