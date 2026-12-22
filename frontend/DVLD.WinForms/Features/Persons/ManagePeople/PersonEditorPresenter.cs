#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.Persons;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Helpers;
using System;
using System.IO;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Persons.ManagePeople
{
    public class PersonEditorPresenter : EditorDialogPresenterBase<IPersonEditorView>
    {
        private readonly IPersonService _personService;
        private int? _editingPersonId;
        private string _state = "Central";
        private string _zipCode = "11118";
        private int _countryId = 1;
        private bool _hasServerPhoto;
        private string? _pendingLocalPhotoPath;
        private byte[]? _pendingPhotoBytes;
        private string? _pendingPhotoFileName;
        private bool _removePhoto;

        public int SavedPersonId { get; private set; }

        public PersonEditorPresenter(
            IPersonEditorView view,
            IPersonService personService,
            IFormFeedback feedback,
            AppSession session,
            INavigationService navigationService)
            : base(view, feedback, session, navigationService)
        {
            _personService = personService;

            View.SelectPhotoRequested += OnSelectPhotoRequested;
            View.RemovePhotoRequested += OnRemovePhotoRequested;
        }

        protected override string LoadUnexpectedErrorMessage => "Unable to load citizen details for editing.";
        protected override string SaveUnexpectedErrorMessage => "An unexpected error occurred while validating the citizen record.";

        public void ConfigureForCreate()
        {
            _editingPersonId = null;
            SavedPersonId = 0;
            IsLoading = false;
            IsLoaded = true;
            ResetTransientState();

            View.Errors.ClearErrors();
            View.Populate(PersonEditorData.Empty);
            View.SetCreateMode();
            View.DisplayPhoto(null);
            View.SetRemovePhotoVisible(false);
        }

        public void ConfigureForEdit(int personId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(personId);

            _editingPersonId = personId;
            SavedPersonId = 0;
            IsLoading = false;
            IsLoaded = false;
            ResetTransientState();

            View.Errors.ClearErrors();
            View.Populate(PersonEditorData.Empty);
            View.SetEditMode(personId);
            View.DisplayPhoto(null);
            View.SetRemovePhotoVisible(false);
            View.SetLoading(true);
        }

        private void ResetTransientState()
        {
            _state = "Central";
            _zipCode = "11118";
            _countryId = 1;
            _hasServerPhoto = false;
            _pendingLocalPhotoPath = null;
            _pendingPhotoBytes = null;
            _pendingPhotoFileName = null;
            _removePhoto = false;
        }

        protected override async Task OnLoadRequestedAsync()
        {
            if (_editingPersonId is not int personId)
                return;

            IsLoading = true;
            ApiResponse<PersonResponse> response = await _personService.GetPerson(personId);
            if (IsDisposed)
                return;

            IsLoading = false;
            if (!response.IsSuccess || response.Data is null)
            {
                View.SetLoadFailed(response.GetErrorMessage(
                    "Unable to load person details for editing.",
                    "Unable to reach the server to load person details."));
                return;
            }

            PersonResponse person = response.Data;
            _state = string.IsNullOrWhiteSpace(person.State) ? "Central" : person.State;
            _zipCode = string.IsNullOrWhiteSpace(person.ZipCode) ? "11118" : person.ZipCode;
            _countryId = person.CountryId > 0 ? person.CountryId : 1;
            _hasServerPhoto = person.Photo is { Length: > 0 };
            _pendingLocalPhotoPath = null;
            _pendingPhotoBytes = null;
            _pendingPhotoFileName = null;
            _removePhoto = false;

            View.Populate(new PersonEditorData(
                person.FirstName,
                person.SecondName ?? string.Empty,
                person.ThirdName ?? string.Empty,
                person.LastName,
                person.NationalNo,
                person.DateOfBirth,
                (Gender)person.Gender == Gender.Female ? Gender.Female : Gender.Male,
                person.Phone,
                person.Email ?? string.Empty,
                person.City,
                person.Street));

            IsLoaded = true;
            View.Errors.ClearErrors();
            View.SetLoading(false);
            View.SetEditMode(person.PersonId, person.NationalNo);
            View.DisplayPhoto(person.Photo);
            View.SetRemovePhotoVisible(_hasServerPhoto);
        }

        private void OnSelectPhotoRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || IsSaving || IsLoading || !IsLoaded)
                return;

            string? selectedFilePath = View.BrowsePhotoFile("Select Citizen Photo");
            if (selectedFilePath is null)
                return;

            var result = PersonPhotoHelper.ValidateAndReadFile(selectedFilePath);
            if (!result.IsSuccess)
            {
                string errorMessage = result.ErrorMessage ?? "Unable to load selected photo.";
                View.Errors.ShowFieldError("Photo", errorMessage);
                return;
            }

            View.Errors.ClearFieldError("Photo");
            _pendingLocalPhotoPath = result.FilePath;
            _pendingPhotoBytes = result.Bytes;
            _pendingPhotoFileName = string.IsNullOrWhiteSpace(result.FilePath)
                ? "photo.png"
                : Path.GetFileName(result.FilePath);
            _removePhoto = false;
            View.SetRemovePhotoVisible(true);
            View.DisplayPhoto(result.Bytes);
            View.SetFooterHint("Photo selected. Click 'Save Person' to upload and save.");
        }

        private void OnRemovePhotoRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || IsSaving || IsLoading || !IsLoaded)
                return;

            View.Errors.ClearFieldError("Photo");
            _pendingLocalPhotoPath = null;
            _pendingPhotoBytes = null;
            _pendingPhotoFileName = null;
            _removePhoto = _hasServerPhoto;
            View.DisplayPhoto(null);
            View.SetRemovePhotoVisible(false);
            View.SetFooterHint("Photo removed. Click 'Save Person' to apply.");
        }

        protected override async Task OnSaveRequestedAsync()
        {
            PersonEditorData formData = View.ReadFormData();

            if (_editingPersonId is int personId)
            {
                UpdatePersonRequest updateRequest = BuildUpdateRequest(personId, formData);
                if (!Feedback.Validate(updateRequest, View.Errors))
                    return;

                SetSaving(true);
                ApiResponse<object> updateResponse = await _personService.UpdatePersonAsync(
                    personId,
                    updateRequest,
                    _pendingLocalPhotoPath,
                    _pendingPhotoBytes,
                    _pendingPhotoFileName);

                if (IsDisposed)
                    return;

                if (!updateResponse.IsSuccess)
                {
                    SetSaving(false);
                    Feedback.ShowApiError(
                        updateResponse,
                        View.Errors,
                        "Unable to update person record.",
                        "Unable to reach the server to update person record.");
                    return;
                }

                SavedPersonId = personId;
                View.CloseWithSuccess();
                return;
            }

            CreatePersonRequest createRequest = BuildCreateRequest(formData);
            if (!Feedback.Validate(createRequest, View.Errors))
                return;

            SetSaving(true);
            ApiResponse<int> createResponse = await _personService.CreatePersonAsync(
                createRequest,
                _pendingLocalPhotoPath,
                _pendingPhotoBytes,
                _pendingPhotoFileName);

            if (IsDisposed)
                return;

            if (!createResponse.IsSuccess || createResponse.Data <= 0)
            {
                SetSaving(false);
                Feedback.ShowApiError(
                    createResponse,
                    View.Errors,
                    "Unable to create person record.",
                    "Unable to reach the server to create person record.");
                return;
            }

            SavedPersonId = createResponse.Data;
            View.CloseWithSuccess();
        }

        private CreatePersonRequest BuildCreateRequest(PersonEditorData data) => new()
        {
            FirstName = data.FirstName.Trim(),
            SecondName = NullIfBlank(data.SecondName),
            ThirdName = NullIfBlank(data.ThirdName),
            LastName = data.LastName.Trim(),
            NationalNo = data.NationalNo.Trim(),
            DateOfBirth = data.DateOfBirth.Date,
            Gender = (short)data.Gender,
            Phone = data.Phone.Trim(),
            Email = NullIfBlank(data.Email),
            City = data.City.Trim(),
            Street = data.Street.Trim(),
            State = _state,
            ZipCode = _zipCode,
            CountryId = _countryId,
            AddressCountryId = _countryId
        };

        private UpdatePersonRequest BuildUpdateRequest(int personId, PersonEditorData data) => new()
        {
            Id = personId,
            FirstName = data.FirstName.Trim(),
            SecondName = NullIfBlank(data.SecondName),
            ThirdName = NullIfBlank(data.ThirdName),
            LastName = data.LastName.Trim(),
            NationalNo = data.NationalNo.Trim(),
            DateOfBirth = data.DateOfBirth.Date,
            Gender = (short)data.Gender,
            Phone = data.Phone.Trim(),
            Email = NullIfBlank(data.Email),
            City = data.City.Trim(),
            Street = data.Street.Trim(),
            State = _state,
            ZipCode = _zipCode,
            CountryId = _countryId,
            AddressCountryId = _countryId,
            RemovePhoto = _removePhoto
        };

        private static string? NullIfBlank(string? text) =>
            string.IsNullOrWhiteSpace(text) ? null : text.Trim();

        protected override void OnEditorDisposing()
        {
            View.SelectPhotoRequested -= OnSelectPhotoRequested;
            View.RemovePhotoRequested -= OnRemovePhotoRequested;
        }
    }
}
