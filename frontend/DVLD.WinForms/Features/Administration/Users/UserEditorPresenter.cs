#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.Persons;
using DVLD.Contracts.Users;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Features.Persons;
using DVLD.WinForms.Features.Settings;
using DVLD.WinForms.Shared;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Validation.Validators;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Administration.Users
{
    public class UserEditorPresenter : EditorDialogPresenterBase<IUserEditorView>
    {
        private readonly IPersonService _personService;
        private readonly ISettingsService _settingsService;

        private UserEditorMode _mode = UserEditorMode.Create;
        private int _targetUserId;
        private bool _isSelfEdit;
        private bool _isSelfPasswordChange;
        private Role _originalRole;
        private bool _originalIsActive;
        private int _linkedPersonId;
        private int _lookupVersion;

        public UserEditorPresenter(
            IUserEditorView view,
            IPersonService personService,
            ISettingsService settingsService,
            IFormFeedback feedback,
            AppSession session,
            INavigationService navigationService)
            : base(view, feedback, session, navigationService)
        {
            _personService = personService;
            _settingsService = settingsService;

            View.LookupPersonRequested += OnLookupPersonRequested;
            View.LookupInputChanged += OnLookupInputChanged;
        }

        public int CreatedUserId { get; private set; }
        public string SavedUsername { get; private set; } = string.Empty;

        protected override string SaveUnexpectedErrorMessage => "An unexpected error occurred while saving user changes.";

        public void ConfigureForCreate()
        {
            _mode = UserEditorMode.Create;
            _targetUserId = 0;
            _isSelfEdit = false;
            _isSelfPasswordChange = false;
            _linkedPersonId = 0;
            CreatedUserId = 0;
            SavedUsername = string.Empty;
            IsLoading = false;
            IsLoaded = true;

            View.Errors.ClearErrors();
            View.SetCreateMode();
        }

        public void ConfigureForEdit(UserResponse user, bool isSelf = false)
        {
            ArgumentNullException.ThrowIfNull(user);

            _mode = UserEditorMode.EditRoleAndStatus;
            _targetUserId = user.UserId;
            _isSelfEdit = isSelf;
            _isSelfPasswordChange = false;
            _originalRole = user.Role;
            _originalIsActive = user.IsActive;
            _linkedPersonId = user.PersonId;
            SavedUsername = user.UserName;
            IsLoading = false;
            IsLoaded = true;

            View.Errors.ClearErrors();
            View.SetEditMode(user, isSelf);
        }

        public void ConfigureForChangePassword(UserResponse user, bool isSelf = false)
        {
            ArgumentNullException.ThrowIfNull(user);

            _mode = UserEditorMode.ChangePassword;
            _targetUserId = user.UserId;
            _isSelfEdit = isSelf;
            _isSelfPasswordChange = isSelf;
            _linkedPersonId = user.PersonId;
            SavedUsername = user.UserName;
            IsLoading = false;
            IsLoaded = true;

            View.Errors.ClearErrors();
            View.SetChangePasswordMode(user, isSelf);
        }

        private void OnLookupInputChanged(object? sender, EventArgs e)
        {
            if (IsDisposed || _mode != UserEditorMode.Create || _linkedPersonId <= 0)
                return;

            _linkedPersonId = 0;
            View.ClearLinkedPerson();
        }

        private async void OnLookupPersonRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || _mode != UserEditorMode.Create || IsSaving)
                return;

            View.Errors.ClearFieldError("PersonId");
            string query = View.PersonLookupQuery;
            if (!Feedback.Validate(new UserPersonLookupData(query), View.Errors, clearErrors: false))
                return;

            int version = ++_lookupVersion;
            CancellationToken ct = ResetLoadToken();
            View.SetLookupBusy(true);

            ApiResponse<PersonResponse> response = await LookupPersonAsync(query, ct);
            if (IsDisposed || response.IsCancelled || ct.IsCancellationRequested || version != _lookupVersion)
                return;

            View.SetLookupBusy(false);

            if (response.IsNetworkError)
            {
                _linkedPersonId = 0;
                View.ClearLinkedPerson();
                View.SetStatusBanner("Lookup Failed", "Unable to reach the person service.", HeaderBadgeTone.Danger);
                return;
            }

            if (!response.IsSuccess || response.Data is null)
            {
                _linkedPersonId = 0;
                View.ClearLinkedPerson();
                View.Errors.ShowFieldError("PersonId", response.GetErrorMessage($"No citizen record matched '{query}'."));
                return;
            }

            PersonResponse person = response.Data;
            _linkedPersonId = person.PersonId;

            string fullName = string.Join(" ",
                new[] { person.FirstName, person.SecondName, person.ThirdName, person.LastName }
                    .Where(s => !string.IsNullOrWhiteSpace(s)));

            View.DisplayLinkedPerson(person.PersonId, fullName, person.NationalNo);
            View.SetStatusBanner(
                $"Linked: {(string.IsNullOrWhiteSpace(fullName) ? $"Person #{person.PersonId}" : fullName)}",
                "Now enter a unique employee username, choose their role (Employee or Admin), and set an initial password.",
                HeaderBadgeTone.Success);
        }

        private async Task<ApiResponse<PersonResponse>> LookupPersonAsync(string query, CancellationToken ct)
        {
            if (int.TryParse(query, out int personId) && personId > 0)
            {
                ApiResponse<PersonResponse> response = await _personService.GetPerson(personId, ct);
                if (!ct.IsCancellationRequested && !response.IsCancelled && !response.IsNetworkError &&
                    (!response.IsSuccess || response.Data is null))
                {
                    ApiResponse<PersonResponse> byNationalNo = await _personService.GetPersonByNationalNo(query, ct);
                    if (byNationalNo.IsSuccess && byNationalNo.Data is not null)
                        return byNationalNo;
                }

                return response;
            }

            return await _personService.GetPersonByNationalNo(query, ct);
        }

        protected override async Task OnSaveRequestedAsync()
        {
            switch (_mode)
            {
                case UserEditorMode.Create:
                    await SaveCreateAsync();
                    break;

                case UserEditorMode.EditRoleAndStatus:
                    await SaveEditAsync();
                    break;

                case UserEditorMode.ChangePassword:
                    await SavePasswordAsync();
                    break;
            }
        }

        private async Task SaveCreateAsync()
        {
            var input = new UserEditorCreateData(
                _linkedPersonId,
                View.UsernameInput,
                View.SelectedRole,
                View.IsActiveInput,
                View.PasswordInput,
                View.ConfirmPasswordInput);

            if (!Feedback.Validate(input, View.Errors))
                return;

            string username = input.Username;
            var request = new CreateUserRequest
            {
                PersonId = input.PersonId,
                Username = username,
                Password = input.Password,
                Roles = (int)input.SelectedRole,
                IsActive = input.IsActive
            };

            SetSaving(true);
            ApiResponse<int> response = await _settingsService.CreateUserAsync(request);
            if (IsDisposed)
                return;

            if (!response.IsSuccess || response.Data <= 0)
            {
                SetSaving(false);
                Feedback.ShowApiError(response, View.Errors,
                    "Unable to create user account.",
                    "Unable to reach the server. Please try again.");
                return;
            }

            CreatedUserId = response.Data;
            SavedUsername = username;
            View.CloseWithSuccess();
        }

        private async Task SaveEditAsync()
        {
            var input = new UserEditorEditData(View.SelectedRole, View.IsActiveInput, _isSelfEdit);
            if (!Feedback.Validate(input, View.Errors))
                return;

            if (input.SelectedRole == _originalRole && input.IsActive == _originalIsActive)
            {
                View.CloseWithCancel();
                return;
            }

            var request = new UpdateUserRequest
            {
                Role = input.SelectedRole,
                IsActive = input.IsActive
            };

            SetSaving(true);
            ApiResponse<object> response = await _settingsService.UpdateUserAsync(_targetUserId, request);
            if (IsDisposed)
                return;

            if (!response.IsSuccess)
            {
                SetSaving(false);
                Feedback.ShowApiError(response, View.Errors,
                    "Unable to update user permissions.",
                    "Unable to reach the server. Please try again.");
                return;
            }

            View.CloseWithSuccess();
        }

        private async Task SavePasswordAsync()
        {
            var input = new PasswordConfirmationInput(
                View.CurrentPasswordInput,
                View.PasswordInput,
                View.ConfirmPasswordInput,
                RequireCurrentPassword: _isSelfPasswordChange);

            if (!Feedback.Validate(input, View.Errors))
                return;

            var request = new ChangePasswordRequest
            {
                CurrentPassword = _isSelfPasswordChange ? input.CurrentPassword : null,
                NewPassword = input.NewPassword
            };

            SetSaving(true);
            ApiResponse<object> response = await _settingsService.ChangePasswordAsync(_targetUserId, request);
            if (IsDisposed)
                return;

            if (!response.IsSuccess)
            {
                SetSaving(false);
                Feedback.ShowApiError(response, View.Errors,
                    "Unable to update user password.",
                    "Unable to reach the server. Please try again.");
                return;
            }

            View.CloseWithSuccess();
        }

        protected override void OnEditorDisposing()
        {
            ++_lookupVersion;
            View.LookupPersonRequested -= OnLookupPersonRequested;
            View.LookupInputChanged -= OnLookupInputChanged;
        }
    }
}
