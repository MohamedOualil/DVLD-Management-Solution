#nullable enable
using DVLD.WinForms.Shared.Dialogs;
using DVLD.WinForms.Shared.Notifications;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Controls;

namespace DVLD.WinForms.Shared.Infrastructure
{
    public class NavigationService(IServiceProvider serviceProvider) : INavigationService
    {
        private readonly IServiceProvider _serviceProvider = serviceProvider;
        private Form? _form;

        private Control? _mainContentPanel;

        // This holds the memory for the CURRENT page. 
        // When we switch pages, we destroy this scope to free up RAM!
        private IServiceScope? _currentPageScope;

        // ------------------------------------------------------------------
        //  Navigation history
        // ------------------------------------------------------------------
        private sealed record NavigationEntry(Type PresenterType, Action Show);

        private readonly Stack<NavigationEntry> _backStack = new();
        private readonly Stack<NavigationEntry> _forwardStack = new();
        private NavigationEntry? _current;

        public bool CanGoBack => _backStack.Count > 0;
        public bool CanGoForward => _forwardStack.Count > 0;
        public Type? CurrentPresenterType => _current?.PresenterType;

        public bool HasChanges { get; set; }
        public ShellPageHeaderState? CurrentPageHeader { get; private set; }

        public event EventHandler? HistoryChanged;
        public event EventHandler<ShellPageHeaderState?>? PageHeaderChanged;

        public void SetPageHeader(
            string? title = null,
            string? breadcrumb = null,
            string? badgeText = null,
            HeaderBadgeTone badgeTone = HeaderBadgeTone.Info)
        {
            CurrentPageHeader = new ShellPageHeaderState(title, breadcrumb, badgeText, badgeTone);
            PageHeaderChanged?.Invoke(this, CurrentPageHeader);
        }

        public void ClearPageHeader()
        {
            CurrentPageHeader = null;
            PageHeaderChanged?.Invoke(this, null);
        }

        /// <summary>
        /// Prompts the user if there are unsaved changes before navigating away.
        /// Returns true if navigation can proceed; false if canceled.
        /// </summary>
        private bool CanNavigateAway()
        {
            if (!HasChanges)
                return true;

            var owner = _mainContentPanel?.FindForm() ?? _form;
            bool discard = ConfirmDialog.Confirm(
                owner,
                "Unsaved Changes",
                "You have unsaved changes on this page. Leaving now will discard your edits.",
                confirmText: "Discard Changes",
                cancelText: "Keep Editing",
                tone: ConfirmDialogTone.Warning);

            if (discard)
            {
                HasChanges = false;
                return true;
            }

            return false;
        }

        public void NavigateTo<TPresenter, TView>(Action<TPresenter>? setup = null)
            where TPresenter : BasePresenter<TView>
            where TView : class
        {
            NavigateCore<TPresenter, TView>(setup, asyncSetup: null, hasExplicitSetup: setup != null, replaceCurrent: false);
        }

        public void NavigateTo<TPresenter, TView>(Func<TPresenter, Task> asyncSetup)
            where TPresenter : BasePresenter<TView>
            where TView : class
        {
            ArgumentNullException.ThrowIfNull(asyncSetup);
            NavigateCore<TPresenter, TView>(setup: null, asyncSetup: asyncSetup, hasExplicitSetup: true, replaceCurrent: false);
        }

        public void ReplaceCurrent<TPresenter, TView>(Action<TPresenter>? setup = null)
            where TPresenter : BasePresenter<TView>
            where TView : class
        {
            NavigateCore<TPresenter, TView>(setup, asyncSetup: null, hasExplicitSetup: setup != null, replaceCurrent: true);
        }

        public void ReplaceCurrent<TPresenter, TView>(Func<TPresenter, Task> asyncSetup)
            where TPresenter : BasePresenter<TView>
            where TView : class
        {
            ArgumentNullException.ThrowIfNull(asyncSetup);
            NavigateCore<TPresenter, TView>(setup: null, asyncSetup: asyncSetup, hasExplicitSetup: true, replaceCurrent: true);
        }

        private void NavigateCore<TPresenter, TView>(
            Action<TPresenter>? setup,
            Func<TPresenter, Task>? asyncSetup,
            bool hasExplicitSetup,
            bool replaceCurrent)
            where TPresenter : BasePresenter<TView>
            where TView : class
        {
            // 1. If already on this exact parameterless page, ignore duplicate clicks
            if (!replaceCurrent && !hasExplicitSetup && _current != null && _current.PresenterType == typeof(TPresenter))
            {
                return;
            }

            // 2. Check for unsaved changes before leaving the current page
            if (!CanNavigateAway())
            {
                return;
            }

            var entry = new NavigationEntry(
                typeof(TPresenter),
                () => ShowPage<TPresenter, TView>(setup, asyncSetup));

            // Show first: if building the page throws, history stays untouched.
            entry.Show();

            // 3. Push current page onto Back stack unless replacing current
            if (!replaceCurrent && _current != null)
            {
                if (hasExplicitSetup || _current.PresenterType != entry.PresenterType)
                {
                    if (hasExplicitSetup || _backStack.Count == 0 || _backStack.Peek().PresenterType != _current.PresenterType)
                    {
                        _backStack.Push(_current);
                    }
                }
            }

            _current = entry;
            _forwardStack.Clear();

            OnHistoryChanged();
        }

        public void GoBack()
        {
            if (!CanGoBack || _current == null) return;
            if (!CanNavigateAway()) return;

            var target = _backStack.Peek();
            target.Show();

            _backStack.Pop();
            _forwardStack.Push(_current);
            _current = target;

            OnHistoryChanged();
        }

        public void GoForward()
        {
            if (!CanGoForward || _current == null) return;
            if (!CanNavigateAway()) return;

            var target = _forwardStack.Peek();
            target.Show();

            _forwardStack.Pop();
            _backStack.Push(_current);
            _current = target;

            OnHistoryChanged();
        }

        public void Refresh()
        {
            if (!CanNavigateAway()) return;

            _current?.Show();
            OnHistoryChanged();
        }

        public void ClearHistory()
        {
            _backStack.Clear();
            _forwardStack.Clear();
            _current = null;
            CurrentPageHeader = null;
            OnHistoryChanged();
        }

        private void OnHistoryChanged() => HistoryChanged?.Invoke(this, EventArgs.Empty);

        /// <summary>Builds and displays a page. Does NOT touch the history.</summary>
        private void ShowPage<TPresenter, TView>(
            Action<TPresenter>? setup,
            Func<TPresenter, Task>? asyncSetup)
            where TPresenter : BasePresenter<TView>
            where TView : class
        {
            if (_mainContentPanel == null)
            {
                throw new InvalidOperationException("Main content panel is not set. Call SetMainContentPanel first.");
            }

            // Build new scope & presenter BEFORE tearing down the active page
            IServiceScope? newScope = _serviceProvider.CreateScope();
            ShellPageHeaderState? previousHeader = CurrentPageHeader;
            TPresenter presenter;
            Control control;
            try
            {
                CurrentPageHeader = null;
                presenter = newScope.ServiceProvider.GetRequiredService<TPresenter>();
                if (presenter.ViewInstance is not Control resolvedControl)
                {
                    throw new InvalidOperationException("The View must be a WinForms Control.");
                }

                control = resolvedControl;
                control.Dock = DockStyle.Fill;
                setup?.Invoke(presenter);
            }
            catch
            {
                CurrentPageHeader = previousHeader;
                newScope.Dispose();
                throw;
            }

            var oldControls = _mainContentPanel.Controls.Cast<Control>().ToArray();
            var oldScope = _currentPageScope;
            _currentPageScope = newScope;

            _mainContentPanel.SuspendLayout();
            try
            {
                _mainContentPanel.Controls.Clear();

                // Dispose old presenter/scope first (unsubscribes events & cancels in-flight CTS),
                // then ensure any remaining controls are disposed.
                oldScope?.Dispose();
                foreach (Control oldControl in oldControls)
                {
                    if (!oldControl.IsDisposed)
                        oldControl.Dispose();
                }

                _mainContentPanel.Controls.Add(control);
                HasChanges = false;
            }
            finally
            {
                _mainContentPanel.ResumeLayout(true);
            }

            if (asyncSetup is not null)
            {
                _ = RunNavigationInitAsync(presenter, control, asyncSetup);
            }
        }

        private static async Task RunNavigationInitAsync<TPresenter>(
            TPresenter presenter,
            Control control,
            Func<TPresenter, Task> asyncSetup)
        {
            try
            {
                await asyncSetup(presenter);
            }
            catch (OperationCanceledException)
            {
                // Expected when navigating away mid-load
            }
            catch (ObjectDisposedException)
            {
                // Expected when page was disposed mid-load
            }
            catch (Exception ex)
            {
                if (!control.IsDisposed && control.FindForm() is { IsDisposed: false } form)
                {
                    Notifier.ShowError(
                        form,
                        string.IsNullOrWhiteSpace(ex.Message) ? "Unable to initialize the requested view." : ex.Message);
                }
            }
        }

        public void SetMainContentPanel(object panel)
        {
            if (panel is not Control controlPanel)
                throw new ArgumentException("The main content panel must be a WinForms Control.", nameof(panel));

            _mainContentPanel = controlPanel;
            ClearHistory();
        }

        public void ShowDialog<TForm>(Action<TForm>? setup = null) where TForm : Form
        {
            using var scope = _serviceProvider.CreateScope();
            var form = scope.ServiceProvider.GetRequiredService<TForm>();

            setup?.Invoke(form);

            var owner = _mainContentPanel?.FindForm() ?? _form;
            if (owner is { IsDisposed: false, Visible: true })
                form.ShowDialog(owner);
            else
                form.ShowDialog();
        }

        public bool ShowDialog<TPresenter, TView>(Action<TPresenter>? setup = null)
            where TPresenter : BasePresenter<TView>
            where TView : class
        {
            using var scope = _serviceProvider.CreateScope();
            using var presenter = scope.ServiceProvider.GetRequiredService<TPresenter>();

            setup?.Invoke(presenter);

            if (presenter.ViewInstance is not Form form)
                throw new InvalidOperationException("The View must be a WinForms Form.");

            var owner = _mainContentPanel?.FindForm() ?? _form;
            DialogResult result = owner is { IsDisposed: false, Visible: true }
                ? form.ShowDialog(owner)
                : form.ShowDialog();

            return result == DialogResult.OK;
        }

        public void ShowForm<TPresenter, TView>(Action<TPresenter>? setup = null)
            where TPresenter : BasePresenter<TView>
            where TView : class
        {
            using var scope = _serviceProvider.CreateScope();
            using var presenter = scope.ServiceProvider.GetRequiredService<TPresenter>();

            setup?.Invoke(presenter);

            if (presenter.ViewInstance is not Form form)
                throw new InvalidOperationException("The View must be a WinForms Form.");

            Form? previousForm = _form;
            _form = form;
            try
            {
                form.ShowDialog();
            }
            finally
            {
                _form = previousForm;
            }
        }
    }
}
