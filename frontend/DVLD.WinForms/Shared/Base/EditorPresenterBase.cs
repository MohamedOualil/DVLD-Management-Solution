#nullable enable
using System;
using System.Threading.Tasks;

using DVLD.WinForms.Shared.Infrastructure;

namespace DVLD.WinForms.Shared.Base
{
    public abstract class EditorPresenterBase<TView> : BasePresenter<TView>
        where TView : class
    {
        protected EditorPresenterBase(
            TView view,
            AppSession session,
            INavigationService navigationService)
            : base(view, session, navigationService)
        {
        }

        protected bool IsLoading { get; set; }
        protected bool IsLoaded { get; set; } = true;
        protected bool IsSaving { get; set; }

        protected virtual bool ClearDirtyOnDispose => true;

        protected void SetDirty(bool isDirty)
        {
            if (!IsDisposed)
                _navigationService.HasChanges = isDirty;
        }

        protected async Task RunSavingAsync(
            Func<Task> saveAsync,
            Action<bool>? setSaving = null,
            bool alwaysResetSavingIndicator = true)
        {
            if (IsDisposed || IsSaving)
                return;

            IsSaving = true;
            setSaving?.Invoke(true);
            try
            {
                await saveAsync();
            }
            finally
            {
                IsSaving = false;
                if (!IsDisposed && alwaysResetSavingIndicator)
                    setSaving?.Invoke(false);
            }
        }

        public override void Dispose()
        {
            if (!IsDisposed && ClearDirtyOnDispose)
                _navigationService.HasChanges = false;

            base.Dispose();
        }
    }
}
