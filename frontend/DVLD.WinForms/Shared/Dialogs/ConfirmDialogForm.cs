#nullable enable
using DVLD.WinForms.Shared.Helpers;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace DVLD.WinForms.Shared.Dialogs
{
    public partial class ConfirmDialogForm : Form
    {
        private const int DialogWidth = 480;
        private const int ContentLeft = 84;
        private const int RightMargin = 28;
        private const int TitleRightMargin = 60;
        private const int FooterButtonMargin = 24;
        private const int WmNclButtonDown = 0x00A1;
        private const int HtCaption = 0x0002;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        private bool _focusConfirm = true;

        public ConfirmDialogForm()
        {
            InitializeComponent();
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);

            btnConfirm.TextFormatNoPrefix = true;
            btnCancel.TextFormatNoPrefix = true;

            btnConfirm.Click += (_, _) =>
            {
                DialogResult = DialogResult.OK;
                Close();
            };

            btnCancel.Click += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };

            closeControlBox.Click += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
            };

            ModalDialogShellHelper.Attach(
                this,
                borderRadius: 13f,
                onEscape: () =>
                {
                    DialogResult = DialogResult.Cancel;
                    Close();
                },
                topAccentBar,
                bodyPanel,
                footerPanel,
                footerDivider);

            AttachDragSurface(topAccentBar);
            AttachDragSurface(iconBadge);
            AttachDragSurface(lblIcon);
            AttachDragSurface(lblToneTag);
            AttachDragSurface(lblTitle);
            AttachDragSurface(detailBadgePanel);
            AttachDragSurface(lblDetailBadge);
            AttachDragSurface(lblMessage);
            AttachDragSurface(footerPanel);
            AttachDragSurface(lblFooterHint);
        }

        public ConfirmDialogForm(
            string title,
            string message,
            string confirmText,
            string? cancelText,
            ConfirmDialogTone tone,
            string? detailBadge,
            bool isAlertOnly) : this()
        {
            Configure(title, message, confirmText, cancelText, tone, detailBadge, isAlertOnly);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (_focusConfirm)
                btnConfirm.Focus();
            else
                btnCancel.Focus();
        }

        private void Configure(
            string title,
            string message,
            string confirmText,
            string? cancelText,
            ConfirmDialogTone tone,
            string? detailBadge,
            bool isAlertOnly)
        {
            DialogPalette palette = ResolvePalette(tone, isAlertOnly);

            topAccentBar.BackColor = palette.Accent;
            iconBadge.FillColor = palette.BadgeFill;
            iconBadge.BorderColor = palette.BadgeBorder;
            lblIcon.ForeColor = palette.BadgeInk;
            lblIcon.Text = palette.Glyph;

            lblToneTag.ForeColor = palette.BadgeInk;
            lblToneTag.Text = palette.Eyebrow;

            Text = title;
            lblTitle.Text = title;

            int titleWidth = DialogWidth - ContentLeft - TitleRightMargin;
            Size measuredTitle = TextRenderer.MeasureText(
                title,
                lblTitle.Font,
                new Size(titleWidth, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            int titleHeight = Math.Clamp(measuredTitle.Height + 2, 24, 56);
            lblTitle.Size = new Size(titleWidth, titleHeight);

            int contentWidth = DialogWidth - ContentLeft - RightMargin;
            int messageTop;

            if (!string.IsNullOrWhiteSpace(detailBadge))
            {
                string trimmed = detailBadge.Trim();
                string badgeText = trimmed.StartsWith("●", StringComparison.Ordinal) ? trimmed : $"● {trimmed}";

                detailBadgePanel.FillColor = palette.DetailFill;
                detailBadgePanel.BorderColor = palette.DetailBorder;
                lblDetailBadge.ForeColor = palette.DetailInk;
                lblDetailBadge.Text = badgeText;

                Size measuredBadge = TextRenderer.MeasureText(
                    badgeText,
                    lblDetailBadge.Font,
                    new Size(contentWidth - 20, 26),
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
                int badgeWidth = Math.Clamp(measuredBadge.Width + 24, 84, contentWidth);

                detailBadgePanel.Location = new Point(ContentLeft, lblTitle.Bottom + 8);
                detailBadgePanel.Size = new Size(badgeWidth, 26);
                detailBadgePanel.Visible = true;
                messageTop = detailBadgePanel.Bottom + 10;
            }
            else
            {
                detailBadgePanel.Visible = false;
                messageTop = lblTitle.Bottom + 8;
            }

            lblMessage.Text = message;
            Size measuredMessage = TextRenderer.MeasureText(
                message,
                lblMessage.Font,
                new Size(contentWidth, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            int messageHeight = Math.Max(22, measuredMessage.Height + 6);
            lblMessage.Location = new Point(ContentLeft, messageTop);
            lblMessage.Size = new Size(contentWidth, messageHeight);

            int totalHeight = Math.Max(204, topAccentBar.Height + lblMessage.Bottom + 24 + footerPanel.Height);
            ClientSize = new Size(DialogWidth, totalHeight);

            btnConfirm.FillColor = palette.PrimaryFill;
            btnConfirm.BorderColor = palette.PrimaryFill;
            btnConfirm.HoverState.FillColor = palette.PrimaryHover;
            btnConfirm.HoverState.BorderColor = palette.PrimaryHover;
            btnConfirm.Text = confirmText;

            int confirmWidth = MeasureButtonWidth(confirmText, 104, 184);
            int btnY = (footerPanel.Height - btnConfirm.Height) / 2;
            btnConfirm.Size = new Size(confirmWidth, btnConfirm.Height);
            btnConfirm.Location = new Point(DialogWidth - FooterButtonMargin - confirmWidth, btnY);

            btnCancel.Visible = !isAlertOnly;
            if (!isAlertOnly)
            {
                string resolvedCancel = string.IsNullOrWhiteSpace(cancelText) ? "Cancel" : cancelText;
                btnCancel.Text = resolvedCancel;
                int cancelWidth = MeasureButtonWidth(resolvedCancel, 92, 152);
                btnCancel.Size = new Size(cancelWidth, btnCancel.Height);
                btnCancel.Location = new Point(btnConfirm.Left - 10 - cancelWidth, btnY);
            }

            lblFooterHint.Text = isAlertOnly ? "Press Esc to close" : "Press Esc to cancel";
            int buttonsLeft = isAlertOnly ? btnConfirm.Left : btnCancel.Left;
            lblFooterHint.Visible = buttonsLeft >= lblFooterHint.Right + 12;

            bool safeAction = isAlertOnly || tone == ConfirmDialogTone.Info;
            _focusConfirm = safeAction;
            AcceptButton = safeAction ? btnConfirm : null;
            CancelButton = isAlertOnly ? null : btnCancel;
        }

        private int MeasureButtonWidth(string text, int minWidth, int maxWidth)
        {
            Size measured = TextRenderer.MeasureText(
                text,
                btnConfirm.Font,
                new Size(maxWidth, btnConfirm.Height),
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            return Math.Clamp(measured.Width + 32, minWidth, maxWidth);
        }

        private void AttachDragSurface(Control control)
        {
            control.MouseDown += (_, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    ReleaseCapture();
                    SendMessage(Handle, WmNclButtonDown, (IntPtr)HtCaption, IntPtr.Zero);
                }
            };
        }

        private static DialogPalette ResolvePalette(ConfirmDialogTone tone, bool isAlertOnly) => tone switch
        {
            ConfirmDialogTone.Danger => new DialogPalette(
                Accent: Color.FromArgb(239, 68, 68),
                BadgeFill: Color.FromArgb(254, 242, 242),
                BadgeBorder: Color.FromArgb(254, 202, 202),
                BadgeInk: Color.FromArgb(220, 38, 38),
                Glyph: "!",
                Eyebrow: isAlertOnly ? "CRITICAL ALERT" : "DESTRUCTIVE ACTION",
                DetailFill: Color.FromArgb(254, 242, 242),
                DetailBorder: Color.FromArgb(254, 202, 202),
                DetailInk: Color.FromArgb(153, 27, 27),
                PrimaryFill: Color.FromArgb(220, 38, 38),
                PrimaryHover: Color.FromArgb(185, 28, 28)),

            ConfirmDialogTone.Warning => new DialogPalette(
                Accent: Color.FromArgb(245, 158, 11),
                BadgeFill: Color.FromArgb(255, 251, 235),
                BadgeBorder: Color.FromArgb(253, 230, 138),
                BadgeInk: Color.FromArgb(217, 119, 6),
                Glyph: "!",
                Eyebrow: "WARNING",
                DetailFill: Color.FromArgb(255, 251, 235),
                DetailBorder: Color.FromArgb(253, 230, 138),
                DetailInk: Color.FromArgb(146, 64, 14),
                PrimaryFill: Color.FromArgb(217, 119, 6),
                PrimaryHover: Color.FromArgb(180, 83, 9)),

            _ => new DialogPalette(
                Accent: UITheme.PrimaryBlue,
                BadgeFill: Color.FromArgb(240, 253, 250),
                BadgeBorder: UITheme.InfoBorder,
                BadgeInk: UITheme.PrimaryBlue,
                Glyph: "i",
                Eyebrow: isAlertOnly ? "INFORMATION" : "CONFIRMATION",
                DetailFill: Color.FromArgb(240, 253, 250),
                DetailBorder: UITheme.InfoBorder,
                DetailInk: UITheme.InfoText,
                PrimaryFill: UITheme.PrimaryBlue,
                PrimaryHover: UITheme.PrimaryBlueHover)
        };

        private readonly record struct DialogPalette(
            Color Accent,
            Color BadgeFill,
            Color BadgeBorder,
            Color BadgeInk,
            string Glyph,
            string Eyebrow,
            Color DetailFill,
            Color DetailBorder,
            Color DetailInk,
            Color PrimaryFill,
            Color PrimaryHover);
    }
}
