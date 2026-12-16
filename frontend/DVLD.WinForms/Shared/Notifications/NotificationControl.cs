#nullable enable
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD.WinForms.Shared.Notifications
{
    /// <summary>
    /// Modern notification card built with Visual Studio Toolbox controls so you can
    /// inspect and customize its design in the WinForms Designer.
    /// Shows in the top-right corner and hides itself after 3 seconds.
    /// </summary>
    public partial class NotificationControl : UserControl
    {
        private bool _hasShown;

        public NotificationControl()
        {
            InitializeComponent();
            DoubleBuffered = true;

            // Hide when any part of the notification card or close button is clicked.
            btnClose.Click += (_, _) => HideNotification();
            cardPanel.Click += (_, _) => HideNotification();
            iconBadge.Click += (_, _) => HideNotification();
            lblIcon.Click += (_, _) => HideNotification();
            lblTitle.Click += (_, _) => HideNotification();
            lblMessage.Click += (_, _) => HideNotification();

            // Automatically hide the card when the 3-second designer timer ticks.
            hideTimer.Tick += (_, _) => HideNotification();

            // Keep visible inside Visual Studio Designer, but start hidden at runtime if placed on a Form.
            Load += (_, _) =>
            {
                if (!DesignMode && !_hasShown)
                    Hide();
            };
        }

        [Category("Appearance")]
        [DefaultValue("Success")]
        public string TitleText
        {
            get => lblTitle.Text;
            set => lblTitle.Text = string.IsNullOrWhiteSpace(value) ? "Success" : value;
        }

        [Category("Appearance")]
        [DefaultValue("Your changes have been saved successfully.")]
        public string MessageText
        {
            get => lblMessage.Text;
            set => lblMessage.Text = value ?? string.Empty;
        }

        /// <summary>
        /// Applies the notification colours, icon, title, and message, resizes to fit the text,
        /// brings the card to the front, and restarts the 3-second hide timer.
        /// </summary>
        public void ShowMessage(
            string message,
            string title,
            Color accentColor,
            Color cardFillColor,
            Color borderColor,
            Color titleColor,
            string iconSymbol)
        {
            _hasShown = true;
            hideTimer.Stop();

            // Update card colours, accent bar, icon badge, title, and body message.
            cardPanel.FillColor = cardFillColor;
            cardPanel.BorderColor = borderColor;
            accentBar.FillColor = accentColor;
            iconBadge.FillColor = accentColor;
            lblIcon.Text = iconSymbol;
            lblTitle.Text = title;
            lblTitle.ForeColor = titleColor;
            lblMessage.Text = message.Trim();

            // Resize the card height cleanly so wrapped messages never get clipped.
            int messageWidth = Math.Max(120, lblMessage.Width);
            int measuredHeight = TextRenderer.MeasureText(
                lblMessage.Text,
                lblMessage.Font,
                new Size(messageWidth, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;

            Height = Math.Clamp(measuredHeight + 48, 78, 160);

            Show();
            BringToFront();
            hideTimer.Start();
        }

        private void HideNotification()
        {
            hideTimer.Stop();
            Hide();
        }
    }
}
