#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.Licenses;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Validation;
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
            IValidationService validation,
            AppSession session,
            INavigationService navigationService)
            : base(view, licensesService, validation, session, navigationService)
        {
            View.ResetView();
            View.DisplayPermitSummary(null, null, DateTime.Today, DateTime.Today.AddYears(1), null, _session.Username);
        }

        protected override void OnLicenseNotFound(int licenseId, string message)
        {
            View.DisplayPermitSummary(null, null, DateTime.Today, DateTime.Today.AddYears(1), null, _session.Username);
            View.SetEligibility(false, "License Not Found", message, HeaderBadgeTone.Danger);
        }

        protected override void OnLicenseLookupFailed()
        {
            View.DisplayPermitSummary(null, null, DateTime.Today, DateTime.Today.AddYears(1), null, _session.Username);
            View.SetEligibility(false, "Connection Error", "Unable to verify local licence details.", HeaderBadgeTone.Danger);
        }

        protected override void OnLicenseLoaded(GetLicenseDetailResponse license)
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
            }
            else if (license.IsDetained)
            {
                View.SetEligibility(false, "License Detained", "Release the detained local licence before applying for an International Permit.", HeaderBadgeTone.Warning);
            }
            else if (license.ExpirationDate.Date < DateTime.Today)
            {
                View.SetEligibility(false, "License Expired", "Renew the expired local licence before issuing an International Permit.", HeaderBadgeTone.Warning);
            }
            else if (!isOrdinaryClass)
            {
                View.SetEligibility(
                    false,
                    "Incompatible Licence Class",
                    $"Class 3 (Ordinary Driving License) is required; loaded class is \"{license.ClassName}\".",
                    HeaderBadgeTone.Warning);
            }
            else
            {
                CanSubmit = true;
                View.SetEligibility(
                    true,
                    "Eligible for International Permit",
                    $"Local Class 3 Licence #{license.LicenseId} is active and qualified for international issuance.",
                    HeaderBadgeTone.Success);
            }
        }

        protected override Task OnSaveRequestedAsync(GetLicenseDetailResponse license) =>
            RunSubmitAsync(
                () => LicensesService.IssueInternationalLicenseAsync(license.LicenseId),
                response =>
                {
                    if (response.IsSuccess && response.Data > 0)
                    {
                        CanSubmit = false;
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
                    else
                    {
                        View.SetEligibility(true, "Issuance Failed", response.Error.ToDisplayMessage("Unable to issue International Permit."), HeaderBadgeTone.Danger);
                    }
                },
                () => View.SetEligibility(true, "Connection Error", "Unable to reach the international licence endpoint.", HeaderBadgeTone.Danger));

        protected override void OnAfterReset()
        {
            View.DisplayPermitSummary(null, null, DateTime.Today, DateTime.Today.AddYears(1), null, _session.Username);
        }
    }
}
