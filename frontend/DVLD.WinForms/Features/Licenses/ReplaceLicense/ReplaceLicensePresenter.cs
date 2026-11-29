#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.Licenses;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Validation;
using System;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Licenses.ReplaceLicense
{
    public class ReplaceLicensePresenter : LicenseLookupPresenterBase<IReplaceLicenseView>
    {
        private const decimal DefaultDamagedReplacementFee = 5.00m;
        private const decimal DefaultLostReplacementFee = 10.00m;

        public ReplaceLicensePresenter(
            IReplaceLicenseView view,
            ILicensesService licensesService,
            IValidationService validation,
            AppSession session,
            INavigationService navigationService)
            : base(view, licensesService, validation, session, navigationService)
        {
            View.ReplacementTypeChanged += OnReplacementTypeChanged;

            View.ResetView();
            View.DisplayReplacementSummary(DateTime.Today, null, null, _session.Username);
        }

        private decimal? DamagedFee() =>
            CurrentLicense is null
                ? null
                : (CurrentLicense.DamagedReplacementFee > 0 ? CurrentLicense.DamagedReplacementFee : DefaultDamagedReplacementFee);

        private decimal? LostFee() =>
            CurrentLicense is null
                ? null
                : (CurrentLicense.LostReplacementFee > 0 ? CurrentLicense.LostReplacementFee : DefaultLostReplacementFee);

        private decimal? CurrentFee() => View.SelectedReplacementType == ReplacmentTypeEnum.Lost
            ? LostFee()
            : DamagedFee();

        private void OnReplacementTypeChanged(object? sender, EventArgs e)
        {
            if (!IsDisposed)
                View.DisplayReplacementSummary(
                    DateTime.Today,
                    CurrentLicense?.LicenseId,
                    CurrentFee(),
                    _session.Username,
                    damagedFee: DamagedFee(),
                    lostFee: LostFee());
        }

        protected override void OnLicenseNotFound(int licenseId, string message)
        {
            View.DisplayReplacementSummary(DateTime.Today, null, null, _session.Username);
            View.SetEligibility(false, "License Not Found", message, HeaderBadgeTone.Danger);
        }

        protected override void OnLicenseLookupFailed()
        {
            View.DisplayReplacementSummary(DateTime.Today, null, null, _session.Username);
            View.SetEligibility(false, "Connection Error", "Unable to retrieve license details. Check your API connection.", HeaderBadgeTone.Danger);
        }

        protected override void OnLicenseLoaded(GetLicenseDetailResponse license)
        {
            View.DisplayReplacementSummary(
                DateTime.Today,
                license.LicenseId,
                CurrentFee(),
                _session.Username,
                damagedFee: DamagedFee(),
                lostFee: LostFee());

            if (!license.IsActive)
            {
                View.SetEligibility(false, "License Inactive", "Inactive licenses cannot be replaced.", HeaderBadgeTone.Danger);
            }
            else if (license.IsDetained)
            {
                View.SetEligibility(false, "License Detained", "Release this detained licence before issuing a replacement.", HeaderBadgeTone.Warning);
            }
            else if (license.ExpirationDate.Date < DateTime.Today)
            {
                View.SetEligibility(false, "License Expired", "Expired licenses must be renewed rather than replaced.", HeaderBadgeTone.Warning);
            }
            else
            {
                CanSubmit = true;
                View.SetEligibility(
                    true,
                    "Eligible for Replacement",
                    $"License #{license.LicenseId} is active and ready for replacement.",
                    HeaderBadgeTone.Success);
            }
        }

        protected override Task OnSaveRequestedAsync(GetLicenseDetailResponse license) =>
            RunSubmitAsync(
                () => LicensesService.ReplaceLicenseAsync(
                    license.LicenseId,
                    View.SelectedReplacementType,
                    View.Notes),
                response =>
                {
                    if (response.IsSuccess && response.Data > 0)
                    {
                        CanSubmit = false;
                        View.DisplayReplacementSummary(
                            DateTime.Today,
                            license.LicenseId,
                            CurrentFee(),
                            _session.Username,
                            response.Data,
                            DamagedFee(),
                            LostFee());
                        View.SetEligibility(
                            false,
                            "Replacement License Issued",
                            $"New License #{response.Data} issued and old license #{license.LicenseId} deactivated.",
                            HeaderBadgeTone.Success);
                        View.ShowSuccess($"Replacement license issued! New License ID: #{response.Data}");
                    }
                    else
                    {
                        View.SetEligibility(true, "Replacement Not Completed", response.Error.ToDisplayMessage("Unable to issue replacement license."), HeaderBadgeTone.Danger);
                    }
                },
                () => View.SetEligibility(true, "Replacement Error", "Unable to reach the replacement endpoint. Please try again.", HeaderBadgeTone.Danger));

        protected override void OnAfterReset()
        {
            View.DisplayReplacementSummary(DateTime.Today, null, null, _session.Username);
        }

        protected override void OnLookupDisposing()
        {
            View.ReplacementTypeChanged -= OnReplacementTypeChanged;
        }
    }
}
