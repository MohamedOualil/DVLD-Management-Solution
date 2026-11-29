#nullable enable
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Helpers;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Auth
{
    public partial class LoginForm : Form, ILoginView
    {
        private const int DwmwaWindowCornerPreference = 33;
        private const int DwmwaBorderColor = 34;
        private const int DwmwcpRound = 2;
        private const int WmNclButtonDown = 0x00A1;
        private const int HtCaption = 0x0002;
        private const int CsDropShadow = 0x00020000;

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        public event EventHandler<EventArgs>? LoginRequested;
        public event EventHandler? LoadRequested;

        private readonly FormErrorComponent _errors;
        private readonly ToolTip _toolTip = new();

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IFormErrorDisplay Errors => _errors;
        private readonly System.Windows.Forms.Timer _spinnerTimer;
        private readonly Pen _spinnerTrackPen = new(Color.FromArgb(226, 232, 240), 2.2f);
        private readonly Pen _spinnerArcPen = new(Color.FromArgb(13, 148, 136), 2.2f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        };
        private float _spinnerAngle;
        private bool _isLoading;
        private bool _isPasswordVisible;
        private bool _usesDwmRoundedCorners;
        private bool _handleInitialized;
        private bool _updatingLayout;

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= CsDropShadow;
                return cp;
            }
        }

        public LoginForm()
        {
            InitializeComponent();
            picBrandLogo.Image = Properties.Resources.icons8_steering_wheel_48;
            txtUsername.IconLeft = Properties.Resources.icons8_users_32;
            txtPassword.IconLeft = Properties.Resources.icons8_lock_32;
            txtPassword.IconRight = Properties.Resources.icons8_view_30;

            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            EnableDoubleBuffering(pnlBrandHero);
            EnableDoubleBuffering(pnlLoginSurface);
            EnableDoubleBuffering(pnlSpinner);

            _spinnerTimer = new System.Windows.Forms.Timer { Interval = 16 };
            _spinnerTimer.Tick += (_, _) =>
            {
                _spinnerAngle = (_spinnerAngle + 9f) % 360f;
                pnlSpinner.Invalidate();
            };

            FormClosed += (_, _) =>
            {
                _toolTip.Dispose();
                _spinnerTrackPen.Dispose();
                _spinnerArcPen.Dispose();
                _spinnerTimer.Stop();
                _spinnerTimer.Dispose();
            };

            _errors = new FormErrorComponent(this, actionVerb: "signing in")
                .UseGlobalErrorPanel(pnlErrorBanner, lblErrorMessage)
                .RegisterFields(
                    ("Username", txtUsername),
                    ("Password", txtPassword));

            KeyPreview = true;
            AcceptButton = btnLogin;

            KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                {
                    e.Handled = true;
                    Close();
                }
            };

            label1.Click += (_, _) =>
            {
                if (!_isLoading)
                    RemebermeSwitch.Checked = !RemebermeSwitch.Checked;
            };
            txtPassword.IconRightClick += (_, _) => TogglePasswordVisibility();
            _toolTip.SetToolTip(txtPassword, "Click the eye icon on the right to show or hide your password");
            txtUsername.TextChanged += (_, _) => _errors.ClearGlobalError();
            txtPassword.TextChanged += (_, _) => _errors.ClearGlobalError();

            VisibleChanged += (_, _) =>
            {
                if (Visible && _isPasswordVisible)
                {
                    _isPasswordVisible = false;
                    txtPassword.UseSystemPasswordChar = true;
                    txtPassword.PasswordChar = '\0';
                    _toolTip.SetToolTip(txtPassword, "Click the eye icon on the right to show or hide your password");
                }
            };

            pnlBrandHero.Paint += PnlBrandHero_Paint;
            pnlLoginSurface.Paint += PnlLoginSurface_Paint;
            pnlSpinner.Paint += PnlSpinner_Paint;

            AttachDragSurface(
                pnlBrandHero, pnlLogoBadge, picBrandLogo, lblBrandName, lblBrandTag,
                lblHeroTitle, lblHeroSubtitle,
                pnlFeature1, lblFeature1, pnlFeature2, lblFeature2, pnlFeature3, lblFeature3,
                lblHeroStatus, lblHeroVersion,
                pnlLoginSurface, pnlFormCard, lblSignInEyebrow, label2, lblSignInSubtitle,
                lblUsernameField, lblPasswordField, pnlLoadingRow, lblLoadingStatus, lblShortcutHint);

            Resize += (_, _) => UpdateResponsiveLayout();
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Username
        {
            get => txtUsername.Text.Trim();
            set => txtUsername.Text = value ?? string.Empty;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Password
        {
            get => txtPassword.Text;
            set => txtPassword.Text = value ?? string.Empty;
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool RememberMe
        {
            get => RemebermeSwitch.Checked;
            set => RemebermeSwitch.Checked = value;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            try
            {
                int cornerPreference = DwmwcpRound;
                int hr = DwmSetWindowAttribute(Handle, DwmwaWindowCornerPreference, ref cornerPreference, sizeof(int));
                if (hr == 0)
                {
                    _usesDwmRoundedCorners = true;
                    int borderColor = ColorTranslator.ToWin32(Color.FromArgb(71, 85, 105));
                    DwmSetWindowAttribute(Handle, DwmwaBorderColor, ref borderColor, sizeof(int));
                }
            }
            catch
            {
                _usesDwmRoundedCorners = false;
            }

            _handleInitialized = true;
            base.OnHandleCreated(e);

            if (_usesDwmRoundedCorners)
            {
                Region? previous = Region;
                Region = null;
                previous?.Dispose();
            }
            else
            {
                ApplyFallbackRoundedRegion();
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (ClientSize.Width != 880 || ClientSize.Height != 520)
                ClientSize = new Size(880, 520);
            UpdateResponsiveLayout();
            LoadRequested?.Invoke(this, EventArgs.Empty);

            if (!string.IsNullOrWhiteSpace(txtUsername.Text) && !string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                btnLogin.Select();
            }
            else if (!string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                txtPassword.Select();
            }
            else
            {
                txtUsername.Select();
            }
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            if (_isLoading)
                return;

            LoginRequested?.Invoke(this, EventArgs.Empty);
        }

        public void HideView()
        {
            if (!IsDisposed)
                Hide();
        }

        public void ShowView()
        {
            if (!IsDisposed)
                Show();
        }

        public void CloseView()
        {
            if (!IsDisposed)
                Close();
        }

        public void SetLoading(bool isLoading)
        {
            _isLoading = isLoading;
            if (isLoading)
                _errors.ClearErrors();

            txtUsername.ReadOnly = isLoading;
            txtPassword.ReadOnly = isLoading;

            Color surface = isLoading
                ? Color.FromArgb(241, 245, 249)
                : Color.FromArgb(248, 250, 252);
            txtUsername.FillColor = surface;
            txtPassword.FillColor = surface;
            txtPassword.IconRightCursor = isLoading ? Cursors.Default : Cursors.Hand;

            RemebermeSwitch.Enabled = !isLoading;
            btnLogin.Enabled = !isLoading;
            btnLogin.Text = isLoading ? "Signing in..." : "Sign In";

            if (isLoading)
            {
                _spinnerTimer.Start();
            }
            else
            {
                _spinnerTimer.Stop();
            }

            pnlLoadingRow.Visible = isLoading;
        }

        private void TogglePasswordVisibility()
        {
            if (_isLoading)
                return;

            _isPasswordVisible = !_isPasswordVisible;
            txtPassword.UseSystemPasswordChar = !_isPasswordVisible;
            txtPassword.PasswordChar = '\0';
            _toolTip.SetToolTip(
                txtPassword,
                _isPasswordVisible
                    ? "Password is visible — click the eye icon to hide"
                    : "Click the eye icon on the right to show or hide your password");
        }

        private void UpdateResponsiveLayout()
        {
            if (IsDisposed || _updatingLayout)
                return;

            _updatingLayout = true;
            SuspendLayout();
            try
            {
                if (_handleInitialized && !_usesDwmRoundedCorners && IsHandleCreated)
                    ApplyFallbackRoundedRegion();

                int heroContentWidth = Math.Max(220, pnlBrandHero.ClientSize.Width - 68);
                lblHeroTitle.Width = heroContentWidth;
                lblHeroSubtitle.Width = heroContentWidth;
                pnlFeature1.Width = heroContentWidth;
                pnlFeature2.Width = heroContentWidth;
                pnlFeature3.Width = heroContentWidth;

                int footerY = Math.Max(420, pnlBrandHero.ClientSize.Height - 40);
                lblHeroStatus.Location = new Point(34, footerY);
                lblHeroVersion.Location = new Point(Math.Max(180, pnlBrandHero.ClientSize.Width - 34 - lblHeroVersion.Width), footerY);

                int cardWidth = Math.Clamp(pnlLoginSurface.ClientSize.Width - 72, 276, 344);
                pnlFormCard.Width = cardWidth;
                lblSignInEyebrow.Width = cardWidth;
                lblSignInSubtitle.Width = cardWidth;
                txtUsername.Width = cardWidth;
                txtPassword.Width = cardWidth;
                btnLogin.Width = cardWidth;
                pnlErrorBanner.Width = cardWidth;
                pnlLoadingRow.Width = cardWidth;

                int contentWidth = pnlSpinner.Width + 8 + lblLoadingStatus.PreferredWidth;
                int startX = Math.Max(0, (cardWidth - contentWidth) / 2);
                pnlSpinner.Location = new Point(startX, (pnlLoadingRow.Height - pnlSpinner.Height) / 2);
                lblLoadingStatus.Location = new Point(startX + pnlSpinner.Width + 8, (pnlLoadingRow.Height - lblLoadingStatus.Height) / 2);

                int topReserve = 52;
                int bottomReserve = 42;
                int availableHeight = Math.Max(pnlFormCard.Height, pnlLoginSurface.ClientSize.Height - topReserve - bottomReserve);
                int cardX = Math.Max(20, (pnlLoginSurface.ClientSize.Width - pnlFormCard.Width) / 2);
                int cardY = topReserve + Math.Max(0, (availableHeight - pnlFormCard.Height) / 2);
                pnlFormCard.Location = new Point(cardX, cardY);

                lblShortcutHint.Location = new Point(20, Math.Max(cardY + pnlFormCard.Height + 10, pnlLoginSurface.ClientSize.Height - 36));
                lblShortcutHint.Width = Math.Max(200, pnlLoginSurface.ClientSize.Width - 40);

                if (!_usesDwmRoundedCorners)
                {
                    pnlBrandHero.Invalidate();
                    pnlLoginSurface.Invalidate();
                }
            }
            finally
            {
                ResumeLayout(false);
                _updatingLayout = false;
            }
        }

        private void PnlSpinner_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF ringRect = new(2f, 2f, pnlSpinner.Width - 4f, pnlSpinner.Height - 4f);

            e.Graphics.DrawEllipse(_spinnerTrackPen, ringRect);
            e.Graphics.DrawArc(_spinnerArcPen, ringRect, _spinnerAngle, 110f);
        }

        private void PnlBrandHero_Paint(object? sender, PaintEventArgs e)
        {
            Rectangle bounds = pnlBrandHero.ClientRectangle;
            if (bounds.Width <= 0 || bounds.Height <= 0)
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using var bgBrush = new LinearGradientBrush(
                bounds,
                Color.FromArgb(15, 23, 42),
                Color.FromArgb(13, 38, 58),
                45f);
            e.Graphics.FillRectangle(bgBrush, bounds);

            using var topGlowBrush = new SolidBrush(Color.FromArgb(22, 13, 148, 136));
            e.Graphics.FillEllipse(topGlowBrush, bounds.Width - 150, -90, 260, 260);

            using var bottomGlowBrush = new SolidBrush(Color.FromArgb(16, 2, 132, 199));
            e.Graphics.FillEllipse(bottomGlowBrush, -80, bounds.Height - 160, 240, 240);

            using var dividerPen = new Pen(Color.FromArgb(30, 58, 82), 1f);
            e.Graphics.DrawLine(dividerPen, bounds.Width - 1, 0, bounds.Width - 1, bounds.Height);

            if (!_usesDwmRoundedCorners)
                PaintFallbackOuterBorder(e.Graphics, pnlBrandHero);
        }

        private void PnlLoginSurface_Paint(object? sender, PaintEventArgs e)
        {
            if (!_usesDwmRoundedCorners)
                PaintFallbackOuterBorder(e.Graphics, pnlLoginSurface);
        }

        private void ApplyFallbackRoundedRegion()
        {
            if (ClientSize.Width < 4 || ClientSize.Height < 4)
                return;

            using GraphicsPath path = CreateRoundedRectPath(new RectangleF(0f, 0f, ClientSize.Width, ClientSize.Height), 12f);
            Region? previous = Region;
            Region = new Region(path);
            previous?.Dispose();
        }

        private void PaintFallbackOuterBorder(Graphics g, Control child)
        {
            if (ClientSize.Width < 4 || ClientSize.Height < 4)
                return;

            int offsetX = 0;
            int offsetY = 0;
            for (Control? current = child; current != null && current != this; current = current.Parent)
            {
                offsetX += current.Left;
                offsetY += current.Top;
            }

            GraphicsState state = g.Save();
            try
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TranslateTransform(-offsetX, -offsetY);
                using GraphicsPath path = CreateRoundedRectPath(
                    new RectangleF(0.5f, 0.5f, ClientSize.Width - 1f, ClientSize.Height - 1f),
                    12f);
                using var borderPen = new Pen(Color.FromArgb(203, 213, 225), 1.5f);
                g.DrawPath(borderPen, path);
            }
            finally
            {
                g.Restore(state);
            }
        }

        private static GraphicsPath CreateRoundedRectPath(RectangleF bounds, float radius)
        {
            float diameter = Math.Max(2f, radius * 2f);
            GraphicsPath path = new GraphicsPath();

            path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180f, 90f);
            path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270f, 90f);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0f, 90f);
            path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90f, 90f);
            path.CloseFigure();

            return path;
        }

        private void AttachDragSurface(params Control[] controls)
        {
            foreach (Control control in controls)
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
        }

        private static void EnableDoubleBuffering(Control control)
        {
            typeof(Control)
                .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(control, true);
        }
    }
}
