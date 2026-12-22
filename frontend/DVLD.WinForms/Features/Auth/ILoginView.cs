#nullable enable
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using System;

namespace DVLD.WinForms.Features.Auth
{
    public interface ILoginView : IValidatableView
    {
        string Username { get; set; }
        string Password { get; set; }
        bool RememberMe { get; set; }
        void SetLoading(bool isLoading);
        void HideView();
        void ShowView();
        void CloseView();

        event EventHandler<EventArgs>? LoginRequested;
        event EventHandler? LoadRequested;
    }
}
