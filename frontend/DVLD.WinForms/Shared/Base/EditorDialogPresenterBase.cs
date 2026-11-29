#nullable enable
using System;
using System.Threading.Tasks;
using DVLD.WinForms.Shared.Infrastructure;

namespace DVLD.WinForms.Shared.Base
{
    public abstract class EditorDialogPresenterBase<TView> : EditorPresenterBase<TView>
        where TView : class, IEditorDialogView
    {
        protected EditorDialogPresenterBase(
            TView view,
            AppSession session,
            INavigationService navigationService)
            : base(view, session, navigationService)
        {
            View.LoadRequested += OnLoadRequested;
            View.SaveRequested += OnSaveRequested;
            View.CancelRequested += OnCancelRequested;
        }

        protected override bool ClearDirtyOnDispose => false;

        protected virtual string LoadUnexpectedErrorMessage => "Unable to load record details for editing.";
        protected virtual string SaveUnexpectedErrorMessage => "An unexpected error occurred while saving.";

        protected virtual Task OnLoadRequestedAsync() => Task.CompletedTask;

        protected abstract Task OnSaveRequestedAsync();

        protected virtual void OnEditorDisposing() { }

        protected Task RunSaveAsync(
            Func<Task<ApiResponse>> callAsync,
            string savingMessage,
            string fallbackError,
            string networkError,
            Action? onSuccess = null,
            string actionVerb = "saving") =>
            RunSaveCoreAsync(
                callAsync,
                response => response.IsSuccess,
                _ => onSuccess?.Invoke(),
                savingMessage,
                fallbackError,
                networkError,
                actionVerb);

        protected Task RunSaveAsync<TResult>(
            Func<Task<ApiResponse<TResult>>> callAsync,
            string savingMessage,
            string fallbackError,
            string networkError,
            Action? onSuccess = null,
            string actionVerb = "saving") =>
            RunSaveCoreAsync(
                callAsync,
                response => response.IsSuccess,
                _ => onSuccess?.Invoke(),
                savingMessage,
                fallbackError,
                networkError,
                actionVerb);

        protected Task RunSaveAsync<TResult>(
            Func<Task<ApiResponse<TResult>>> callAsync,
            Func<TResult, bool> isValidResult,
            Action<TResult> onSuccess,
            string savingMessage,
            string fallbackError,
            string networkError,
            string actionVerb = "saving") =>
            RunSaveCoreAsync(
                callAsync,
                response => response.IsSuccess && response.Data is not null && isValidResult(response.Data),
                response => onSuccess(response.Data!),
                savingMessage,
                fallbackError,
                networkError,
                actionVerb);

        private async Task RunSaveCoreAsync<TResponse>(
            Func<Task<TResponse>> callAsync,
            Func<TResponse, bool> isSuccess,
            Action<TResponse> onSuccess,
            string savingMessage,
            string fallbackError,
            string networkError,
            string actionVerb)
            where TResponse : ApiResponse
        {
            IsSaving = true;
            bool savedSuccessfully = false;
            View.SetSaving(true);
            View.Errors.ShowFeedback(savingMessage, isError: false);

            try
            {
                TResponse response = await callAsync();
                if (IsDisposed)
                    return;

                if (isSuccess(response))
                {
                    onSuccess(response);
                    savedSuccessfully = true;
                    View.CloseWithSuccess();
                }
                else
                {
                    ApplyApiError(response.Error, fallbackError, actionVerb: actionVerb);
                }
            }
            catch
            {
                if (!IsDisposed)
                {
                    View.Errors.ShowGlobalError(networkError);
                    View.Errors.ShowFeedback(networkError, isError: true);
                }
            }
            finally
            {
                IsSaving = false;
                if (!IsDisposed && !savedSuccessfully)
                    View.SetSaving(false);
            }
        }

        private async void OnLoadRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || IsLoaded || IsLoading)
                return;

            try
            {
                await OnLoadRequestedAsync();
            }
            catch
            {
                if (!IsDisposed)
                    View.SetLoadFailed(LoadUnexpectedErrorMessage);
            }
        }

        private async void OnSaveRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || IsSaving || IsLoading || !IsLoaded)
                return;

            try
            {
                await OnSaveRequestedAsync();
            }
            catch
            {
                if (!IsDisposed)
                    View.Errors.ShowGlobalError(SaveUnexpectedErrorMessage);
            }
        }

        private void OnCancelRequested(object? sender, EventArgs e)
        {
            if (IsDisposed || IsSaving)
                return;

            View.CloseWithCancel();
        }

        protected sealed override void OnDisposing()
        {
            View.LoadRequested -= OnLoadRequested;
            View.SaveRequested -= OnSaveRequested;
            View.CancelRequested -= OnCancelRequested;
            OnEditorDisposing();
        }
    }
}
