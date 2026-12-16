#nullable enable
using DVLD.Contracts.Licenses;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Helpers;
using System;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Licenses.DetainRelease
{
    public class DetainReleaseLicensePresenter : LicenseLookupPresenterBase<IDetainReleaseLicenseView>
    {
        private const decimal DefaultReleaseApplicationFee = 15.00m;

        public DetainReleaseLicensePresenter(
            IDetainReleaseLicenseView view,
            ILicensesService licensesService,
            IFormFeedback feedback,
            AppSession session,
            INavigationService navigationService)
            : base(view, licensesService, feedback, session, navigationService)
        {
            View.ResetView();
        }

        protected override void OnLicenseLookupError(string title, string message)
        {
            View.SetEligibility(false, "Detain License", title, message, HeaderBadgeTone.Danger);
        }

        protected override bool OnLicenseLoaded(GetLicenseDetailResponse license)
        {
            if (license.IsDetained)
            {
                decimal releaseFee = license.ReleaseDetainedApplicationFee > 0
                    ? license.ReleaseDetainedApplicationFee
                    : DefaultReleaseApplicationFee;

                View.ConfigureReleaseMode(DateTime.Today, releaseFee, _session.Username, fineFees: license.FineFees);

                string detainSummary = license.ActiveDetainId is > 0
                    ? $"Detain #{license.ActiveDetainId}" +
                      (license.DetainDate.HasValue ? $" on {license.DetainDate.Value:dd MMM yyyy}" : string.Empty) +
                      (license.FineFees.HasValue ? $" · Fine: {license.FineFees.Value:C2}" : string.Empty) +
                      $" · Total due: {((license.FineFees ?? 0m) + releaseFee):C2}."
                    : $"License #{license.LicenseId} is detained. Click Release License to lift the hold.";

                View.SetEligibility(
                    true,
                    "Release License",
                    "License Currently Detained",
                    detainSummary,
                    HeaderBadgeTone.Warning);
                return true;
            }
            else if (!license.IsActive)
            {
                View.ConfigureDetainMode(DateTime.Today, _session.Username);
                View.SetEligibility(
                    false,
                    "Detain License",
                    "License Inactive",
                    "Inactive licences cannot be placed into detention.",
                    HeaderBadgeTone.Danger);
                return false;
            }
            else
            {
                View.ConfigureDetainMode(DateTime.Today, _session.Username);
                View.SetEligibility(
                    true,
                    "Detain License",
                    "License Active & Clear",
                    "Enter a fine amount and optional notes, then click Detain License.",
                    HeaderBadgeTone.Success);
                return true;
            }
        }

        protected override async Task OnSaveRequestedAsync(GetLicenseDetailResponse license)
        {
            if (license.IsDetained)
            {
                View.Errors.ClearErrors();
                ApiResponse<int> releaseResponse = await RunSaveAsync(() =>
                    LicensesService.ReleaseDetainedLicenseAsync(license.LicenseId, View.Notes));
                if (IsDisposed)
                    return;

                if (releaseResponse.IsNetworkError)
                {
                    View.SetEligibility(true, "Release License", "Connection Error", "Unable to complete operation with the server.", HeaderBadgeTone.Danger);
                    return;
                }

                if (!releaseResponse.IsSuccess || releaseResponse.Data <= 0)
                {
                    Feedback.ShowApiError(releaseResponse, View.Errors, "Unable to release detained license.");
                    return;
                }

                decimal releaseFee = license.ReleaseDetainedApplicationFee > 0
                    ? license.ReleaseDetainedApplicationFee
                    : DefaultReleaseApplicationFee;

                View.ConfigureReleaseMode(DateTime.Today, releaseFee, _session.Username, releaseResponse.Data, license.FineFees);
                View.SetEligibility(false, "Release License", "Detention Released", $"License #{license.LicenseId} has been released (Application #{releaseResponse.Data}).", HeaderBadgeTone.Success);
                View.ShowSuccess($"License #{license.LicenseId} released successfully.");
                return;
            }

            var input = new DetainLicenseData(View.FineAmountText, View.Notes);
            if (!Feedback.Validate(input, View.Errors))
                return;

            DecimalInputParser.TryParseNonNegative(input.FineFees, out decimal fineAmount);
            ApiResponse<int> detainResponse = await RunSaveAsync(() =>
                LicensesService.DetainLicenseAsync(license.LicenseId, fineAmount, input.Notes));
            if (IsDisposed)
                return;

            if (detainResponse.IsNetworkError)
            {
                View.SetEligibility(true, "Detain License", "Connection Error", "Unable to complete operation with the server.", HeaderBadgeTone.Danger);
                return;
            }

            if (!detainResponse.IsSuccess || detainResponse.Data <= 0)
            {
                Feedback.ShowApiError(detainResponse, View.Errors, "Unable to detain license.");
                return;
            }

            View.ConfigureDetainMode(DateTime.Today, _session.Username, detainResponse.Data);
            View.SetEligibility(false, "Detain License", "License Detained", $"License #{license.LicenseId} has been detained (Detain ID #{detainResponse.Data}).", HeaderBadgeTone.Warning);
            View.ShowSuccess($"License #{license.LicenseId} detained successfully (Detain ID #{detainResponse.Data}).");
        }
    }
}
