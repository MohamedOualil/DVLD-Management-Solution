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
        private bool _canSubmit;
        private bool _isSaving;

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

        public async Task LoadLicenseAsync(int licenseId)
        {
            if (IsDisposed || _isSaving || licenseId <= 0)
                return;

            CurrentLicense = null;
            _canSubmit = false;
            CancellationToken ct = ResetLoadToken();
            View.SetSearching(true);

            ApiResponse<GetLicenseDetailResponse> response;
            try
            {
                response = await LicensesService.GetLicenseDetailAsync(licenseId, ct);
            }
            finally
            {
                // A newer search or reset owns the loading state once this token is cancelled.
                if (!IsDisposed && !ct.IsCancellationRequested)
                    View.SetSearching(false);
            }

            if (IsDisposed || ct.IsCancellationRequested || response.IsCancelled)
                return;

            if (!response.IsSuccess || response.Data is null)
            {
                View.ResetLicenseSelection();
                OnAfterReset();
                if (response.IsNetworkError)
                    ShowBlockingError("Connection Error", "Unable to retrieve license details. Check your API connection.");
                else if (response.IsNotFound)
                    ShowBlockingError("License Not Found", response.GetErrorMessage($"No local driving license found with ID #{licenseId}."));
                else
                    ShowBlockingError("License Lookup Failed", response.GetErrorMessage("Unable to retrieve license details."));
                return;
            }

            CurrentLicense = response.Data;
            View.DisplayLicense(response.Data);
            _canSubmit = OnLicenseLoaded(response.Data);
        }

        protected abstract bool OnLicenseLoaded(GetLicenseDetailResponse license);

        protected abstract void ShowBlockingError(string title, string message);

        protected abstract Task OnSaveRequestedAsync(GetLicenseDetailResponse license);

        protected virtual void OnAfterReset() { }

        protected virtual void OnLookupDisposing() { }

        // A null result means this presenter has already handled the outcome.
        protected async Task<ApiResponse<int>?> RunSaveAsync(Func<Task<ApiResponse<int>>> save)
        {
            _isSaving = true;
            ApiResponse<int> response;
            try
            {
                View.SetSaving(true);
                response = await save();
            }
            finally
            {
                _isSaving = false;
                if (!IsDisposed)
                    View.SetSaving(false);
            }

            if (IsDisposed)
                return null;

            if (response.IsUncertain || response.IsCancelled || (response.IsSuccess && response.Data <= 0))
            {
                _canSubmit = false;
                ShowBlockingError("Save Not Confirmed",
                    "The operation may have succeeded. Check the license history or detention record before trying again.");
                return null;
            }

            if (response.IsNotFound || response.Error?.Status == 409)
            {
                _canSubmit = false;
                ShowBlockingError("Reload License",
                    response.GetErrorMessage("The license could not be updated.") + " Find the license again to refresh its status.");
                return null;
            }

            if (response.IsSuccess)
                _canSubmit = false;

            return response;
        }

        private async void OnFindLicenseRequested(object? sender, string licenseIdText)
        {
            if (IsDisposed || _isSaving)
                return;

            View.ClearSearchError();
            string normalizedIdText = licenseIdText ?? string.Empty;

            if (!Feedback.Validate(new LicenseLookupSearchData(normalizedIdText), out string errorMessage))
            {
                ResetLookup();
                View.ShowSearchError(errorMessage);
                return;
            }

            if (int.TryParse(normalizedIdText.Trim(), out int licenseId))
                await LoadLicenseAsync(licenseId);
        }

        private async void OnSaveRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || _isSaving || !_canSubmit || CurrentLicense is not { } license)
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
            if (IsDisposed || _isSaving)
                return;

            ResetLookup();
        }

        private void ResetLookup()
        {
            CancelAndDisposeLoadToken();
            View.SetSearching(false);
            CurrentLicense = null;
            _canSubmit = false;
            View.ResetView();
            OnAfterReset();
        }

        protected sealed override void OnDisposing()
        {
            View.FindLicenseRequested -= OnFindLicenseRequested;
            View.ViewLicenseCardRequested -= OnViewLicenseCardRequested;
            View.SaveRequested -= OnSaveRequested;
            View.ResetRequested -= OnResetRequested;
            OnLookupDisposing();
        }
    }
}
