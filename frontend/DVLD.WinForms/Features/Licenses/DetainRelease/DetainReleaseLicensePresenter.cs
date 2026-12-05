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

        private bool _isReleaseMode;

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

        protected override void OnBeforeLicenseSearch()
        {
            _isReleaseMode = false;
        }

        protected override void OnLicenseNotFound(int licenseId, string message)
        {
            View.SetEligibility(false, "Detain License", "License Not Found", message, HeaderBadgeTone.Danger);
        }

        protected override void OnLicenseLookupFailed()
        {
            View.SetEligibility(false, "Detain License", "Connection Error", "Unable to retrieve license details.", HeaderBadgeTone.Danger);
        }

        protected override void OnLicenseLoaded(GetLicenseDetailResponse license)
        {
            if (license.IsDetained)
            {
                _isReleaseMode = true;
                CanSubmit = true;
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
            }
            else
            {
                _isReleaseMode = false;
                CanSubmit = true;
                View.ConfigureDetainMode(DateTime.Today, _session.Username);
                View.SetEligibility(
                    true,
                    "Detain License",
                    "License Active & Clear",
                    "Enter a fine amount and optional notes, then click Detain License.",
                    HeaderBadgeTone.Success);
            }
        }

        protected override async Task OnSaveRequestedAsync(GetLicenseDetailResponse license)
        {
            if (_isReleaseMode)
            {
                View.Errors.ClearErrors();
                SetSaving(true);
                ApiResponse<int> releaseResponse = await LicensesService.ReleaseDetainedLicenseAsync(license.LicenseId, View.Notes);
                if (IsDisposed)
                    return;

                SetSaving(false);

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

                CanSubmit = false;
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
            SetSaving(true);
            ApiResponse<int> detainResponse = await LicensesService.DetainLicenseAsync(license.LicenseId, fineAmount, input.Notes);
            if (IsDisposed)
                return;

            SetSaving(false);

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

            CanSubmit = false;
            View.ConfigureDetainMode(DateTime.Today, _session.Username, detainResponse.Data);
            View.SetEligibility(false, "Detain License", "License Detained", $"License #{license.LicenseId} has been detained (Detain ID #{detainResponse.Data}).", HeaderBadgeTone.Warning);
            View.ShowSuccess($"License #{license.LicenseId} detained successfully (Detain ID #{detainResponse.Data}).");
        }

        protected override void OnBeforeReset()
        {
            _isReleaseMode = false;
        }
    }
}
