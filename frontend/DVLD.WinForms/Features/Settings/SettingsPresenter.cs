#nullable enable
using DVLD.Contracts.Persons;
using DVLD.Contracts.Users;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared;
using DVLD.WinForms.Shared.Helpers;
using DVLD.WinForms.Shared.Validation;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Settings
{
    public class SettingsPresenter : EditorPresenterBase<ISettingsView>
    {
        private readonly ISettingsService _settingsService;
        private readonly IValidationService _validation;
        private DateTime _dateOfBirth = new(1995, 1, 1);
        private byte _gender = 1;
        private string _zipCode = "10000";
        private int _countryId = 1;
        private byte[]? _currentPhoto;
        private string _loadedNationalNo = string.Empty;
        private string? _pendingLocalPhotoPath;
        private byte[]? _pendingPhotoBytes;
        private string? _pendingPhotoFileName;
        private bool _isSavingProfile;
        private bool _isSavingPassword;
        private bool _profileDirty;
        private bool _passwordDirty;

        public SettingsPresenter(
            ISettingsView view,
            ISettingsService settingsService,
            IValidationService validation,
            AppSession session,
            INavigationService navigationService)
            : base(view, session, navigationService)
        {
            _settingsService = settingsService;
            _validation = validation;

            View.LoadRequested += View_OnViewLoaded;
            View.SaveProfileRequested += View_OnSaveProfileRequested;
            View.ChangePasswordRequested += View_OnChangePasswordRequested;
            View.ChangePhotoRequested += View_OnChangePhotoRequested;
            View.ProfileInputChanged += View_ProfileInputChanged;
            View.PasswordInputChanged += View_PasswordInputChanged;
        }

        private async void View_OnViewLoaded(object? sender, EventArgs e)
        {
            if (IsDisposed) return;

            try
            {
                string displayName = string.IsNullOrWhiteSpace(_session.Username) ? "Administrator" : _session.Username;
                string roleText = _session.IsAdmin ? "Administrator" : _session.Role.ToString();
                View.SetHeaderProfile(displayName, roleText, string.Empty, GetInitials(displayName), null);
                View.ApplyRolePermissions(_session.IsAdmin);

                if (!_session.IsAdmin)
                    return;

                await LoadCurrentProfileAsync();
            }
            catch
            {
                if (!IsDisposed)
                    View.SetProfileLoadFailed("An unexpected error occurred while initializing settings.");
            }
        }

        private void View_ProfileInputChanged(object? sender, EventArgs e)
        {
            if (IsDisposed) return;
            _profileDirty = true;
            UpdateDirtyState();
        }

        private void View_PasswordInputChanged(object? sender, EventArgs e)
        {
            if (IsDisposed) return;
            _passwordDirty = View.HasPasswordInput();
            UpdateDirtyState();
        }

        private void UpdateDirtyState()
        {
            SetDirty(_profileDirty || _passwordDirty);
        }

        private async Task LoadCurrentProfileAsync()
        {
            if (IsDisposed)
                return;

            if (_session.PersonId <= 0)
            {
                View.SetProfileLoadFailed("No person profile is linked to this operator account.");
                return;
            }

            _pendingLocalPhotoPath = null;
            _pendingPhotoBytes = null;
            _pendingPhotoFileName = null;
            _profileDirty = false;
            UpdateDirtyState();

            CancellationToken ct = ResetLoadToken();
            View.SetProfileLoading(true);
            bool loadFailed = false;

            try
            {
                var response = await _settingsService.GetPersonAsync(_session.PersonId, ct);
                if (IsDisposed || ct.IsCancellationRequested)
                    return;

                if (!response.IsSuccess || response.Data is null)
                {
                    loadFailed = true;
                    View.SetProfileLoadFailed(response.Error.ToDisplayMessage("Failed to load operator profile."));
                    return;
                }

                var p = response.Data;
                _dateOfBirth = p.DateOfBirth == default ? new DateTime(1995, 1, 1) : p.DateOfBirth;
                _gender = p.Gender == 0 ? (byte)1 : (byte)p.Gender;
                _zipCode = string.IsNullOrWhiteSpace(p.ZipCode) ? "10000" : p.ZipCode;
                _countryId = p.CountryId <= 0 ? 1 : p.CountryId;
                _currentPhoto = p.Photo;
                _loadedNationalNo = p.NationalNo ?? string.Empty;

                View.PopulateProfile(new OperatorProfileData(
                    p.FirstName ?? string.Empty,
                    p.SecondName ?? string.Empty,
                    p.ThirdName ?? string.Empty,
                    p.LastName ?? string.Empty,
                    _loadedNationalNo,
                    p.Phone ?? string.Empty,
                    p.Email ?? string.Empty,
                    p.City ?? string.Empty,
                    p.State ?? string.Empty,
                    p.Street ?? string.Empty));

                string fullName = $"{p.FirstName} {p.LastName}".Trim();
                if (string.IsNullOrWhiteSpace(fullName))
                    fullName = _session.Username;

                string roleText = _session.IsAdmin ? "Administrator" : _session.Role.ToString();
                View.SetHeaderProfile(fullName, roleText, _loadedNationalNo, GetInitials(fullName), _currentPhoto);
                _profileDirty = false;
                UpdateDirtyState();
            }
            catch (OperationCanceledException ex) when (IsCallerCancellation(ex, ct))
            {
                loadFailed = true;
            }
            catch
            {
                if (!IsDisposed)
                {
                    loadFailed = true;
                    View.SetProfileLoadFailed("Could not reach the server to load your profile.");
                }
            }
            finally
            {
                if (!IsDisposed && !loadFailed)
                    View.SetProfileLoading(false);
            }
        }

        private async void View_OnSaveProfileRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || !_session.IsAdmin || _isSavingProfile) return;

            OperatorProfileData profile = View.ReadProfileInput();
            if (!TryValidate(_validation, profile, View.ProfileErrors))
                return;

            if (_session.PersonId <= 0)
            {
                View.ProfileErrors.ShowGlobalError("No person profile is linked to this operator account.");
                return;
            }

            _isSavingProfile = true;
            View.SetProfileSaving(true);
            View.ProfileErrors.ShowFeedback("Saving changes...", isError: false);

            try
            {
                bool hasNewPhoto = _pendingPhotoBytes is { Length: > 0 } || !string.IsNullOrWhiteSpace(_pendingLocalPhotoPath);

                string secondName = profile.SecondName.Trim();
                string thirdName = profile.ThirdName.Trim();
                string email = profile.Email.Trim();
                string nationalNo = string.IsNullOrWhiteSpace(profile.NationalNo)
                    ? _loadedNationalNo
                    : profile.NationalNo.Trim();
                int resolvedCountryId = _countryId <= 0 ? 1 : _countryId;

                var request = new UpdatePersonRequest
                {
                    Id = _session.PersonId,
                    FirstName = profile.FirstName.Trim(),
                    SecondName = string.IsNullOrEmpty(secondName) ? null : secondName,
                    ThirdName = string.IsNullOrEmpty(thirdName) ? null : thirdName,
                    LastName = profile.LastName.Trim(),
                    NationalNo = nationalNo,
                    CountryId = resolvedCountryId,
                    DateOfBirth = _dateOfBirth,
                    Gender = _gender == 0 ? (byte)1 : _gender,
                    Phone = profile.Phone.Trim(),
                    Email = string.IsNullOrEmpty(email) ? null : email,
                    Street = profile.Street.Trim(),
                    City = profile.City.Trim(),
                    State = profile.State.Trim(),
                    ZipCode = string.IsNullOrWhiteSpace(_zipCode) ? "10000" : _zipCode.Trim(),
                    AddressCountryId = resolvedCountryId
                };

                var response = await _settingsService.UpdatePersonAsync(
                    _session.PersonId,
                    request,
                    _pendingLocalPhotoPath,
                    _pendingPhotoBytes,
                    _pendingPhotoFileName);
                if (IsDisposed) return;

                if (response.IsSuccess)
                {
                    _pendingLocalPhotoPath = null;
                    _pendingPhotoBytes = null;
                    _pendingPhotoFileName = null;
                    _profileDirty = false;
                    UpdateDirtyState();

                    if (hasNewPhoto)
                    {
                        await LoadCurrentProfileAsync();
                        if (IsDisposed) return;
                    }
                    else
                    {
                        string fullName = $"{request.FirstName} {request.LastName}".Trim();
                        string roleText = _session.IsAdmin ? "Administrator" : _session.Role.ToString();
                        View.SetHeaderProfile(fullName, roleText, request.NationalNo, GetInitials(fullName), _currentPhoto);
                    }

                    View.ProfileErrors.ShowFeedback("Profile updated successfully!", isError: false);
                    View.ShowSuccess("Profile updated successfully.");
                }
                else
                {
                    ApplyApiError(response.Error, "Failed to update profile.", View.ProfileErrors);
                }
            }
            catch
            {
                if (!IsDisposed)
                    View.ProfileErrors.ShowGlobalError("Could not reach the server to save profile.");
            }
            finally
            {
                _isSavingProfile = false;
                if (!IsDisposed)
                    View.SetProfileSaving(false);
            }
        }

        private async void View_OnChangePasswordRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || !_session.IsAdmin || _isSavingPassword) return;

            PasswordChangeInput input = View.ReadPasswordInput();
            var passwordInput = new PasswordConfirmationInput(
                input.CurrentPassword,
                input.NewPassword,
                input.ConfirmPassword,
                RequireCurrentPassword: true);

            if (!TryValidate(_validation, passwordInput, View.PasswordErrors, actionVerb: "updating password"))
                return;

            _isSavingPassword = true;
            View.SetPasswordSaving(true);
            View.PasswordErrors.ShowFeedback("Updating password...", isError: false);

            try
            {
                var response = await _settingsService.ChangePasswordAsync(_session.UserId, new ChangePasswordRequest
                {
                    CurrentPassword = input.CurrentPassword,
                    NewPassword = input.NewPassword
                });

                if (IsDisposed) return;

                if (response.IsSuccess)
                {
                    View.ClearPasswordInputs();
                    View.PasswordErrors.ClearErrors();
                    _profileDirty = false;
                    _passwordDirty = false;
                    UpdateDirtyState();
                    View.PasswordErrors.ShowFeedback("Password updated successfully!", isError: false);
                    View.ShowSuccess("Password updated. Please sign in again.");

                    _session.Logout();
                    View.NotifyPasswordUpdatedAndReturnToSignIn();
                }
                else
                {
                    ApplyApiError(
                        response.Error,
                        "Failed to update password.",
                        View.PasswordErrors,
                        actionVerb: "updating password");
                }
            }
            catch
            {
                if (!IsDisposed)
                    View.PasswordErrors.ShowGlobalError("Could not reach the server to update password.");
            }
            finally
            {
                _isSavingPassword = false;
                if (!IsDisposed)
                    View.SetPasswordSaving(false);
            }
        }

        private void View_OnChangePhotoRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || !_session.IsAdmin || _isSavingProfile) return;

            string? selectedFilePath = View.BrowsePhotoFile("Select Profile Photo");
            if (selectedFilePath is null)
                return;

            var result = PersonPhotoHelper.ValidateAndReadFile(selectedFilePath);
            if (!result.IsSuccess)
            {
                View.ProfileErrors.ShowGlobalError(result.ErrorMessage ?? "Unable to load selected photo.");
                return;
            }

            _pendingLocalPhotoPath = result.FilePath;
            _pendingPhotoBytes = result.Bytes;
            _pendingPhotoFileName = string.IsNullOrWhiteSpace(result.FilePath)
                ? "photo.jpg"
                : Path.GetFileName(result.FilePath);
            _profileDirty = true;
            UpdateDirtyState();

            OperatorProfileData profile = View.ReadProfileInput();
            string fullName = $"{profile.FirstName} {profile.LastName}".Trim();
            if (string.IsNullOrWhiteSpace(fullName))
                fullName = _session.Username;

            string roleText = _session.IsAdmin ? "Administrator" : _session.Role.ToString();
            View.SetHeaderProfile(fullName, roleText, _loadedNationalNo, GetInitials(fullName), result.Bytes);
            View.ProfileErrors.ShowFeedback("Photo selected. Click 'Save Profile Changes' to upload and apply.", isError: false);
        }

        private static string GetInitials(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "OP";
            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1)
                return parts[0].Length >= 2 ? parts[0][..2].ToUpperInvariant() : parts[0].ToUpperInvariant();
            return $"{parts[0][0]}{parts[^1][0]}".ToUpperInvariant();
        }

        protected override void OnDisposing()
        {
            View.LoadRequested -= View_OnViewLoaded;
            View.SaveProfileRequested -= View_OnSaveProfileRequested;
            View.ChangePasswordRequested -= View_OnChangePasswordRequested;
            View.ChangePhotoRequested -= View_OnChangePhotoRequested;
            View.ProfileInputChanged -= View_ProfileInputChanged;
            View.PasswordInputChanged -= View_PasswordInputChanged;
        }
    }
}
