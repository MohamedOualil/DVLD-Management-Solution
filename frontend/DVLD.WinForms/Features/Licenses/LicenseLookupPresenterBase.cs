#nullable enable
using DVLD.Contracts.Licenses;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Features.Licenses.LicenseDetails;
using DVLD.WinForms.Shared.Validation;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Licenses
{
    public abstract class LicenseLookupPresenterBase<TView> : BasePresenter<TView>
        where TView : class, ILicenseLookupView
    {
        protected readonly ILicensesService LicensesService;
        protected readonly IValidationService Validation;
        private int _searchVersion;

        protected LicenseLookupPresenterBase(
            TView view,
            ILicensesService licensesService,
            IValidationService validation,
            AppSession session,
            INavigationService navigationService)
            : base(view, session, navigationService)
        {
            LicensesService = licensesService;
            Validation = validation;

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

            try
            {
                var response = await LicensesService.GetLicenseDetailAsync(licenseId, ct);
                if (IsDisposed || ct.IsCancellationRequested || thisSearch != _searchVersion)
                    return;

                if (!response.IsSuccess || response.Data is null)
                {
                    View.ResetLicenseSelection();
                    OnLicenseNotFound(
                        licenseId,
                        response.Error.ToDisplayMessage($"No local driving license found with ID #{licenseId}."));
                    return;
                }

                CurrentLicense = response.Data;
                View.DisplayLicense(response.Data);
                OnLicenseLoaded(response.Data);
            }
            catch (OperationCanceledException ex) when (IsCallerCancellation(ex, ct))
            {
                // Superseded by newer search or disposed.
            }
            catch
            {
                if (!IsDisposed && thisSearch == _searchVersion)
                {
                    View.ResetLicenseSelection();
                    OnLicenseLookupFailed();
                }
            }
            finally
            {
                if (!IsDisposed && thisSearch == _searchVersion)
                    View.SetSearching(false);
            }
        }

        protected virtual void OnBeforeLicenseSearch() { }

        protected abstract void OnLicenseLoaded(GetLicenseDetailResponse license);

        protected abstract void OnLicenseNotFound(int licenseId, string message);

        protected abstract void OnLicenseLookupFailed();

        protected abstract Task OnSaveRequestedAsync(GetLicenseDetailResponse license);

        protected virtual void OnBeforeReset() { }

        protected virtual void OnAfterReset() { }

        protected virtual void OnLookupDisposing() { }

        protected async Task RunSubmitAsync<TResult>(
            Func<Task<ApiResponse<TResult>>> callAsync,
            Action<ApiResponse<TResult>> onResponse,
            Action onException)
        {
            IsSaving = true;
            View.SetSaving(true);
            try
            {
                ApiResponse<TResult> response = await callAsync();
                if (IsDisposed)
                    return;

                View.SetSaving(false);
                onResponse(response);
            }
            catch
            {
                if (!IsDisposed)
                {
                    View.SetSaving(false);
                    onException();
                }
            }
            finally
            {
                IsSaving = false;
                if (!IsDisposed)
                    View.SetSaving(false);
            }
        }

        private async void OnFindLicenseRequested(object? sender, string licenseIdText)
        {
            if (IsDisposed || IsSaving)
                return;

            View.ClearSearchError();
            if (!TryValidateMessage(Validation, new LicenseLookupSearchData(licenseIdText), out string errorMessage))
            {
                View.ShowSearchError(errorMessage);
                return;
            }

            int licenseId = int.Parse(licenseIdText.Trim());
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
