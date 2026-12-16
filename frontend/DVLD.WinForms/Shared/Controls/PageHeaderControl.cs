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

    public enum HeaderSurfaceStyle
    {
        Card,
        Minimal
    }

    public enum HeaderBadgePlacement
    {
        InlineWithTitle,
        Right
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
        private const int MinimalEdgePadding = 0;
        private const int MinBadgeWidth = 68;
        private const int MinBackButtonWidth = 78;
        private const int ActionGap = 8;

        private readonly List<Control> _actionControls = new();
        private PictureBox? _pbIcon;
        private HeaderBadgeTone _badgeTone = HeaderBadgeTone.Info;
        private HeaderSurfaceStyle _surfaceStyle = HeaderSurfaceStyle.Card;
        private HeaderBadgePlacement _badgePlacement = HeaderBadgePlacement.InlineWithTitle;
        private string _iconText = "DV";
        private string _badgeText = "● Active Record";
        private bool _badgeHollowDot;
        private bool _badgeVisible = true;
        private bool _showBackButton = true;
        private bool _showIcon;
        private bool _updatingLayout;

        public event EventHandler? BackRequested;

        public PageHeaderControl()
        {
            InitializeComponent();
            btnBack.Click += (_, _) => BackRequested?.Invoke(this, EventArgs.Empty);
            headerCard.SizeChanged += (_, _) => UpdateLayout();
            SizeChanged += (_, _) => UpdateLayout();

            ApplySurfaceStyle();
            ApplyBadgeTone(_badgeTone);
            UpdateLayout();
        }

        [Category("Appearance")]
        [DefaultValue(HeaderSurfaceStyle.Card)]
        public HeaderSurfaceStyle SurfaceStyle
        {
            get => _surfaceStyle;
            set
            {
                if (_surfaceStyle == value)
                    return;

                _surfaceStyle = value;
                ApplySurfaceStyle();
                UpdateLayout();
            }
        }

        [Category("Appearance")]
        [DefaultValue(HeaderBadgePlacement.InlineWithTitle)]
        public HeaderBadgePlacement BadgePlacement
        {
            get => _badgePlacement;
            set
            {
                if (_badgePlacement == value)
                    return;

                _badgePlacement = value;
                UpdateLayout();
            }
        }

        [Category("Appearance")]
        [DefaultValue("Page Header Title")]
        public string Title
        {
            get => lblTitle.Text;
            set
            {
                lblTitle.Text = string.IsNullOrWhiteSpace(value) ? "—" : value;
                UpdateLayout();
            }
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
            get => _iconText;
            set => _iconText = string.IsNullOrWhiteSpace(value) ? "DV" : value.Trim();
        }

        [Category("Appearance")]
        [DefaultValue(false)]
        public bool ShowIcon
        {
            get => _showIcon;
            set
            {
                if (_showIcon == value)
                    return;

                _showIcon = value;
                UpdateLayout();
            }
        }

        [Category("Appearance")]
        [DefaultValue(null)]
        public Image? IconImage
        {
            get => _pbIcon?.Image;
            set
            {
                if (value is not null)
                {
                    if (_pbIcon is null)
                    {
                        _pbIcon = new PictureBox
                        {
                            BackColor = Color.Transparent,
                            Size = new Size(20, 20),
                            SizeMode = PictureBoxSizeMode.Zoom,
                            TabStop = false
                        };
                        headerCard.Controls.Add(_pbIcon);
                    }

                    _pbIcon.Image = value;
                    _showIcon = true;
                }
                else if (_pbIcon is not null)
                {
                    _pbIcon.Image = null;
                }

                UpdateLayout();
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
        [DefaultValue("✕")]
        public string BackButtonText
        {
            get => btnBack.Text;
            set
            {
                btnBack.Text = string.IsNullOrWhiteSpace(value) ? "✕" : value;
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

        public void Configure(
            string title,
            string subtitle,
            string? badgeText = null,
            HeaderBadgeTone tone = HeaderBadgeTone.Info,
            bool showBackButton = true,
            string? iconText = null,
            Image? iconImage = null)
        {
            Title = title;
            Subtitle = subtitle;
            ShowBackButton = showBackButton;

            if (!string.IsNullOrWhiteSpace(iconText))
                IconText = iconText;

            if (iconImage is not null)
                IconImage = iconImage;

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
                BorderRadius = 8,
                BorderThickness = 1,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI Semibold", 8.75F, FontStyle.Bold),
                Height = 32,
                BackColor = Color.Transparent
            };

            if (image is not null)
            {
                button.Image = image;
                button.ImageSize = new Size(15, 15);
                button.ImageAlign = HorizontalAlignment.Left;
                button.TextOffset = new Point(4, 0);
            }

            ApplyActionButtonStyle(button, style);

            int textWidth = MeasureSingleLineWidth(button.Text, button.Font);
            int iconAllowance = image is not null ? 22 : 0;
            button.Width = Math.Max(82, textWidth + 26 + iconAllowance);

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

        private void ApplySurfaceStyle()
        {
            if (_surfaceStyle == HeaderSurfaceStyle.Minimal)
            {
                headerCard.FillColor = Color.Transparent;
                headerCard.BorderThickness = 0;
                headerCard.BorderRadius = 0;
                bottomHairline.Visible = true;
            }
            else
            {
                headerCard.FillColor = UITheme.CardSurface;
                headerCard.BorderColor = UITheme.SubtleBorder;
                headerCard.BorderThickness = 1;
                headerCard.BorderRadius = 10;
                bottomHairline.Visible = false;
            }
        }

        private void ApplyBadgeTone(HeaderBadgeTone tone)
        {
            var (fill, border, fore) = UITheme.GetBadgeColors(tone);
            Color dotColor = tone switch
            {
                HeaderBadgeTone.Success => UITheme.SuccessAccent,
                HeaderBadgeTone.Warning => UITheme.WarningAccent,
                HeaderBadgeTone.Danger => UITheme.DangerAccent,
                HeaderBadgeTone.Neutral => UITheme.MutedInk,
                _ => UITheme.PrimaryBlue
            };

            statusBadgePanel.FillColor = fill;
            statusBadgePanel.BorderColor = border;
            lblBadgeText.ForeColor = fore;

            if (_badgeHollowDot)
            {
                statusDot.FillColor = fill;
                statusDot.BorderColor = dotColor;
                statusDot.BorderThickness = 1;
            }
            else
            {
                statusDot.FillColor = dotColor;
                statusDot.BorderThickness = 0;
            }
        }

        private static void ApplyActionButtonStyle(Guna2Button button, HeaderActionStyle style)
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
                    button.FillColor = Color.White;
                    button.BorderColor = UITheme.DangerBorder;
                    button.ForeColor = UITheme.DangerText;
                    button.HoverState.FillColor = UITheme.DangerBg;
                    button.HoverState.BorderColor = UITheme.DangerAccent;
                    break;
                default:
                    button.FillColor = Color.White;
                    button.BorderColor = UITheme.SubtleBorder;
                    button.ForeColor = UITheme.BodyInk;
                    button.HoverState.FillColor = UITheme.InputSurface;
                    button.HoverState.BorderColor = UITheme.PlaceholderInk;
                    break;
            }

            button.DisabledState.FillColor = UITheme.NeutralBg;
            button.DisabledState.BorderColor = UITheme.SubtleBorder;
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

                int edgePad = _surfaceStyle == HeaderSurfaceStyle.Minimal ? MinimalEdgePadding : CardEdgePadding;
                int leftEdge = edgePad;
                int rightEdge = width - edgePad;

                // 1. Optional Close / Back button on the right
                if (_showBackButton)
                {
                    string trimmedBack = btnBack.Text.Trim();
                    if (trimmedBack.Length <= 2)
                    {
                        btnBack.BorderThickness = 0;
                        btnBack.FillColor = Color.Transparent;
                        btnBack.Size = new Size(32, 32);
                    }
                    else
                    {
                        btnBack.BorderThickness = 1;
                        btnBack.FillColor = Color.White;
                        int backWidth = Math.Max(MinBackButtonWidth, MeasureSingleLineWidth(btnBack.Text, btnBack.Font) + 26);
                        btnBack.Size = new Size(backWidth, 32);
                    }

                    btnBack.Location = new Point(rightEdge - btnBack.Width, (height - btnBack.Height) / 2);
                    rightEdge = btnBack.Left - ActionGap;
                }

                // 2. Right-side custom action controls (placed right-to-left so list order stays left-to-right)
                for (int i = _actionControls.Count - 1; i >= 0; i--)
                {
                    Control action = _actionControls[i];
                    if (!action.Visible)
                        continue;

                    action.Location = new Point(rightEdge - action.Width, (height - action.Height) / 2);
                    rightEdge = action.Left - ActionGap;
                    action.BringToFront();
                }

                // 3. Optional left icon (created lazily only if IconImage is set)
                bool displayIcon = _showIcon && _pbIcon?.Image is not null;
                if (_pbIcon is not null)
                    _pbIcon.Visible = displayIcon;

                int textLeft = leftEdge;
                if (displayIcon && _pbIcon is not null)
                {
                    _pbIcon.Location = new Point(leftEdge, (height - _pbIcon.Height) / 2);
                    textLeft = _pbIcon.Right + 10;
                }

                // 4. Status pill sizing & placement
                bool showBadge = _badgeVisible && !string.IsNullOrWhiteSpace(_badgeText);
                statusBadgePanel.Visible = showBadge;

                int badgeWidth = 0;
                if (showBadge)
                {
                    int badgeTextWidth = MeasureSingleLineWidth(lblBadgeText.Text, lblBadgeText.Font);
                    badgeWidth = Math.Max(MinBadgeWidth, badgeTextWidth + 32);
                    statusBadgePanel.Size = new Size(badgeWidth, 24);
                    statusDot.Location = new Point(9, (statusBadgePanel.Height - statusDot.Height) / 2);
                    lblBadgeText.SetBounds(20, 0, Math.Max(20, statusBadgePanel.Width - 28), statusBadgePanel.Height);

                    if (_badgePlacement == HeaderBadgePlacement.Right)
                    {
                        statusBadgePanel.Location = new Point(rightEdge - badgeWidth, (height - statusBadgePanel.Height) / 2);
                        rightEdge = statusBadgePanel.Left - 12;
                    }
                }

                // 5. Title + Subtitle vertical alignment
                bool hasSubtitle = !string.IsNullOrWhiteSpace(lblSubtitle.Text);
                lblSubtitle.Visible = hasSubtitle;

                int availableWidth = Math.Max(120, rightEdge - textLeft);
                int totalTextHeight = hasSubtitle ? lblTitle.Height + 2 + lblSubtitle.Height : lblTitle.Height;
                int titleY = Math.Max(4, (height - totalTextHeight) / 2);

                if (showBadge && _badgePlacement == HeaderBadgePlacement.InlineWithTitle)
                {
                    int measuredTitleW = MeasureSingleLineWidth(lblTitle.Text, lblTitle.Font);
                    int maxTitleW = Math.Max(120, availableWidth - badgeWidth - 10);
                    int titleW = Math.Min(measuredTitleW + 4, maxTitleW);

                    lblTitle.SetBounds(textLeft, titleY, titleW, lblTitle.Height);
                    statusBadgePanel.Location = new Point(
                        lblTitle.Right + 10,
                        titleY + (lblTitle.Height - statusBadgePanel.Height) / 2);
                }
                else
                {
                    lblTitle.SetBounds(textLeft, titleY, availableWidth, lblTitle.Height);
                }

                if (hasSubtitle)
                {
                    lblSubtitle.SetBounds(
                        textLeft + 1,
                        titleY + lblTitle.Height + 2,
                        Math.Max(120, availableWidth - 1),
                        lblSubtitle.Height);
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
