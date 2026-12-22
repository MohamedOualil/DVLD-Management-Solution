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
        public InternationalPermitPresenter(
            IInternationalPermitView view,
            ILicensesService licensesService,
            IFormFeedback feedback,
            AppSession session,
            INavigationService navigationService)
            : base(view, licensesService, feedback, session, navigationService)
        {
            View.ResetView();
            View.DisplayPermitSummary(null, null, null, null, null, _session.Username);
        }

        protected override void ShowBlockingError(string title, string message)
        {
            View.SetEligibility(false, title, message, HeaderBadgeTone.Danger);
        }

        protected override bool OnLicenseLoaded(GetLicenseDetailResponse license)
        {
            var today = DateTime.Today;
            var oneYear = today.AddYears(1);
            View.DisplayPermitSummary(
                license.LicenseId, license.DriverId, today,
                license.ExpirationDate.Date < oneYear ? license.ExpirationDate.Date : oneYear,
                license.InternationalPermitApplicationFee, _session.Username);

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
            var response = await RunSaveAsync(() =>
                LicensesService.IssueInternationalLicenseAsync(license.LicenseId));
            if (IsDisposed || response is null)
                return;

            if (!response.IsSuccess)
            {
                View.SetEligibility(true, "Issuance Failed", response.GetErrorMessage("Unable to issue International Permit."), HeaderBadgeTone.Danger);
                return;
            }

            var ct = ResetLoadToken();
            View.SetEligibility(false, "Permit Issued",
                $"Permit #{response.Data} issued. Loading saved dates…", HeaderBadgeTone.Success);
            View.ShowSuccess($"International Driving Permit #{response.Data} issued successfully!");

            var details = await LicensesService.GetInternationalLicenseAsync(response.Data, ct);
            if (IsDisposed || ct.IsCancellationRequested)
                return;

            var permit = details.IsSuccess && details.Data?.InternationalLicenseId == response.Data
                ? details.Data : null;
            View.DisplayPermitSummary(
                license.LicenseId, license.DriverId, permit?.IssueDate, permit?.ExpirationDate,
                license.InternationalPermitApplicationFee, _session.Username, response.Data);

            View.SetEligibility(
                false,
                "International Permit Issued",
                $"International Driving Permit #{response.Data} issued successfully for Driver #{license.DriverId}." +
                (permit is null ? " Check license history for the issued dates." : string.Empty),
                HeaderBadgeTone.Success);
        }

        protected override void OnAfterReset()
        {
            View.DisplayPermitSummary(null, null, null, null, null, _session.Username);
        }
    }
}
