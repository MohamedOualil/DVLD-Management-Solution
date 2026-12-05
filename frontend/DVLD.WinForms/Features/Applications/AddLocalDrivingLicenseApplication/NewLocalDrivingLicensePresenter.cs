using DVLD.Contracts.Enums;
using DVLD.Contracts.LocalLicenseApplications;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Features.Persons.SelectPerson;
using DVLD.WinForms.Shared.Enums;

using System;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Applications.AddLocalDrivingLicenseApplication
{
    public enum ApplicationWizardStep
    {
        PersonInfoStep = 1,
        ApplicantInfoStep = 2,
        CreateApplication = 3
    }
    public class NewLocalDrivingLicensePresenter : BasePresenter<INewLocalDrivingLicenseView>
    {
        private readonly IApplicationsService _applicationsService;
        private readonly SelectPersonPresenter _selectPersonPresenter;
        private readonly IFormFeedback _feedback;

        private int? _selectedPersonId = null;
        private int? _selectedLicenseClassId = null;
        private ApplicantSummaryRespond? _selectedApplicant;
        private string _selectedLicenseClassName = string.Empty;
        private readonly string _createdBy;

        private ApplicationWizardStep _step = ApplicationWizardStep.PersonInfoStep;

        private bool _isLoading;
        private bool _saveUncertain;

        public NewLocalDrivingLicensePresenter(
            IApplicationsService applicationsService,
            SelectPersonPresenter selectPersonPresenter,
            IFormFeedback feedback,
            INewLocalDrivingLicenseView view,
            AppSession session,
            INavigationService navigationService) : base(view, session, navigationService)
        {
            _applicationsService = applicationsService;
            _selectPersonPresenter = selectPersonPresenter;
            _feedback = feedback;
            _createdBy = session.Username;

            View.NextStepRequested += OnNextStepRequested;
            View.GoBackRequested += OnGoBackRequested;
            View.LicenseClassSelected += OnLicenseClassSelected;
            _selectPersonPresenter.PersonSelected += Presenter_PersonSelected;
            _selectPersonPresenter.NoPersonSelected += Presenter_NoPersonSelected;
        }

        private void OnGoBackRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || _isLoading)
                return;

            try
            {
                if (_step == ApplicationWizardStep.CreateApplication)
                {
                    LoadPersonInfoStep();
                    return;
                }

                if (_saveUncertain ||
                    _step != ApplicationWizardStep.ApplicantInfoStep)
                {
                    _navigationService.GoBack();
                    return;
                }

                LoadPersonInfoStep();
            }
            catch (Exception)
            {
                if (!IsDisposed)
                    View.ShowError(
                        "Unable to return to the previous page.");
            }

        }

        private void SetLoadingState(bool isLoading)
        {
            _isLoading = isLoading;
            View.SetLoading(isLoading);
            if (!isLoading)
                RefreshNextButton();
        }

        private async void OnNextStepRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || _isLoading)
                return;

            if (_step == ApplicationWizardStep.CreateApplication)
            {
                _navigationService.GoBack();
                return;
            }

            if (_saveUncertain)
                return;

            View.ClearErrors();
            CancellationToken ct = ResetLoadToken();

            switch (_step)
            {
                case ApplicationWizardStep.PersonInfoStep:
                    await LoadApplicantInfoStepAsync(ct);
                    break;

                case ApplicationWizardStep.ApplicantInfoStep:
                    await CreateApplicationAsync();
                    break;
            }
        }

        private async Task CreateApplicationAsync()
        {
            int personId = _selectedPersonId.GetValueOrDefault();
            int classId = _selectedLicenseClassId.GetValueOrDefault();

            if (!_feedback.Validate(new NewLocalDrivingLicenseData(personId, classId), out string errorMessage))
            {
                View.ShowError(errorMessage);
                return;
            }

            var request = new CreateLocalDrivingLicenseApplicationRequest
            {
                PersonId = personId,
                LicensesClassId = classId
            };

            SetLoadingState(true);
            ApiResponse<int> response = await _applicationsService.CreateApplication(request);
            if (IsDisposed)
                return;

            if (response.IsUncertain || (response.IsSuccess && response.Data <= 0))
            {
                ShowUncertainSave();
                SetLoadingState(false);
                return;
            }

            SetLoadingState(false);

            if (!response.IsSuccess)
            {
                View.ShowError(response.GetErrorMessage("Unable to create the application."));
                return;
            }

            // Update both presenter state and UI.
            SetDirty(false);
            SetStep(ApplicationWizardStep.CreateApplication);
            View.ShowCreatedApplication(
                response.Data,
                _selectedApplicant?.FullName ?? string.Empty,
                _selectedApplicant?.NationalNo ?? string.Empty,
                _selectedLicenseClassName,
                _selectedApplicant?.PaidFees ?? 0m,
                _createdBy);
        }



        public void LoadPersonInfoStep()
        {
            if (IsDisposed || _isLoading)
                return;

            _selectedPersonId = null;
            _selectedLicenseClassId = null;
            _selectedApplicant = null;
            _selectedLicenseClassName = string.Empty;
            _saveUncertain = false;
            SetDirty(false);

            _selectPersonPresenter.Reset();
            View.ShowPersonSelector(_selectPersonPresenter.ViewInstance);
            SetStep(ApplicationWizardStep.PersonInfoStep);
        }

        private void Presenter_NoPersonSelected()
        {
            if (IsDisposed || _isLoading)
                return;

            _selectedPersonId = null;
            _selectedLicenseClassId = null;
            _selectedApplicant = null;
            _selectedLicenseClassName = string.Empty;
            SetDirty(false);

            RefreshNextButton();

        }

        private async Task LoadApplicantInfoStepAsync(CancellationToken ct)
        {
            int personId = _selectedPersonId.GetValueOrDefault();

            if (personId <= 0)
            {
                View.ShowError("Select an applicant first.");
                return;
            }

            SetLoadingState(true);
            ApiResponse<ApplicantSummaryRespond> response = await _applicationsService.GetApplicantSummary(
                personId,
                (int)ApplicationTypeEnum.NewLocalDrivingLicenseService,
                ct);

            if (IsDisposed || response.IsCancelled || ct.IsCancellationRequested)
                return;

            SetLoadingState(false);

            if (!response.IsSuccess || response.Data is null)
            {
                View.ShowError(response.GetErrorMessage(
                    "Unable to load applicant information.",
                    "Unable to load applicant information. Please try again."));
                return;
            }

            if (response.Data.PersonId != personId)
            {
                View.ShowError(
                    "The returned information does not match the applicant.");
                return;
            }

            View.ShowApplicantInfo(response.Data, _session.Username);

            _selectedApplicant = response.Data;
            _selectedLicenseClassId = null;
            _selectedLicenseClassName = string.Empty;

            // Move to step 2 only after loading and displaying succeeded.
            SetStep(ApplicationWizardStep.ApplicantInfoStep);
        }



        private void OnLicenseClassSelected(object? sender, int classId)
        {

            if (IsDisposed || _isLoading ||
               _step != ApplicationWizardStep.ApplicantInfoStep)
            {
                return;
            }

            _selectedLicenseClassId =
                Enum.IsDefined(typeof(LicenseClassEnum), classId)
                    ? classId
                    : null;
            _selectedLicenseClassName = _selectedLicenseClassId.HasValue
                ? View.SelectedLicenseClassName
                : string.Empty;

            SetDirty(_selectedLicenseClassId.HasValue);
            View.ClearErrors();
            RefreshNextButton();
        }

        private void Presenter_PersonSelected(int personId)
        {

            if (IsDisposed || _isLoading ||
                _step != ApplicationWizardStep.PersonInfoStep)
            {
                return;
            }

            _selectedPersonId = personId > 0 ? personId : null;
            _selectedLicenseClassId = null;

            View.ClearErrors();
            RefreshNextButton();


        }

        protected override void OnDisposing()
        {
            View.NextStepRequested -= OnNextStepRequested;
            View.GoBackRequested -= OnGoBackRequested;
            View.LicenseClassSelected -= OnLicenseClassSelected;
            _selectPersonPresenter.PersonSelected -= Presenter_PersonSelected;
            _selectPersonPresenter.NoPersonSelected -= Presenter_NoPersonSelected;
            _selectPersonPresenter.Dispose();
        }


        private void SetStep(ApplicationWizardStep step)
        {
            _step = step;

            View.ClearErrors();
            View.UpdateStepState(step);

            RefreshNextButton();
        }

        private void RefreshNextButton()
        {
            View.IsNextStepEnabled = _step switch
            {
                ApplicationWizardStep.PersonInfoStep =>
                    _selectedPersonId is > 0,

                ApplicationWizardStep.ApplicantInfoStep =>
                    _selectedPersonId is > 0 &&
                    _selectedLicenseClassId is > 0 &&
                    !_saveUncertain,

                ApplicationWizardStep.CreateApplication => true,

                _ => false
            };
        }

        private void ShowUncertainSave()
        {
            _saveUncertain = true;

            View.ShowError(
                "Unable to confirm whether the application was saved. " +
                "Use Back to return to the list and check before trying again.");
        }

    }
}
