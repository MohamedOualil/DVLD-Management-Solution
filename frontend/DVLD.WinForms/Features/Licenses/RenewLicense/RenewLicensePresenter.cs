#nullable enable
using DVLD.Contracts.Licenses;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Validation;
using System;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Licenses.RenewLicense
{
    public class RenewLicensePresenter : LicenseLookupPresenterBase<IRenewLicenseView>
    {
        private const decimal DefaultRenewalApplicationFee = 7.00m;
        private const decimal DefaultLicenseFee = 20.00m;

        public RenewLicensePresenter(
            IRenewLicenseView view,
            ILicensesService licensesService,
            IValidationService validation,
            AppSession session,
            INavigationService navigationService)
            : base(view, licensesService, validation, session, navigationService)
        {
            View.ResetView();
            View.DisplayRenewalSummary(DateTime.Today, null, null, null, _session.Username);
        }

        protected override void OnLicenseNotFound(int licenseId, string message)
        {
            View.DisplayRenewalSummary(DateTime.Today, null, null, null, _session.Username);
            View.SetEligibility(false, "License Not Found", message, HeaderBadgeTone.Danger);
        }

        protected override void OnLicenseLookupFailed()
        {
            View.DisplayRenewalSummary(DateTime.Today, null, null, null, _session.Username);
            View.SetEligibility(false, "Connection Error", "Unable to retrieve license details. Check your API connection.", HeaderBadgeTone.Danger);
        }

        protected override void OnLicenseLoaded(GetLicenseDetailResponse license)
        {
            int validityYears = Math.Max(1, license.DefaultValidityYears);
            decimal renewalFee = license.RenewalApplicationFee > 0 ? license.RenewalApplicationFee : DefaultRenewalApplicationFee;
            decimal classFee = license.ClassLicenseFee >= 0 ? license.ClassLicenseFee : DefaultLicenseFee;

            View.DisplayRenewalSummary(
                DateTime.Today,
                DateTime.Today.AddYears(validityYears),
                renewalFee,
                classFee,
                _session.Username);

            if (!license.IsActive)
            {
                View.SetEligibility(false, "License Inactive", "Only active licences can be renewed.", HeaderBadgeTone.Danger);
            }
            else if (license.IsDetained)
            {
                View.SetEligibility(false, "License Detained", "Release this detained licence before attempting a renewal.", HeaderBadgeTone.Warning);
            }
            else if (license.ExpirationDate.Date >= DateTime.Today)
            {
                View.SetEligibility(
                    false,
                    "Not Expired Yet",
                    $"License #{license.LicenseId} is still valid until {license.ExpirationDate:dd MMM yyyy}.",
                    HeaderBadgeTone.Warning);
            }
            else
            {
                CanSubmit = true;
                View.SetEligibility(
                    true,
                    "Eligible for Renewal",
                    $"License #{license.LicenseId} expired on {license.ExpirationDate:dd MMM yyyy} and is cleared for renewal.",
                    HeaderBadgeTone.Success);
            }
        }

        protected override Task OnSaveRequestedAsync(GetLicenseDetailResponse license) =>
            RunSubmitAsync(
                () => LicensesService.RenewLicenseAsync(license.LicenseId, View.Notes),
                response =>
                {
                    if (response.IsSuccess && response.Data > 0)
                    {
                        CanSubmit = false;
                        int validityYears = Math.Max(1, license.DefaultValidityYears);
                        decimal renewalFee = license.RenewalApplicationFee > 0 ? license.RenewalApplicationFee : DefaultRenewalApplicationFee;
                        decimal classFee = license.ClassLicenseFee >= 0 ? license.ClassLicenseFee : DefaultLicenseFee;

                        View.DisplayRenewalSummary(
                            DateTime.Today,
                            DateTime.Today.AddYears(validityYears),
                            renewalFee,
                            classFee,
                            _session.Username,
                            response.Data);

                        View.SetEligibility(false, "License Renewed Successfully", $"New License #{response.Data} has been issued and old license #{license.LicenseId} deactivated.", HeaderBadgeTone.Success);
                        View.ShowSuccess($"License renewed successfully! New License ID: #{response.Data}");
                    }
                    else
                    {
                        View.SetEligibility(true, "Renewal Not Completed", response.Error.ToDisplayMessage("Unable to renew license with the server."), HeaderBadgeTone.Danger);
                    }
                },
                () => View.SetEligibility(true, "Renewal Error", "Unable to reach the renewal endpoint. Please try again.", HeaderBadgeTone.Danger));

        protected override void OnAfterReset()
        {
            View.DisplayRenewalSummary(DateTime.Today, null, null, null, _session.Username);
        }
    }
}
