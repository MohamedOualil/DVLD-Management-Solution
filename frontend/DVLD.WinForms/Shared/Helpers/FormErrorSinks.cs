#nullable enable
using DVLD.WinForms.Shared.Controls;
using System;
using System.Windows.Forms;

namespace DVLD.WinForms.Shared.Helpers
{
    public interface IGlobalErrorSink
    {
        void Show(string message);
        void Clear();
    }

    public sealed class PanelGlobalErrorSink : IGlobalErrorSink
    {
        private readonly Control _panel;
        private readonly Label _messageLabel;
        private readonly ToolTip? _toolTip;

        public PanelGlobalErrorSink(Control panel, Label messageLabel, ToolTip? toolTip = null)
        {
            _panel = panel ?? throw new ArgumentNullException(nameof(panel));
            _messageLabel = messageLabel ?? throw new ArgumentNullException(nameof(messageLabel));
            _toolTip = toolTip;
        }

        public void Show(string message)
        {
            _messageLabel.Text = message;
            _toolTip?.SetToolTip(_messageLabel, message);
            _panel.Visible = true;
        }

        public void Clear()
        {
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

        public StatusBannerGlobalErrorSink(StatusBannerControl banner, string errorTitle, bool hideOnClear = false)
        {
            _banner = banner ?? throw new ArgumentNullException(nameof(banner));
            ArgumentException.ThrowIfNullOrWhiteSpace(errorTitle);

            _errorTitle = errorTitle;
            _hideOnClear = hideOnClear;
        }

        public void Show(string message)
        {
            _banner.SetBanner(_errorTitle, message, HeaderBadgeTone.Danger);
            if (_hideOnClear)
            {
                _banner.AccessibleName = $"{_errorTitle}. {message}";
                _banner.Visible = true;
            }
        }

        public void Clear()
        {
            if (_hideOnClear)
                _banner.Visible = false;
        }
    }
}
