#nullable enable
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Notifications;
using DVLD.WinForms.Shared.Validation;
using System;
using System.Windows.Forms;

namespace DVLD.WinForms.Shared.Helpers
{
    public interface IGlobalErrorSink
    {
        bool IsVisible { get; }
        void Show(string message);
        void Clear();
    }

    public interface IFeedbackSink
    {
        bool IsBusy { get; }
        bool AutoUpdatesRemainingErrors { get; }
        void ShowFeedback(string message, bool isError);
        void OnGlobalErrorShown(string message);
        void ShowRemainingErrors(int remainingCount, string actionVerb);
        void RestoreDefault();
        void Clear(bool isExplicitClear);
    }

    public sealed class PanelGlobalErrorSink : IGlobalErrorSink
    {
        private readonly Control _panel;
        private readonly Label _messageLabel;
        private readonly ToolTip? _toolTip;
        private bool _hasError;

        public PanelGlobalErrorSink(Control panel, Label messageLabel, ToolTip? toolTip = null)
        {
            _panel = panel ?? throw new ArgumentNullException(nameof(panel));
            _messageLabel = messageLabel ?? throw new ArgumentNullException(nameof(messageLabel));
            _toolTip = toolTip;
        }

        public bool IsVisible => _hasError && _panel.Visible;

        public void Show(string message)
        {
            _hasError = true;
            _messageLabel.Text = message;
            _toolTip?.SetToolTip(_messageLabel, message);
            _panel.Visible = true;
        }

        public void Clear()
        {
            _hasError = false;
            _messageLabel.Text = string.Empty;
            _toolTip?.SetToolTip(_messageLabel, null);
            _panel.Visible = false;
        }
    }

    public sealed class StatusBannerGlobalErrorSink : IGlobalErrorSink
    {
        private readonly StatusBannerControl _banner;
        private readonly string _errorTitle;
        private readonly bool _hideOnClear;
        private bool _hasError;

        public StatusBannerGlobalErrorSink(StatusBannerControl banner, string errorTitle, bool hideOnClear = false)
        {
            _banner = banner ?? throw new ArgumentNullException(nameof(banner));
            ArgumentException.ThrowIfNullOrWhiteSpace(errorTitle);

            _errorTitle = errorTitle;
            _hideOnClear = hideOnClear;
        }

        public bool IsVisible => _hasError && (!_hideOnClear || _banner.Visible);

        public void Show(string message)
        {
            _hasError = true;
            _banner.SetBanner(_errorTitle, message, HeaderBadgeTone.Danger);
            if (_hideOnClear)
            {
                _banner.AccessibleName = $"{_errorTitle}. {message}";
                _banner.Visible = true;
            }
        }

        public void Clear()
        {
            _hasError = false;
            if (_hideOnClear)
                _banner.Visible = false;
        }
    }

    public sealed class ToastGlobalErrorSink : IGlobalErrorSink
    {
        private readonly Control _host;
        private bool _hasError;

        public ToastGlobalErrorSink(Control host)
        {
            _host = host ?? throw new ArgumentNullException(nameof(host));
        }

        public bool IsVisible => _hasError;

        public void Show(string message)
        {
            _hasError = true;
            Notifier.ShowError(_host.FindForm() ?? _host, message);
        }

        public void Clear()
        {
            _hasError = false;
        }
    }

    public sealed class CallbackGlobalErrorSink : IGlobalErrorSink
    {
        private readonly Action<string> _show;
        private readonly Action? _clear;
        private bool _hasError;

        public CallbackGlobalErrorSink(Action<string> show, Action? clear = null)
        {
            _show = show ?? throw new ArgumentNullException(nameof(show));
            _clear = clear;
        }

        public bool IsVisible => _hasError;

        public void Show(string message)
        {
            _hasError = true;
            _show(message);
        }

        public void Clear()
        {
            _hasError = false;
            _clear?.Invoke();
        }
    }

    public sealed class PageActionFooterSink : IFeedbackSink
    {
        private readonly PageActionFooterControl _footer;
        private readonly Func<string>? _defaultHintProvider;
        private readonly Func<bool>? _canSubmitProvider;
        private readonly Func<bool>? _isBusyProvider;
        private readonly bool _resetOnClear;

        public PageActionFooterSink(
            PageActionFooterControl footer,
            Func<string>? defaultHintProvider = null,
            Func<bool>? canSubmitProvider = null,
            Func<bool>? isBusyProvider = null,
            bool resetOnClear = false)
        {
            _footer = footer ?? throw new ArgumentNullException(nameof(footer));
            _defaultHintProvider = defaultHintProvider;
            _canSubmitProvider = canSubmitProvider;
            _isBusyProvider = isBusyProvider;
            _resetOnClear = resetOnClear;
        }

        public bool IsBusy => _isBusyProvider?.Invoke() == true || _footer.IsBusy;

        public bool AutoUpdatesRemainingErrors => _defaultHintProvider is not null;

        public void ShowFeedback(string message, bool isError)
        {
            if (_isBusyProvider?.Invoke() == true)
                return;

            _footer.SetState(_canSubmitProvider?.Invoke() ?? true, message, isWarningOrError: isError);
        }

        public void OnGlobalErrorShown(string message) { }

        public void ShowRemainingErrors(int remainingCount, string actionVerb)
        {
            _footer.SetState(
                _canSubmitProvider?.Invoke() ?? true,
                FormErrorSet.FormatRemainingMessage(remainingCount, actionVerb),
                isWarningOrError: true);
        }

        public void RestoreDefault()
        {
            if (_defaultHintProvider is not null)
                _footer.SetState(_canSubmitProvider?.Invoke() ?? true, _defaultHintProvider(), isWarningOrError: false);
        }

        public void Clear(bool isExplicitClear)
        {
            if (isExplicitClear && _resetOnClear && _defaultHintProvider is not null && _isBusyProvider?.Invoke() != true)
                RestoreDefault();
        }
    }

    public sealed class FeedbackLabelSink : IFeedbackSink
    {
        private readonly Label _label;
        private readonly Action<string, bool>? _onFeedbackShown;
        private readonly Action? _onAllErrorsCleared;

        public FeedbackLabelSink(
            Label label,
            Action<string, bool>? onFeedbackShown = null,
            Action? onAllErrorsCleared = null)
        {
            _label = label ?? throw new ArgumentNullException(nameof(label));
            _onFeedbackShown = onFeedbackShown;
            _onAllErrorsCleared = onAllErrorsCleared;
        }

        public bool IsBusy => false;

        public bool AutoUpdatesRemainingErrors => true;

        public void ShowFeedback(string message, bool isError)
        {
            if (isError)
            {
                _label.ForeColor = UITheme.DangerText;
                _label.Text = message;
            }
            else
            {
                _label.Text = string.Empty;
            }

            _onFeedbackShown?.Invoke(message, isError);
        }

        public void OnGlobalErrorShown(string message)
        {
            _label.ForeColor = UITheme.DangerText;
            _label.Text = message;
        }

        public void ShowRemainingErrors(int remainingCount, string actionVerb)
        {
            _label.ForeColor = UITheme.DangerText;
            _label.Text = FormErrorSet.FormatRemainingMessage(remainingCount, actionVerb);
        }

        public void RestoreDefault()
        {
            _label.Text = string.Empty;
            _onAllErrorsCleared?.Invoke();
        }

        public void Clear(bool isExplicitClear)
        {
            _label.Text = string.Empty;
        }
    }
}
