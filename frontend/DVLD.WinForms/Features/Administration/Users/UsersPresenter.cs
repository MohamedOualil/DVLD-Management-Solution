#nullable enable
using DVLD.Contracts.Common;
using DVLD.Contracts.Users;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Features.Persons;
using DVLD.WinForms.Features.Persons.Detail;
using DVLD.WinForms.Features.Settings;
using DVLD.WinForms.Shared;
using DVLD.WinForms.Shared.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Administration.Users
{
    public class UsersPresenter : PagedListPresenterBase<IUsersView, UsersListResponse>
    {
        private readonly ISettingsService _settingsService;
        private readonly IPersonService _personService;
        private List<UsersListResponse> _loadedUsers = [];

        public UsersPresenter(
            IUsersView view,
            ISettingsService settingsService,
            IPersonService personService,
            AppSession session,
            INavigationService navigationService)
            : base(view, session, navigationService)
        {
            _settingsService = settingsService;
            _personService = personService;

            View.AddUserRequested += OnAddUserRequested;
            View.ViewPersonRequested += OnViewPersonRequested;
            View.EditUserRequested += OnEditUserRequested;
            View.ChangePasswordRequested += OnChangePasswordRequested;
        }

        protected override int PageSize => 20;
        protected override string LoadFailedFallbackMessage => "No user accounts found for this filter.";
        protected override string EndpointErrorMessage => "Unable to reach the User management endpoint.";

        protected override bool CanLoadPage()
        {
            if (!_session.IsAdmin)
            {
                View.SetAdminAccessState(
                    false,
                    "Administrator Access Required",
                    "Only users with the Administrator role can view or manage employee user accounts.",
                    HeaderBadgeTone.Danger);
                View.DisplayPagination(1, 1, 0);
                return false;
            }

            View.SetAdminAccessState(
                true,
                "Admin User Directory Active",
                "Register new employee or admin logins, assign system roles, toggle access status, or reset passwords.",
                HeaderBadgeTone.Success);
            return true;
        }

        protected override object CaptureFilters()
        {
            bool? isActive = View.SelectedFilterIndex switch
            {
                0 => true,
                1 => false,
                _ => null
            };

            return (View.SearchTerm, isActive);
        }

        protected override Task<ApiResponse<PagedList<UsersListResponse>>> FetchPageAsync(
            int pageNumber,
            int pageSize,
            object? filterSnapshot,
            CancellationToken cancellationToken)
        {
            var (searchTerm, isActive) = ((string SearchTerm, bool? IsActive))filterSnapshot!;
            return _settingsService.GetUsersListAsync(pageNumber, pageSize, searchTerm, isActive, cancellationToken);
        }

        protected override void OnPageLoaded(PagedList<UsersListResponse> data, PagedList<UsersListResponse> page)
        {
            _loadedUsers = page.Items.ToList();
        }

        protected override void OnPageCleared()
        {
            _loadedUsers = [];
        }

        private async void OnAddUserRequested(object? sender, EventArgs e)
        {
            if (!_session.IsAdmin) return;

            await RunActionAsync(async () =>
            {
                UserEditorPresenter? editorPresenter = null;
                bool saved = _navigationService.ShowDialog<UserEditorPresenter, IUserEditorView>(presenter =>
                {
                    editorPresenter = presenter;
                    presenter.ConfigureForCreate();
                });

                if (saved && !IsDisposed)
                {
                    View.ShowSuccess($"Employee user @{editorPresenter?.SavedUsername} created successfully.");
                    await LoadPageAsync(CurrentPage);
                }
            });
        }

        private async void OnEditUserRequested(object? sender, int userId)
        {
            if (!_session.IsAdmin || userId <= 0) return;

            await RunActionAsync(async () =>
            {
                var user = await ResolveUserAsync(userId);
                if (IsDisposed || user is null) return;

                bool isSelf = user.UserId == _session.UserId;
                bool saved = _navigationService.ShowDialog<UserEditorPresenter, IUserEditorView>(
                    presenter => presenter.ConfigureForEdit(user, isSelf));

                if (saved && !IsDisposed)
                {
                    View.ShowSuccess($"Updated permissions for @{user.UserName}.");
                    await LoadPageAsync(CurrentPage);
                }
            });
        }

        private async void OnChangePasswordRequested(object? sender, int userId)
        {
            if (!_session.IsAdmin || userId <= 0) return;

            await RunActionAsync(async () =>
            {
                var user = await ResolveUserAsync(userId);
                if (IsDisposed || user is null) return;

                bool isSelf = user.UserId == _session.UserId;
                bool saved = _navigationService.ShowDialog<UserEditorPresenter, IUserEditorView>(
                    presenter => presenter.ConfigureForChangePassword(user, isSelf));

                if (!saved || IsDisposed)
                    return;

                if (isSelf)
                {
                    _session.Logout();
                    View.NotifyPasswordUpdatedAndReturnToSignIn();
                }
                else
                {
                    View.ShowSuccess($"Password updated successfully for @{user.UserName}.");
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
                "Unable to load linked person profile."));
        }

        private async Task<UserResponse?> ResolveUserAsync(int userId)
        {
            try
            {
                var response = await _settingsService.GetUserAsync(userId);
                if (response.IsSuccess && response.Data is not null)
                    return response.Data;

                var cached = _loadedUsers.FirstOrDefault(u => u.UserId == userId);
                if (cached is not null)
                {
                    return new UserResponse
                    {
                        UserId = cached.UserId,
                        PersonId = cached.PersonId,
                        FullName = cached.FullName,
                        UserName = cached.UserName,
                        Role = cached.Role,
                        IsActive = cached.IsActive
                    };
                }

                View.ShowError(response.Error.ToDisplayMessage($"Unable to load user #{userId}."));
            }
            catch
            {
                if (!IsDisposed)
                    View.ShowError($"Unable to load user #{userId}.");
            }

            return null;
        }

        protected override void OnDisposing()
        {
            View.AddUserRequested -= OnAddUserRequested;
            View.ViewPersonRequested -= OnViewPersonRequested;
            View.EditUserRequested -= OnEditUserRequested;
            View.ChangePasswordRequested -= OnChangePasswordRequested;
        }
    }
}
