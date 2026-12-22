#nullable enable
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD.WinForms.Shared.Notifications
{
    public partial class NotificationControl : UserControl
    {
        private bool _hasShown;

        public NotificationControl()
        {
            InitializeComponent();
            DoubleBuffered = true;

            btnClose.Click += (_, _) => HideNotification();
            cardPanel.Click += (_, _) => HideNotification();
            iconBadge.Click += (_, _) => HideNotification();
            lblIcon.Click += (_, _) => HideNotification();
            lblTitle.Click += (_, _) => HideNotification();
            lblMessage.Click += (_, _) => HideNotification();

            hideTimer.Tick += (_, _) => HideNotification();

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

            cardPanel.FillColor = cardFillColor;
            cardPanel.BorderColor = borderColor;
            accentBar.FillColor = accentColor;
            iconBadge.FillColor = accentColor;
            lblIcon.Text = iconSymbol;
            lblTitle.Text = title;
            lblTitle.ForeColor = titleColor;
            lblMessage.Text = message.Trim();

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
