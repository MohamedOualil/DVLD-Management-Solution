using DVLD.Contracts.LocalLicenseApplications;
using System;

namespace DVLD.WinForms.Features.Applications.AddLocalDrivingLicenseApplication
{
    public interface INewLocalDrivingLicenseView
    {
        bool IsNextStepEnabled { set; }
        string SelectedLicenseClassName { get; }
        void ShowError(string message);
        void ClearErrors();
        void ShowPersonSelector(object personSelectorView);
        void ShowApplicantInfo(ApplicantSummaryRespond applicant, string createdBy);
        event EventHandler? NextStepRequested;
        event EventHandler? GoBackRequested;
        event EventHandler<int>? LicenseClassSelected;
        void UpdateStepState(ApplicationWizardStep stepState);

        void SetLoading(bool isLoading);
        void ShowCreatedApplication(
            int localApplicationId,
            string applicantName,
            string nationalNo,
            string licenseClassName,
            decimal applicationFee,
            string createdBy);
    }
}
