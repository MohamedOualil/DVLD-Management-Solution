#nullable enable
using System;

namespace DVLD.WinForms.Shared.Base
{
    public interface IEditorDialogView : IValidatableView
    {
        event EventHandler? LoadRequested;
        event EventHandler? SaveRequested;
        event EventHandler? CancelRequested;

        void SetLoading(bool isLoading);
        void SetLoadFailed(string message);
        void SetSaving(bool isSaving);
        void CloseWithSuccess();
        void CloseWithCancel();
    }
}
