#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.Licenses;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Controls;
using System;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Licenses.InternationalPermit
{
    public class InternationalPermitPresenter : LicenseLookupPresenterBase<IInternationalPermitView>
    {
        private const decimal DefaultInternationalPermitFee = 50.00m;

        public InternationalPermitPresenter(
            IInternationalPermitView view,
            ILicensesService licensesService,
            IFormFeedback feedback,
            AppSession session,
            INavigationService navigationService)
            : base(view, licensesService, feedback, session, navigationService)
        {
            View.ResetView();
            View.DisplayPermitSummary(null, null, DateTime.Today, DateTime.Today.AddYears(1), null, _session.Username);
        }

        protected override void OnLicenseLookupError(string title, string message)
        {
            View.DisplayPermitSummary(null, null, DateTime.Today, DateTime.Today.AddYears(1), null, _session.Username);
            View.SetEligibility(false, title, message, HeaderBadgeTone.Danger);
        }

        protected override bool OnLicenseLoaded(GetLicenseDetailResponse license)
        {
            decimal permitFee = license.InternationalPermitApplicationFee > 0
                ? license.InternationalPermitApplicationFee
                : DefaultInternationalPermitFee;

            View.DisplayPermitSummary(
                license.LicenseId,
                license.DriverId,
                DateTime.Today,
                DateTime.Today.AddYears(1),
                permitFee,
                _session.Username);

            bool isOrdinaryClass = license.LicenseClassId == (int)LicenseClassEnum.OrdinaryDrivingLicense;

            if (!license.IsActive)
            {
                View.SetEligibility(false, "License Inactive", "Only an active local driving licence can back an International Permit.", HeaderBadgeTone.Danger);
                return false;
            }
            else if (license.IsDetained)
            {
                View.SetEligibility(false, "License Detained", "Release the detained local licence before applying for an International Permit.", HeaderBadgeTone.Warning);
                return false;
            }
            else if (license.ExpirationDate.Date < DateTime.Today)
            {
                View.SetEligibility(false, "License Expired", "Renew the expired local licence before issuing an International Permit.", HeaderBadgeTone.Warning);
                return false;
            }
            else if (!isOrdinaryClass)
            {
                View.SetEligibility(
                    false,
                    "Incompatible Licence Class",
                    $"Class 3 (Ordinary Driving License) is required; loaded class is \"{license.ClassName}\".",
                    HeaderBadgeTone.Warning);
                return false;
            }
            else
            {
                View.SetEligibility(
                    true,
                    "Eligible for International Permit",
                    $"Local Class 3 Licence #{license.LicenseId} is active and qualified for international issuance.",
                    HeaderBadgeTone.Success);
                return true;
            }
        }

        protected override async Task OnSaveRequestedAsync(GetLicenseDetailResponse license)
        {
            ApiResponse<int> response = await RunSaveAsync(() =>
                LicensesService.IssueInternationalLicenseAsync(license.LicenseId));
            if (IsDisposed)
                return;

            if (response.IsNetworkError)
            {
                View.SetEligibility(true, "Connection Error", "Unable to reach the international licence endpoint.", HeaderBadgeTone.Danger);
                return;
            }

            if (!response.IsSuccess || response.Data <= 0)
            {
                View.SetEligibility(true, "Issuance Failed", response.GetErrorMessage("Unable to issue International Permit."), HeaderBadgeTone.Danger);
                return;
            }

            decimal permitFee = license.InternationalPermitApplicationFee > 0
                ? license.InternationalPermitApplicationFee
                : DefaultInternationalPermitFee;

            View.DisplayPermitSummary(
                license.LicenseId,
                license.DriverId,
                DateTime.Today,
                DateTime.Today.AddYears(1),
                permitFee,
                _session.Username,
                response.Data);

            View.SetEligibility(
                false,
                "International Permit Issued",
                $"International Driving Permit #{response.Data} issued successfully for Driver #{license.DriverId}.",
                HeaderBadgeTone.Success);
            View.ShowSuccess($"International Driving Permit #{response.Data} issued successfully!");
        }

        protected override void OnAfterReset()
        {
            View.DisplayPermitSummary(null, null, DateTime.Today, DateTime.Today.AddYears(1), null, _session.Username);
        }
    }
}
