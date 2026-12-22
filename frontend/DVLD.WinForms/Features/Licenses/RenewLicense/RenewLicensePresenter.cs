#nullable enable
using DVLD.Contracts.Licenses;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Controls;
using System;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Licenses.RenewLicense
{
    public class RenewLicensePresenter : LicenseLookupPresenterBase<IRenewLicenseView>
    {
        public RenewLicensePresenter(
            IRenewLicenseView view,
            ILicensesService licensesService,
            IFormFeedback feedback,
            AppSession session,
            INavigationService navigationService)
            : base(view, licensesService, feedback, session, navigationService)
        {
            View.ResetView();
            View.DisplayRenewalSummary(DateTime.Today, null, null, null, _session.Username);
        }

        protected override void ShowBlockingError(string title, string message)
        {
            View.SetEligibility(false, title, message, HeaderBadgeTone.Danger);
        }

        protected override bool OnLicenseLoaded(GetLicenseDetailResponse license)
        {
            var today = DateTime.Today;
            View.DisplayRenewalSummary(
                today,
                license.DefaultValidityYears > 0 ? today.AddYears(license.DefaultValidityYears) : null,
                license.RenewalApplicationFee, license.ClassLicenseFee, _session.Username);

            if (!license.IsActive)
            {
                View.SetEligibility(false, "License Inactive", "Only active licences can be renewed.", HeaderBadgeTone.Danger);
                return false;
            }
            else if (license.IsDetained)
            {
                View.SetEligibility(false, "License Detained", "Release this detained licence before attempting a renewal.", HeaderBadgeTone.Warning);
                return false;
            }
            else if (license.ExpirationDate.Date >= DateTime.Today)
            {
                View.SetEligibility(
                    false,
                    "Not Expired Yet",
                    $"License #{license.LicenseId} is still valid until {license.ExpirationDate:dd MMM yyyy}.",
                    HeaderBadgeTone.Warning);
                return false;
            }
            else
            {
                View.SetEligibility(
                    true,
                    "Eligible for Renewal",
                    $"License #{license.LicenseId} expired on {license.ExpirationDate:dd MMM yyyy} and is cleared for renewal.",
                    HeaderBadgeTone.Success);
                return true;
            }
        }

        protected override async Task OnSaveRequestedAsync(GetLicenseDetailResponse license)
        {
            var response = await RunSaveAsync(() =>
                LicensesService.RenewLicenseAsync(license.LicenseId, View.Notes));
            if (IsDisposed || response is null)
                return;

            if (!response.IsSuccess)
            {
                View.SetEligibility(true, "Renewal Not Completed", response.GetErrorMessage("Unable to renew license with the server."), HeaderBadgeTone.Danger);
                return;
            }

            var ct = ResetLoadToken();
            View.SetEligibility(false, "License Issued",
                $"License #{response.Data} issued. Loading saved dates…", HeaderBadgeTone.Success);
            View.ShowSuccess($"License renewed successfully! New License ID: #{response.Data}");

            var details = await LicensesService.GetLicenseDetailAsync(response.Data, ct);
            if (IsDisposed || ct.IsCancellationRequested)
                return;

            var renewed = details.IsSuccess && details.Data?.LicenseId == response.Data
                ? details.Data : null;
            View.DisplayRenewalSummary(
                renewed?.IssueDate, renewed?.ExpirationDate,
                license.RenewalApplicationFee, license.ClassLicenseFee, _session.Username, response.Data);

            View.SetEligibility(false, "License Renewed Successfully", $"New License #{response.Data} has been issued and old license #{license.LicenseId} deactivated." +
                (renewed is null ? " Check license history for the issued dates." : string.Empty), HeaderBadgeTone.Success);
        }

        protected override void OnAfterReset()
        {
            View.DisplayRenewalSummary(DateTime.Today, null, null, null, _session.Username);
        }
    }
}
