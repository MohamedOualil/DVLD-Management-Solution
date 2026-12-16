#nullable enable
using DVLD.WinForms.Shared.Controls;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace DVLD.WinForms.Shared.Helpers
{
    /// <summary>
    /// Reusable WinForms UI state coordinator that manages loading, saving,
    /// and load-failed locking across footers, pagination bars, and containers.
    /// </summary>
    public sealed class ScreenStateComponent
    {
        private readonly Control _host;
        private readonly List<Control> _loadingLocks = new();
        private readonly List<Control> _savingLocks = new();

        private PageActionFooterControl? _footer;
        private PaginationBarControl? _paginationBar;
        private string _loadingText = "Loading...";
        private string _savingText = "Saving...";
        private string? _loadingHint;
        private bool _allowCancelWhileLoading = true;
        private Func<bool>? _canEnablePrimary;
        private bool _useWaitCursor;
        private Action<bool>? _onLoadingChanged;
        private Action<bool>? _onSavingChanged;

        public ScreenStateComponent(Control host)
        {
            _host = host ?? throw new ArgumentNullException(nameof(host));
        }

        public bool IsLoading { get; private set; }
        public bool IsSaving { get; private set; }
        public bool IsBusy => IsLoading || IsSaving;

        public ScreenStateComponent UseFooter(
            PageActionFooterControl footer,
            string loadingText = "Loading...",
            string savingText = "Saving...",
            string? loadingHint = null,
            bool allowCancelWhileLoading = true,
            Func<bool>? canEnablePrimary = null)
        {
            _footer = footer ?? throw new ArgumentNullException(nameof(footer));
            _loadingText = string.IsNullOrWhiteSpace(loadingText) ? "Loading..." : loadingText;
            _savingText = string.IsNullOrWhiteSpace(savingText) ? "Saving..." : savingText;
            _loadingHint = loadingHint;
            _allowCancelWhileLoading = allowCancelWhileLoading;
            _canEnablePrimary = canEnablePrimary;
            return this;
        }

        public ScreenStateComponent UsePagination(PaginationBarControl paginationBar, bool useWaitCursor = true)
        {
            _paginationBar = paginationBar ?? throw new ArgumentNullException(nameof(paginationBar));
            _useWaitCursor = useWaitCursor;
            return this;
        }

        public ScreenStateComponent UseWaitCursor(bool enabled = true)
        {
            _useWaitCursor = enabled;
            return this;
        }

        public ScreenStateComponent LockWhileLoading(params Control[] controls)
        {
            AddControls(_loadingLocks, controls);
            return this;
        }

        public ScreenStateComponent LockWhileSaving(params Control[] controls)
        {
            AddControls(_savingLocks, controls);
            return this;
        }

        public ScreenStateComponent LockWhileBusy(params Control[] controls) =>
            LockWhileLoading(controls).LockWhileSaving(controls);

        public ScreenStateComponent OnLoadingChanged(Action<bool> handler)
        {
            _onLoadingChanged = handler ?? throw new ArgumentNullException(nameof(handler));
            return this;
        }

        public ScreenStateComponent OnSavingChanged(Action<bool> handler)
        {
            _onSavingChanged = handler ?? throw new ArgumentNullException(nameof(handler));
            return this;
        }

        public void SetLoading(bool isLoading)
        {
            if (_host.IsDisposed)
                return;

            IsLoading = isLoading;
            SetControlsEnabled(_loadingLocks, !isLoading);
            _paginationBar?.SetLoading(isLoading);

            if (_footer is not null)
            {
                _footer.SetBusy(isLoading, _loadingText);
                if (isLoading)
                {
                    if (_allowCancelWhileLoading)
                        _footer.SecondaryButtonEnabled = true;

                    if (!string.IsNullOrWhiteSpace(_loadingHint))
                        _footer.SetState(false, _loadingHint, isWarningOrError: false);
                }
                else if (_canEnablePrimary is not null)
                {
                    _footer.PrimaryButtonEnabled = _canEnablePrimary();
                }
                else if (!string.IsNullOrWhiteSpace(_loadingHint))
                {
                    _footer.PrimaryButtonEnabled = true;
                }
            }

            if (_useWaitCursor)
                _host.UseWaitCursor = isLoading;

            _onLoadingChanged?.Invoke(isLoading);
        }

        public void SetSaving(bool isSaving)
        {
            if (_host.IsDisposed)
                return;

            IsSaving = isSaving;
            SetControlsEnabled(_savingLocks, !isSaving);

            if (_footer is not null)
            {
                _footer.SetBusy(isSaving, _savingText);
                if (!isSaving && _canEnablePrimary is not null)
                    _footer.PrimaryButtonEnabled = _canEnablePrimary();
            }

            if (_useWaitCursor)
                _host.UseWaitCursor = isSaving;

            _onSavingChanged?.Invoke(isSaving);
        }

        public void SetLoadFailed()
        {
            if (_host.IsDisposed)
                return;

            IsLoading = false;
            IsSaving = false;

            if (_footer is not null)
            {
                _footer.SetBusy(false);
                _footer.PrimaryButtonEnabled = false;
                _footer.SecondaryButtonEnabled = true;
            }

            SetControlsEnabled(_loadingLocks, false);

            if (_useWaitCursor)
                _host.UseWaitCursor = false;
        }

        private static void AddControls(List<Control> target, Control[] controls)
        {
            if (controls is null)
                return;

            foreach (Control control in controls)
            {
                if (control is not null && !target.Contains(control))
                    target.Add(control);
            }
        }

        private static void SetControlsEnabled(List<Control> controls, bool enabled)
        {
            foreach (Control control in controls)
            {
                if (!control.IsDisposed)
                    control.Enabled = enabled;
            }
        }
    }
}
