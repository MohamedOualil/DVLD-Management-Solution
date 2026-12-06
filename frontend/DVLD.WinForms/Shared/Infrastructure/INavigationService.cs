#nullable enable
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Controls;

namespace DVLD.WinForms.Shared.Infrastructure
{
    public sealed record ShellPageHeaderState(
        string? Title = null,
        string? Breadcrumb = null,
        string? BadgeText = null,
        HeaderBadgeTone BadgeTone = HeaderBadgeTone.Info);

    public interface INavigationService
    {
        void ShowForm<TPresenter, TView>(Action<TPresenter>? setup = null)
            where TPresenter : BasePresenter<TView>
            where TView : class;
        void ShowDialog<TForm>(Action<TForm>? setup = null) where TForm : Form;
        bool ShowDialog<TPresenter, TView>(Action<TPresenter>? setup = null)
            where TPresenter : BasePresenter<TView>
            where TView : class;

        void SetMainContentPanel(object panel);

        void NavigateTo<TPresenter, TView>(Action<TPresenter>? setup = null)
            where TPresenter : BasePresenter<TView>
            where TView : class;

        void NavigateTo<TPresenter, TView>(Func<TPresenter, Task> asyncSetup)
            where TPresenter : BasePresenter<TView>
            where TView : class;

        void ReplaceCurrent<TPresenter, TView>(Action<TPresenter>? setup = null)
            where TPresenter : BasePresenter<TView>
            where TView : class;

        void ReplaceCurrent<TPresenter, TView>(Func<TPresenter, Task> asyncSetup)
            where TPresenter : BasePresenter<TView>
            where TView : class;

        // --- History (Back / Next / Refresh) ---
        bool CanGoBack { get; }
        bool CanGoForward { get; }
        Type? CurrentPresenterType { get; }

        bool HasChanges { get; set; }

        /// <summary>Raised whenever the history changes, so the UI can enable/disable the buttons.</summary>
        event EventHandler? HistoryChanged;

        ShellPageHeaderState? CurrentPageHeader { get; }
        event EventHandler<ShellPageHeaderState?>? PageHeaderChanged;

        void SetPageHeader(
            string? title = null,
            string? breadcrumb = null,
            string? badgeText = null,
            HeaderBadgeTone badgeTone = HeaderBadgeTone.Info);
        void ClearPageHeader();

        void GoBack();
        void GoForward();
        void Refresh();
        void ClearHistory();
    }
}
