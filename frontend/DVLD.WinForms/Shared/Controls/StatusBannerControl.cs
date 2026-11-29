#nullable enable
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DVLD.WinForms.Shared.Controls
{
    public partial class StatusBannerControl : UserControl
    {
        private HeaderBadgeTone _tone = HeaderBadgeTone.Info;
        private Color _surfaceColor = Color.FromArgb(245, 253, 252);
        private Color _borderColor = Color.FromArgb(153, 246, 228);
        private Color _accentColor = Color.FromArgb(13, 148, 136);
        private Color _badgeFill = Color.FromArgb(204, 251, 241);
        private Color _badgeInk = Color.FromArgb(15, 118, 110);

        private readonly ToolTip _toolTip = new()
        {
            AutoPopDelay = 7000,
            InitialDelay = 250,
            ReshowDelay = 100
        };

        public StatusBannerControl()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            InitializeComponent();
            LayoutTextLabels();
            UpdateToolTips();
            Disposed += (_, _) => _toolTip.Dispose();
        }

        [Category("Appearance")]
        [DefaultValue("Status Notice")]
        public string Title
        {
            get => lblTitle.Text;
            set
            {
                lblTitle.Text = string.IsNullOrWhiteSpace(value) ? "Status Notice" : value;
                UpdateToolTips();
            }
        }

        [Category("Appearance")]
        [DefaultValue("Information and eligibility details appear here.")]
        public string Description
        {
            get => lblDescription.Text;
            set
            {
                lblDescription.Text = value ?? string.Empty;
                UpdateToolTips();
            }
        }

        [Category("Appearance")]
        [DefaultValue(HeaderBadgeTone.Info)]
        public HeaderBadgeTone Tone
        {
            get => _tone;
            set
            {
                _tone = value;
                ApplyTone(value);
            }
        }

        public void SetBanner(string title, string description, HeaderBadgeTone tone = HeaderBadgeTone.Info)
        {
            Title = title;
            Description = description;
            Tone = tone;
        }

        public void SetMessage(string message, HeaderBadgeTone tone = HeaderBadgeTone.Info, string? title = null)
        {
            string resolvedTitle = !string.IsNullOrWhiteSpace(title)
                ? title
                : tone switch
                {
                    HeaderBadgeTone.Success => "Ready to Proceed",
                    HeaderBadgeTone.Warning => "Attention Required",
                    HeaderBadgeTone.Danger => "Action Restricted",
                    HeaderBadgeTone.Neutral => "Information",
                    _ => "Status Update"
                };

            SetBanner(resolvedTitle, message ?? string.Empty, tone);
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            LayoutTextLabels();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (Width <= 2 || Height <= 2)
                return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            var cardBounds = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            using GraphicsPath cardPath = CreateRoundedRectPath(cardBounds, 10f);

            using (var surfaceBrush = new SolidBrush(_surfaceColor))
            {
                g.FillPath(surfaceBrush, cardPath);
            }

            GraphicsState state = g.Save();
            try
            {
                g.SetClip(cardPath);
                using var accentBrush = new SolidBrush(_accentColor);
                g.FillRectangle(accentBrush, new RectangleF(0.5f, 0.5f, 4.5f, Height - 1f));
            }
            finally
            {
                g.Restore(state);
            }

            using (var borderPen = new Pen(_borderColor, 1f))
            {
                g.DrawPath(borderPen, cardPath);
            }

            float badgeY = (Height - 32f) / 2f;
            var badgeRect = new RectangleF(16f, badgeY, 32f, 32f);
            using (var badgeBrush = new SolidBrush(_badgeFill))
            {
                g.FillEllipse(badgeBrush, badgeRect);
            }

            DrawToneGlyph(g, badgeRect, _tone, _badgeInk);
        }

        private void ApplyTone(HeaderBadgeTone tone)
        {
            var (surfaceColor, borderColor, accentColor, badgeFill, badgeInk, titleColor, descColor) = tone switch
            {
                HeaderBadgeTone.Success => (
                    Color.FromArgb(244, 253, 247),
                    Color.FromArgb(187, 247, 208),
                    Color.FromArgb(16, 185, 129),
                    Color.FromArgb(220, 252, 231),
                    Color.FromArgb(21, 128, 61),
                    Color.FromArgb(22, 101, 52),
                    Color.FromArgb(51, 65, 85)),
                HeaderBadgeTone.Warning => (
                    Color.FromArgb(255, 252, 240),
                    Color.FromArgb(253, 230, 138),
                    Color.FromArgb(245, 158, 11),
                    Color.FromArgb(254, 243, 199),
                    Color.FromArgb(180, 83, 9),
                    Color.FromArgb(146, 64, 14),
                    Color.FromArgb(51, 65, 85)),
                HeaderBadgeTone.Danger => (
                    Color.FromArgb(255, 246, 246),
                    Color.FromArgb(254, 202, 202),
                    Color.FromArgb(239, 68, 68),
                    Color.FromArgb(254, 226, 226),
                    Color.FromArgb(185, 28, 28),
                    Color.FromArgb(153, 27, 27),
                    Color.FromArgb(127, 29, 29)),
                HeaderBadgeTone.Neutral => (
                    Color.FromArgb(248, 250, 252),
                    Color.FromArgb(226, 232, 240),
                    Color.FromArgb(100, 116, 139),
                    Color.FromArgb(241, 245, 249),
                    Color.FromArgb(71, 85, 105),
                    Color.FromArgb(30, 41, 59),
                    Color.FromArgb(71, 85, 105)),
                _ => (
                    Color.FromArgb(245, 253, 252),
                    Color.FromArgb(153, 246, 228),
                    Color.FromArgb(13, 148, 136),
                    Color.FromArgb(204, 251, 241),
                    Color.FromArgb(15, 118, 110),
                    Color.FromArgb(15, 118, 110),
                    Color.FromArgb(51, 65, 85))
            };

            _surfaceColor = surfaceColor;
            _borderColor = borderColor;
            _accentColor = accentColor;
            _badgeFill = badgeFill;
            _badgeInk = badgeInk;

            lblTitle.ForeColor = titleColor;
            lblDescription.ForeColor = descColor;
            Invalidate();
        }

        private void LayoutTextLabels()
        {
            if (lblTitle is null || lblDescription is null)
                return;

            int textWidth = Math.Max(40, Width - 78);
            int blockTop = Math.Max(6, (Height - 39) / 2);
            lblTitle.Bounds = new Rectangle(62, blockTop, textWidth, 20);
            lblDescription.Bounds = new Rectangle(62, blockTop + 21, textWidth, 18);
        }

        private void UpdateToolTips()
        {
            string tip = string.IsNullOrWhiteSpace(Description)
                ? Title
                : $"{Title}: {Description}";
            _toolTip.SetToolTip(this, tip);
            _toolTip.SetToolTip(lblTitle, tip);
            _toolTip.SetToolTip(lblDescription, tip);
        }

        private static GraphicsPath CreateRoundedRectPath(RectangleF bounds, float radius)
        {
            float diameter = Math.Max(2f, radius * 2f);
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180f, 90f);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270f, 90f);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0f, 90f);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90f, 90f);
            path.CloseFigure();
            return path;
        }

        private static void DrawToneGlyph(Graphics g, RectangleF badgeRect, HeaderBadgeTone tone, Color ink)
        {
            float cx = badgeRect.X + badgeRect.Width / 2f;
            float cy = badgeRect.Y + badgeRect.Height / 2f;

            using var pen = new Pen(ink, 2.0f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            using var brush = new SolidBrush(ink);

            switch (tone)
            {
                case HeaderBadgeTone.Success:
                    g.DrawLines(pen, new[]
                    {
                        new PointF(cx - 5.5f, cy + 0.3f),
                        new PointF(cx - 1.6f, cy + 4.2f),
                        new PointF(cx + 5.8f, cy - 4.0f)
                    });
                    break;

                case HeaderBadgeTone.Warning:
                    g.DrawLine(pen, cx, cy - 5.5f, cx, cy + 1.3f);
                    g.FillEllipse(brush, cx - 1.3f, cy + 3.8f, 2.6f, 2.6f);
                    break;

                case HeaderBadgeTone.Danger:
                    g.DrawLine(pen, cx - 4.4f, cy - 4.4f, cx + 4.4f, cy + 4.4f);
                    g.DrawLine(pen, cx + 4.4f, cy - 4.4f, cx - 4.4f, cy + 4.4f);
                    break;

                case HeaderBadgeTone.Neutral:
                    using (var ringPen = new Pen(ink, 1.6f))
                    {
                        g.DrawEllipse(ringPen, cx - 5f, cy - 5f, 10f, 10f);
                    }
                    g.FillEllipse(brush, cx - 1.8f, cy - 1.8f, 3.6f, 3.6f);
                    break;

                default:
                    g.FillEllipse(brush, cx - 1.3f, cy - 5.8f, 2.6f, 2.6f);
                    g.DrawLine(pen, cx, cy - 1.5f, cx, cy + 5.2f);
                    break;
            }
        }
    }
}
