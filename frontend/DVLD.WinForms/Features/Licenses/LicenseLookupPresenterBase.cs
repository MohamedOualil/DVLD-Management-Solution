#nullable enable
using DVLD.Contracts.Licenses;
using DVLD.WinForms.Features.Licenses.LicenseDetails;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Infrastructure;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Licenses
{
    public abstract class LicenseLookupPresenterBase<TView> : BasePresenter<TView>
        where TView : class, ILicenseLookupView
    {
        protected readonly ILicensesService LicensesService;
        protected readonly IFormFeedback Feedback;
        private int _searchVersion;

        protected LicenseLookupPresenterBase(
            TView view,
            ILicensesService licensesService,
            IFormFeedback feedback,
            AppSession session,
            INavigationService navigationService)
            : base(view, session, navigationService)
        {
            LicensesService = licensesService;
            Feedback = feedback;

            View.FindLicenseRequested += OnFindLicenseRequested;
            View.ViewLicenseCardRequested += OnViewLicenseCardRequested;
            View.SaveRequested += OnSaveRequested;
            View.ResetRequested += OnResetRequested;
        }

        protected GetLicenseDetailResponse? CurrentLicense { get; private set; }
        protected bool CanSubmit { get; set; }
        protected bool IsSaving { get; private set; }

        public async Task LoadLicenseAsync(int licenseId)
        {
            if (IsDisposed || IsSaving || licenseId <= 0)
                return;

            CurrentLicense = null;
            CanSubmit = false;
            OnBeforeLicenseSearch();

            int thisSearch = ++_searchVersion;
            CancellationToken ct = ResetLoadToken();
            View.SetSearching(true);

            ApiResponse<GetLicenseDetailResponse> response = await LicensesService.GetLicenseDetailAsync(licenseId, ct);
            if (IsDisposed || response.IsCancelled || ct.IsCancellationRequested || thisSearch != _searchVersion)
                return;

            View.SetSearching(false);

            if (response.IsNetworkError)
            {
                View.ResetLicenseSelection();
                OnLicenseLookupFailed();
                return;
            }

            if (!response.IsSuccess || response.Data is null)
            {
                View.ResetLicenseSelection();
                OnLicenseNotFound(licenseId, response.GetErrorMessage($"No local driving license found with ID #{licenseId}."));
                return;
            }

            CurrentLicense = response.Data;
            View.DisplayLicense(response.Data);
            OnLicenseLoaded(response.Data);
        }

        protected virtual void OnBeforeLicenseSearch() { }

        protected abstract void OnLicenseLoaded(GetLicenseDetailResponse license);

        protected abstract void OnLicenseNotFound(int licenseId, string message);

        protected abstract void OnLicenseLookupFailed();

        protected abstract Task OnSaveRequestedAsync(GetLicenseDetailResponse license);

        protected virtual void OnBeforeReset() { }

        protected virtual void OnAfterReset() { }

        protected virtual void OnLookupDisposing() { }

        protected void SetSaving(bool isSaving)
        {
            IsSaving = isSaving;
            View.SetSaving(isSaving);
        }

        private async void OnFindLicenseRequested(object? sender, string licenseIdText)
        {
            if (IsDisposed || IsSaving)
                return;

            View.ClearSearchError();
            string normalizedIdText = licenseIdText ?? string.Empty;

            if (!Feedback.Validate(new LicenseLookupSearchData(normalizedIdText), out string errorMessage))
            {
                View.ShowSearchError(errorMessage);
                return;
            }

            if (int.TryParse(normalizedIdText.Trim(), out int licenseId))
                await LoadLicenseAsync(licenseId);
        }

        private async void OnSaveRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || IsSaving || !CanSubmit || CurrentLicense is not { } license)
                return;

            await OnSaveRequestedAsync(license);
        }

        private void OnViewLicenseCardRequested(object? sender, GetLicenseDetailResponse license)
        {
            if (!IsDisposed)
                _navigationService.ShowDialog<LicenseCardForm>(form => form.DisplayLicense(license));
        }

        private void OnResetRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || IsSaving)
                return;

            ++_searchVersion;
            CancelAndDisposeLoadToken();
            CurrentLicense = null;
            CanSubmit = false;
            OnBeforeReset();
            View.ResetView();
            OnAfterReset();
        }

        protected sealed override void OnDisposing()
        {
            ++_searchVersion;
            View.FindLicenseRequested -= OnFindLicenseRequested;
            View.ViewLicenseCardRequested -= OnViewLicenseCardRequested;
            View.SaveRequested -= OnSaveRequested;
            View.ResetRequested -= OnResetRequested;
            OnLookupDisposing();
        }
    }
}
