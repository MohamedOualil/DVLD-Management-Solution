#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.Licenses;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Controls;
using System;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Licenses.ReplaceLicense
{
    public class ReplaceLicensePresenter : LicenseLookupPresenterBase<IReplaceLicenseView>
    {
        public ReplaceLicensePresenter(
            IReplaceLicenseView view,
            ILicensesService licensesService,
            IFormFeedback feedback,
            AppSession session,
            INavigationService navigationService)
            : base(view, licensesService, feedback, session, navigationService)
        {
            View.ReplacementTypeChanged += OnReplacementTypeChanged;

            View.ResetView();
            View.DisplayReplacementSummary(DateTime.Today, null, null, _session.Username);
        }

        private void DisplaySummary(GetLicenseDetailResponse license, int? replacementId = null)
        {
            decimal fee = View.SelectedReplacementType == ReplacmentTypeEnum.Lost
                ? license.LostReplacementFee
                : license.DamagedReplacementFee;

            View.DisplayReplacementSummary(DateTime.Today, license.LicenseId, fee, _session.Username,
                replacementId, license.DamagedReplacementFee, license.LostReplacementFee);
        }

        private void OnReplacementTypeChanged(object? sender, EventArgs e)
        {
            if (!IsDisposed && CurrentLicense is { } license)
                DisplaySummary(license);
        }

        protected override void ShowBlockingError(string title, string message)
        {
            View.SetEligibility(false, title, message, HeaderBadgeTone.Danger);
        }

        protected override bool OnLicenseLoaded(GetLicenseDetailResponse license)
        {
            DisplaySummary(license);

            if (!license.IsActive)
            {
                View.SetEligibility(false, "License Inactive", "Inactive licenses cannot be replaced.", HeaderBadgeTone.Danger);
                return false;
            }
            else if (license.IsDetained)
            {
                View.SetEligibility(false, "License Detained", "Release this detained licence before issuing a replacement.", HeaderBadgeTone.Warning);
                return false;
            }
            else if (license.ExpirationDate.Date < DateTime.Today)
            {
                View.SetEligibility(false, "License Expired", "Expired licenses must be renewed rather than replaced.", HeaderBadgeTone.Warning);
                return false;
            }
            else
            {
                View.SetEligibility(
                    true,
                    "Eligible for Replacement",
                    $"License #{license.LicenseId} is active and ready for replacement.",
                    HeaderBadgeTone.Success);
                return true;
            }
        }

        protected override async Task OnSaveRequestedAsync(GetLicenseDetailResponse license)
        {
            var response = await RunSaveAsync(() =>
                LicensesService.ReplaceLicenseAsync(
                    license.LicenseId,
                    View.SelectedReplacementType,
                    View.Notes));
            if (IsDisposed || response is null)
                return;

            if (!response.IsSuccess)
            {
                View.SetEligibility(true, "Replacement Not Completed", response.GetErrorMessage("Unable to issue replacement license."), HeaderBadgeTone.Danger);
                return;
            }

            DisplaySummary(license, response.Data);
            View.SetEligibility(
                false,
                "Replacement License Issued",
                $"New License #{response.Data} issued and old license #{license.LicenseId} deactivated.",
                HeaderBadgeTone.Success);
            View.ShowSuccess($"Replacement license issued! New License ID: #{response.Data}");
        }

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
