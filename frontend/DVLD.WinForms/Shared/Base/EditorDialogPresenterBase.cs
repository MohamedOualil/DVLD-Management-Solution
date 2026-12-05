#nullable enable
using DVLD.WinForms.Shared.Infrastructure;
using System;
using System.Threading.Tasks;

namespace DVLD.WinForms.Shared.Base
{
    public abstract class EditorDialogPresenterBase<TView> : BasePresenter<TView>
        where TView : class, IEditorDialogView
    {
        protected IFormFeedback Feedback { get; }

        protected EditorDialogPresenterBase(
            TView view,
            IFormFeedback feedback,
            AppSession session,
            INavigationService navigationService)
            : base(view, session, navigationService)
        {
            Feedback = feedback ?? throw new ArgumentNullException(nameof(feedback));
            View.LoadRequested += OnLoadRequested;
            View.SaveRequested += OnSaveRequested;
            View.CancelRequested += OnCancelRequested;
        }

        protected bool IsLoading { get; set; }
        protected bool IsLoaded { get; set; } = true;
        protected bool IsSaving { get; set; }

        protected virtual string LoadUnexpectedErrorMessage => "Unable to load record details for editing.";
        protected virtual string SaveUnexpectedErrorMessage => "An unexpected error occurred while saving.";

        protected virtual Task OnLoadRequestedAsync() => Task.CompletedTask;

        protected abstract Task OnSaveRequestedAsync();

        protected virtual void OnEditorDisposing() { }

        protected void SetSaving(bool isSaving)
        {
            IsSaving = isSaving;
            View.SetSaving(isSaving);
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
