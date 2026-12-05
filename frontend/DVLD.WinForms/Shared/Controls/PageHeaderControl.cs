#nullable enable
using DVLD.Contracts.Enums;
using DVLD.WinForms.Shared.Helpers;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD.WinForms.Shared.Controls
{
    public enum HeaderBadgeTone
    {
        Neutral,
        Info,
        Success,
        Warning,
        Danger
    }

    public enum HeaderVisualTheme
    {
        LightElevated,
        DarkHero,
        MinimalFlat
    }

    public enum HeaderBackPlacement
    {
        Right,
        Left
    }

    public enum HeaderActionStyle
    {
        Secondary,
        Primary,
        Danger
    }

    public partial class PageHeaderControl : UserControl
    {
        private const int CardEdgePadding = 18;
        private const int FlatEdgePadding = 2;
        private const int MinBadgeWidth = 78;
        private const int MinBackButtonWidth = 86;
        private const int ElementGap = 10;
        private const int ActionGap = 8;

        private readonly List<Control> _actionControls = new();
        private HeaderBadgeTone _badgeTone = HeaderBadgeTone.Info;
        private HeaderVisualTheme _visualTheme = HeaderVisualTheme.LightElevated;
        private HeaderBackPlacement _backPlacement = HeaderBackPlacement.Right;
        private string _badgeText = "● Active Record";
        private bool _badgeHollowDot;
        private bool _badgeVisible = true;
        private bool _showBackButton = true;
        private bool _showAccentBar = true;
        private bool _updatingLayout;

        public event EventHandler? BackRequested;

        public PageHeaderControl()
        {
            InitializeComponent();
            btnBack.Click += (_, _) => BackRequested?.Invoke(this, EventArgs.Empty);
            headerCard.SizeChanged += (_, _) => UpdateLayout();
            SizeChanged += (_, _) => UpdateLayout();

            ApplyThemePalette();
            ApplyBadgeTone(_badgeTone);
            UpdateLayout();
        }

        [Category("Appearance")]
        [DefaultValue(HeaderVisualTheme.LightElevated)]
        public HeaderVisualTheme VisualTheme
        {
            get => _visualTheme;
            set
            {
                if (_visualTheme == value)
                    return;

                _visualTheme = value;
                ApplyThemePalette();
                ApplyBadgeTone(_badgeTone);
                UpdateLayout();
            }
        }

        [Category("Appearance")]
        [DefaultValue(true)]
        public bool ShowAccentBar
        {
            get => _showAccentBar;
            set
            {
                if (_showAccentBar == value)
                    return;

                _showAccentBar = value;
                ApplyThemePalette();
                UpdateLayout();
            }
        }

        [Category("Appearance")]
        [DefaultValue("")]
        public string EyebrowText
        {
            get => lblEyebrow.Text;
            set
            {
                lblEyebrow.Text = value?.Trim().ToUpperInvariant() ?? string.Empty;
                UpdateLayout();
            }
        }

        [Category("Appearance")]
        [DefaultValue("Page Header Title")]
        public string Title
        {
            get => lblTitle.Text;
            set => lblTitle.Text = string.IsNullOrWhiteSpace(value) ? "—" : value;
        }

        [Category("Appearance")]
        [DefaultValue("Manage and review details for this record")]
        public string Subtitle
        {
            get => lblSubtitle.Text;
            set
            {
                lblSubtitle.Text = value ?? string.Empty;
                UpdateLayout();
            }
        }

        [Category("Appearance")]
        [DefaultValue("DV")]
        public string IconText
        {
            get => lblIconText.Text;
            set => lblIconText.Text = string.IsNullOrWhiteSpace(value) ? "DV" : value.Trim();
        }

        [Category("Appearance")]
        [DefaultValue(null)]
        public Image? IconImage
        {
            get => pbIcon.Image;
            set
            {
                pbIcon.Image = value;
                bool hasImage = value is not null;
                pbIcon.Visible = hasImage;
                lblIconText.Visible = !hasImage;
            }
        }

        [Category("Appearance")]
        [DefaultValue("● Active Record")]
        public string BadgeText
        {
            get => _badgeText;
            set
            {
                _badgeText = value ?? string.Empty;
                lblBadgeText.Text = StripLeadingBullet(_badgeText, out _badgeHollowDot);
                ApplyBadgeTone(_badgeTone);
                UpdateLayout();
            }
        }

        [Category("Appearance")]
        [DefaultValue(true)]
        public bool BadgeVisible
        {
            get => _badgeVisible;
            set
            {
                _badgeVisible = value;
                statusBadgePanel.Visible = value && !string.IsNullOrWhiteSpace(_badgeText);
                UpdateLayout();
            }
        }

        [Category("Appearance")]
        [DefaultValue(HeaderBadgeTone.Info)]
        public HeaderBadgeTone BadgeTone
        {
            get => _badgeTone;
            set
            {
                _badgeTone = value;
                ApplyBadgeTone(value);
            }
        }

        [Category("Appearance")]
        [DefaultValue("← Back")]
        public string BackButtonText
        {
            get => btnBack.Text;
            set
            {
                btnBack.Text = string.IsNullOrWhiteSpace(value) ? "← Back" : value;
                UpdateLayout();
            }
        }

        [Category("Appearance")]
        [DefaultValue(true)]
        public bool ShowBackButton
        {
            get => _showBackButton;
            set
            {
                _showBackButton = value;
                btnBack.Visible = value;
                UpdateLayout();
            }
        }

        [Category("Appearance")]
        [DefaultValue(HeaderBackPlacement.Right)]
        public HeaderBackPlacement BackPlacement
        {
            get => _backPlacement;
            set
            {
                if (_backPlacement == value)
                    return;

                _backPlacement = value;
                UpdateLayout();
            }
        }

        public void Configure(
            string title,
            string subtitle,
            string? badgeText = null,
            HeaderBadgeTone tone = HeaderBadgeTone.Info,
            bool showBackButton = true,
            string? iconText = null,
            Image? iconImage = null,
            string? eyebrowText = null)
        {
            Title = title;
            Subtitle = subtitle;
            ShowBackButton = showBackButton;

            if (!string.IsNullOrWhiteSpace(iconText))
                IconText = iconText;

            if (iconImage is not null)
                IconImage = iconImage;

            if (eyebrowText is not null)
                EyebrowText = eyebrowText;

            if (string.IsNullOrWhiteSpace(badgeText))
            {
                BadgeVisible = false;
            }
            else
            {
                BadgeText = badgeText;
                BadgeTone = tone;
                BadgeVisible = true;
            }
        }

        public void SetApplicationStatus(ApplicationStatusEnum status)
        {
            switch (status)
            {
                case ApplicationStatusEnum.Completed:
                    BadgeText = "● Completed";
                    BadgeTone = HeaderBadgeTone.Success;
                    break;
                case ApplicationStatusEnum.Cancelled:
                    BadgeText = "● Cancelled";
                    BadgeTone = HeaderBadgeTone.Danger;
                    break;
                case ApplicationStatusEnum.New:
                default:
                    BadgeText = "● New Application";
                    BadgeTone = HeaderBadgeTone.Info;
                    break;
            }

            BadgeVisible = true;
        }

        /// <summary>
        /// Adds an existing control to the right-side action slot (left-to-right order).
        /// </summary>
        public void AddAction(Control control)
        {
            ArgumentNullException.ThrowIfNull(control);

            if (_actionControls.Contains(control))
                return;

            control.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            control.VisibleChanged += ActionControl_LayoutInvalidated;
            control.SizeChanged += ActionControl_LayoutInvalidated;

            _actionControls.Add(control);
            headerCard.Controls.Add(control);
            UpdateLayout();
        }

        /// <summary>
        /// Creates, styles, and registers a standard Guna2Button in the right-side action slot.
        /// </summary>
        public Guna2Button AddActionButton(
            string text,
            EventHandler onClick,
            HeaderActionStyle style = HeaderActionStyle.Secondary,
            Image? image = null)
        {
            var button = new Guna2Button
            {
                Text = text,
                BorderRadius = 9,
                BorderThickness = 1,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                Height = 34,
                BackColor = Color.Transparent
            };

            if (image is not null)
            {
                button.Image = image;
                button.ImageSize = new Size(16, 16);
                button.ImageAlign = HorizontalAlignment.Left;
                button.TextOffset = new Point(4, 0);
            }

            ApplyActionButtonStyle(button, style, _visualTheme == HeaderVisualTheme.DarkHero);

            int textWidth = MeasureSingleLineWidth(button.Text, button.Font);
            int iconAllowance = image is not null ? 24 : 0;
            button.Width = Math.Max(94, textWidth + 28 + iconAllowance);

            button.Click += onClick;
            AddAction(button);
            return button;
        }

        public void ClearActions()
        {
            foreach (var control in _actionControls)
            {
                control.VisibleChanged -= ActionControl_LayoutInvalidated;
                control.SizeChanged -= ActionControl_LayoutInvalidated;
                headerCard.Controls.Remove(control);
            }

            _actionControls.Clear();
            UpdateLayout();
        }

        private void ActionControl_LayoutInvalidated(object? sender, EventArgs e) => UpdateLayout();

        private void ApplyThemePalette()
        {
            switch (_visualTheme)
            {
                case HeaderVisualTheme.DarkHero:
                    headerCard.FillColor = Color.FromArgb(15, 23, 42);
                    headerCard.FillColor2 = Color.FromArgb(17, 46, 66);
                    headerCard.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Horizontal;
                    headerCard.BorderColor = Color.FromArgb(36, 52, 77);
                    headerCard.BorderThickness = 1;
                    headerCard.BorderRadius = 13;

                    accentBar.Visible = _showAccentBar;
                    iconBadgePanel.FillColor = Color.FromArgb(20, 62, 68);
                    iconBadgePanel.FillColor2 = Color.FromArgb(19, 78, 74);
                    iconBadgePanel.BorderColor = UITheme.TealMint;
                    lblIconText.ForeColor = UITheme.TealMint;

                    lblEyebrow.ForeColor = UITheme.TealMint;
                    lblTitle.ForeColor = Color.White;
                    lblSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
                    pnlDivider.BackColor = Color.FromArgb(51, 65, 85);

                    btnBack.FillColor = Color.FromArgb(30, 41, 59);
                    btnBack.BorderColor = Color.FromArgb(51, 65, 85);
                    btnBack.ForeColor = Color.FromArgb(226, 232, 240);
                    btnBack.HoverState.FillColor = Color.FromArgb(51, 65, 85);
                    btnBack.HoverState.BorderColor = Color.FromArgb(71, 85, 105);

                    bottomHairline.Visible = false;
                    break;

                case HeaderVisualTheme.MinimalFlat:
                    headerCard.FillColor = Color.Transparent;
                    headerCard.FillColor2 = Color.Transparent;
                    headerCard.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
                    headerCard.BorderThickness = 0;
                    headerCard.BorderRadius = 0;

                    accentBar.Visible = false;
                    iconBadgePanel.FillColor = Color.White;
                    iconBadgePanel.FillColor2 = Color.White;
                    iconBadgePanel.BorderColor = UITheme.CardBorder;
                    lblIconText.ForeColor = UITheme.PrimaryBlue;

                    lblEyebrow.ForeColor = UITheme.PrimaryBlue;
                    lblTitle.ForeColor = UITheme.HeadingInk;
                    lblSubtitle.ForeColor = UITheme.MutedInk;
                    pnlDivider.BackColor = UITheme.SubtleBorder;

                    btnBack.FillColor = Color.White;
                    btnBack.BorderColor = Color.FromArgb(203, 213, 225);
                    btnBack.ForeColor = UITheme.BodyInk;
                    btnBack.HoverState.FillColor = UITheme.NeutralBg;
                    btnBack.HoverState.BorderColor = UITheme.PlaceholderInk;

                    bottomHairline.Visible = true;
                    break;

                case HeaderVisualTheme.LightElevated:
                default:
                    headerCard.FillColor = Color.White;
                    headerCard.FillColor2 = Color.FromArgb(248, 251, 253);
                    headerCard.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
                    headerCard.BorderColor = UITheme.CardBorder;
                    headerCard.BorderThickness = 1;
                    headerCard.BorderRadius = 13;

                    accentBar.Visible = _showAccentBar;
                    iconBadgePanel.FillColor = Color.FromArgb(240, 253, 250);
                    iconBadgePanel.FillColor2 = Color.FromArgb(204, 251, 241);
                    iconBadgePanel.BorderColor = UITheme.InfoBorder;
                    lblIconText.ForeColor = UITheme.PrimaryBlue;

                    lblEyebrow.ForeColor = UITheme.PrimaryBlue;
                    lblTitle.ForeColor = UITheme.HeadingInk;
                    lblSubtitle.ForeColor = UITheme.MutedInk;
                    pnlDivider.BackColor = UITheme.SubtleBorder;

                    btnBack.FillColor = UITheme.InputSurface;
                    btnBack.BorderColor = Color.FromArgb(203, 213, 225);
                    btnBack.ForeColor = UITheme.BodyInk;
                    btnBack.HoverState.FillColor = UITheme.NeutralBg;
                    btnBack.HoverState.BorderColor = UITheme.PlaceholderInk;

                    bottomHairline.Visible = false;
                    break;
            }
        }

        private void ApplyBadgeTone(HeaderBadgeTone tone)
        {
            var (fill, border, fore, halo, dot) = ResolvePillColors(tone, _visualTheme == HeaderVisualTheme.DarkHero);

            statusBadgePanel.FillColor = fill;
            statusBadgePanel.BorderColor = border;
            lblBadgeText.ForeColor = fore;

            if (_badgeHollowDot)
            {
                statusDotHalo.FillColor = dot;
                statusDot.FillColor = fill;
                statusDot.BorderColor = dot;
                statusDot.BorderThickness = 1;
            }
            else
            {
                statusDotHalo.FillColor = halo;
                statusDot.FillColor = dot;
                statusDot.BorderThickness = 0;
            }
        }

        private static (Color Fill, Color Border, Color Fore, Color Halo, Color Dot) ResolvePillColors(HeaderBadgeTone tone, bool isDark)
        {
            if (isDark)
            {
                return tone switch
                {
                    HeaderBadgeTone.Success => (Color.FromArgb(20, 62, 54), Color.FromArgb(45, 134, 102), Color.FromArgb(167, 243, 208), Color.FromArgb(30, 95, 78), UITheme.SuccessAccent),
                    HeaderBadgeTone.Warning => (Color.FromArgb(56, 42, 22), Color.FromArgb(146, 98, 28), Color.FromArgb(253, 230, 138), Color.FromArgb(90, 65, 25), UITheme.WarningAccent),
                    HeaderBadgeTone.Danger => (Color.FromArgb(62, 28, 36), Color.FromArgb(153, 52, 58), Color.FromArgb(254, 202, 202), Color.FromArgb(95, 38, 45), UITheme.DangerAccent),
                    HeaderBadgeTone.Neutral => (Color.FromArgb(34, 48, 70), Color.FromArgb(71, 85, 105), Color.FromArgb(226, 232, 240), Color.FromArgb(51, 65, 85), Color.FromArgb(148, 163, 184)),
                    _ => (Color.FromArgb(18, 59, 68), Color.FromArgb(45, 130, 132), Color.FromArgb(204, 251, 241), Color.FromArgb(28, 92, 96), UITheme.TealMint)
                };
            }

            var (fill, border, fore) = UITheme.GetBadgeColors(tone);
            return tone switch
            {
                HeaderBadgeTone.Success => (fill, border, fore, Color.FromArgb(187, 247, 208), UITheme.SuccessAccent),
                HeaderBadgeTone.Warning => (fill, border, fore, Color.FromArgb(253, 230, 138), UITheme.WarningAccent),
                HeaderBadgeTone.Danger => (fill, border, fore, Color.FromArgb(254, 202, 202), UITheme.DangerAccent),
                HeaderBadgeTone.Neutral => (fill, border, fore, Color.FromArgb(226, 232, 240), UITheme.MutedInk),
                _ => (fill, border, fore, Color.FromArgb(153, 246, 228), UITheme.PrimaryBlue)
            };
        }

        private static void ApplyActionButtonStyle(Guna2Button button, HeaderActionStyle style, bool isDark)
        {
            switch (style)
            {
                case HeaderActionStyle.Primary:
                    button.FillColor = UITheme.PrimaryBlue;
                    button.BorderColor = UITheme.PrimaryBlue;
                    button.ForeColor = Color.White;
                    button.HoverState.FillColor = UITheme.PrimaryBlueHover;
                    button.HoverState.BorderColor = UITheme.PrimaryBlueHover;
                    break;
                case HeaderActionStyle.Danger:
                    button.FillColor = isDark ? Color.FromArgb(69, 26, 32) : Color.White;
                    button.BorderColor = isDark ? Color.FromArgb(185, 28, 28) : UITheme.DangerBorder;
                    button.ForeColor = isDark ? Color.FromArgb(252, 165, 165) : UITheme.DangerText;
                    button.HoverState.FillColor = isDark ? Color.FromArgb(127, 29, 29) : UITheme.DangerBg;
                    button.HoverState.BorderColor = UITheme.DangerAccent;
                    break;
                default:
                    button.FillColor = isDark ? Color.FromArgb(30, 41, 59) : Color.White;
                    button.BorderColor = isDark ? Color.FromArgb(51, 65, 85) : Color.FromArgb(203, 213, 225);
                    button.ForeColor = isDark ? Color.FromArgb(226, 232, 240) : UITheme.BodyInk;
                    button.HoverState.FillColor = isDark ? Color.FromArgb(51, 65, 85) : UITheme.InputSurface;
                    button.HoverState.BorderColor = isDark ? Color.FromArgb(71, 85, 105) : UITheme.PlaceholderInk;
                    break;
            }

            button.DisabledState.FillColor = isDark ? Color.FromArgb(30, 41, 59) : UITheme.NeutralBg;
            button.DisabledState.BorderColor = isDark ? Color.FromArgb(51, 65, 85) : UITheme.SubtleBorder;
            button.DisabledState.ForeColor = UITheme.PlaceholderInk;
        }

        private static string StripLeadingBullet(string text, out bool isHollow)
        {
            string trimmed = text.Trim();
            isHollow = false;

            if (trimmed.StartsWith('○') || trimmed.StartsWith('◦'))
            {
                isHollow = true;
                return trimmed[1..].TrimStart();
            }

            if (trimmed.StartsWith('●') || trimmed.StartsWith('•'))
                return trimmed[1..].TrimStart();

            return trimmed;
        }

        private static int MeasureSingleLineWidth(string text, Font font)
        {
            if (string.IsNullOrEmpty(text))
                return 0;

            return TextRenderer.MeasureText(
                text,
                font,
                new Size(int.MaxValue, int.MaxValue),
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width;
        }

        private void UpdateLayout()
        {
            if (_updatingLayout)
                return;

            _updatingLayout = true;
            try
            {
                int width = headerCard.ClientSize.Width;
                int height = headerCard.ClientSize.Height;
                if (width <= 0 || height <= 0)
                    return;

                bool isFlat = _visualTheme == HeaderVisualTheme.MinimalFlat;
                bool showAccent = !isFlat && _showAccentBar;

                accentBar.Visible = showAccent;
                if (showAccent)
                {
                    int barHeight = Math.Max(20, height - 26);
                    accentBar.SetBounds(7, (height - barHeight) / 2, 4, barHeight);
                }

                int leftEdge = isFlat ? FlatEdgePadding : (showAccent ? 20 : CardEdgePadding);
                int rightEdge = width - (isFlat ? FlatEdgePadding : CardEdgePadding);
                bool hasRightInteractive = false;

                // 1. Back / Close button
                if (_showBackButton)
                {
                    int backWidth = Math.Max(MinBackButtonWidth, MeasureSingleLineWidth(btnBack.Text, btnBack.Font) + 28);
                    btnBack.Size = new Size(backWidth, 34);

                    if (_backPlacement == HeaderBackPlacement.Left)
                    {
                        btnBack.Location = new Point(leftEdge, (height - btnBack.Height) / 2);
                        leftEdge = btnBack.Right + 12;
                    }
                    else
                    {
                        btnBack.Location = new Point(rightEdge - btnBack.Width, (height - btnBack.Height) / 2);
                        rightEdge = btnBack.Left - ElementGap;
                        hasRightInteractive = true;
                    }
                }

                // 2. Icon squircle
                iconBadgePanel.Location = new Point(leftEdge, (height - iconBadgePanel.Height) / 2);
                int textLeft = iconBadgePanel.Right + 14;

                // 3. Right-side custom action controls (placed right-to-left so list order stays left-to-right)
                for (int i = _actionControls.Count - 1; i >= 0; i--)
                {
                    Control action = _actionControls[i];
                    if (!action.Visible)
                        continue;

                    action.Location = new Point(rightEdge - action.Width, (height - action.Height) / 2);
                    rightEdge = action.Left - ActionGap;
                    action.BringToFront();
                    hasRightInteractive = true;
                }

                // 4. Auto-sized status pill + subtle divider
                bool showBadge = _badgeVisible && !string.IsNullOrWhiteSpace(_badgeText);
                statusBadgePanel.Visible = showBadge;
                pnlDivider.Visible = showBadge && hasRightInteractive;

                if (showBadge)
                {
                    if (hasRightInteractive)
                    {
                        int dividerHeight = Math.Max(18, height - 36);
                        pnlDivider.SetBounds(rightEdge - 1, (height - dividerHeight) / 2, 1, dividerHeight);
                        rightEdge = pnlDivider.Left - 11;
                    }

                    int badgeTextWidth = MeasureSingleLineWidth(lblBadgeText.Text, lblBadgeText.Font);
                    int badgeWidth = Math.Max(MinBadgeWidth, badgeTextWidth + 40);
                    int badgeTop = (height - statusBadgePanel.Height) / 2;

                    statusBadgePanel.SetBounds(rightEdge - badgeWidth, badgeTop, badgeWidth, statusBadgePanel.Height);
                    statusDotHalo.Location = new Point(10, (statusBadgePanel.Height - statusDotHalo.Height) / 2);
                    lblBadgeText.SetBounds(26, 0, Math.Max(20, statusBadgePanel.Width - 34), statusBadgePanel.Height);

                    rightEdge = statusBadgePanel.Left - 14;
                }

                // 5. Eyebrow + Title + Subtitle vertical stack
                int textWidth = Math.Max(120, rightEdge - textLeft);
                bool hasEyebrow = !string.IsNullOrWhiteSpace(lblEyebrow.Text);
                bool hasSubtitle = !string.IsNullOrWhiteSpace(lblSubtitle.Text);

                lblEyebrow.Visible = hasEyebrow;
                lblSubtitle.Visible = hasSubtitle;

                int totalTextHeight = lblTitle.Height
                    + (hasEyebrow ? lblEyebrow.Height + 1 : 0)
                    + (hasSubtitle ? lblSubtitle.Height + 1 : 0);

                int y = Math.Max(4, (height - totalTextHeight) / 2);

                if (hasEyebrow)
                {
                    lblEyebrow.SetBounds(textLeft + 1, y, Math.Max(120, textWidth - 1), lblEyebrow.Height);
                    y += lblEyebrow.Height + 1;
                }

                lblTitle.SetBounds(textLeft, y, textWidth, lblTitle.Height);
                y += lblTitle.Height + 1;

                if (hasSubtitle)
                {
                    lblSubtitle.SetBounds(textLeft + 1, y, Math.Max(120, textWidth - 1), lblSubtitle.Height);
                }

                statusBadgePanel.BringToFront();
                btnBack.BringToFront();
            }
            finally
            {
                _updatingLayout = false;
            }
        }
    }
}
