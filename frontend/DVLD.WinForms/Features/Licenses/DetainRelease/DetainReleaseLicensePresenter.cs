#nullable enable
using DVLD.Contracts.Licenses;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Validation;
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
            IValidationService validation,
            AppSession session,
            INavigationService navigationService)
            : base(view, licensesService, validation, session, navigationService)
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
            decimal fineAmount = 0m;
            if (_isReleaseMode)
            {
                View.Errors.ClearErrors();
            }
            else
            {
                if (!TryValidate(Validation, new DetainLicenseData(View.FineAmountText, View.Notes), actionVerb: "detaining"))
                    return;

                FluentValidationExtensions.TryParseStrictNonNegativeDecimal(View.FineAmountText, out fineAmount);
            }

            if (_isReleaseMode)
            {
                await RunSubmitAsync(
                    () => LicensesService.ReleaseDetainedLicenseAsync(license.LicenseId, View.Notes),
                    response =>
                    {
                        if (response.IsSuccess && response.Data > 0)
                        {
                            CanSubmit = false;
                            decimal releaseFee = license.ReleaseDetainedApplicationFee > 0
                                ? license.ReleaseDetainedApplicationFee
                                : DefaultReleaseApplicationFee;

                            View.ConfigureReleaseMode(DateTime.Today, releaseFee, _session.Username, response.Data, license.FineFees);
                            View.SetEligibility(false, "Release License", "Detention Released", $"License #{license.LicenseId} has been released (Application #{response.Data}).", HeaderBadgeTone.Success);
                            View.ShowSuccess($"License #{license.LicenseId} released successfully.");
                        }
                        else
                        {
                            ApplyApiError(response.Error, "Unable to release detained license.", actionVerb: "releasing");
                        }
                    },
                    () => View.SetEligibility(true, "Release License", "Connection Error", "Unable to complete operation with the server.", HeaderBadgeTone.Danger));
            }
            else
            {
                await RunSubmitAsync(
                    () => LicensesService.DetainLicenseAsync(license.LicenseId, fineAmount, View.Notes),
                    response =>
                    {
                        if (response.IsSuccess && response.Data > 0)
                        {
                            CanSubmit = false;
                            View.ConfigureDetainMode(DateTime.Today, _session.Username, response.Data);
                            View.SetEligibility(false, "Detain License", "License Detained", $"License #{license.LicenseId} has been detained (Detain ID #{response.Data}).", HeaderBadgeTone.Warning);
                            View.ShowSuccess($"License #{license.LicenseId} detained successfully (Detain ID #{response.Data}).");
                        }
                        else
                        {
                            ApplyApiError(response.Error, "Unable to detain license.", actionVerb: "detaining");
                        }
                    },
                    () => View.SetEligibility(true, "Detain License", "Connection Error", "Unable to complete operation with the server.", HeaderBadgeTone.Danger));
            }
        }

        protected override void OnBeforeReset()
        {
            _isReleaseMode = false;
        }
    }
}
