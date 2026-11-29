using DVLD.WinForms.Features.Administration.AuditLogs;
using DVLD.WinForms.Features.Administration.ServiceFees;
using DVLD.WinForms.Features.Administration.Users;
using DVLD.WinForms.Features.Applications;
using DVLD.WinForms.Features.Applications.AddLocalDrivingLicenseApplication;
using DVLD.WinForms.Features.Applications.Detail;
using DVLD.WinForms.Features.Applications.IssueDrivingLicense;
using DVLD.WinForms.Features.Drivers;
using DVLD.WinForms.Features.Licenses.DetainRelease;
using DVLD.WinForms.Features.Licenses.InternationalPermit;
using DVLD.WinForms.Features.Licenses.LicenseHistory;
using DVLD.WinForms.Features.Licenses.RenewLicense;
using DVLD.WinForms.Features.Licenses.ReplaceLicense;
using DVLD.WinForms.Features.Persons.ManagePeople;
using DVLD.WinForms.Features.Settings;
using DVLD.WinForms.Features.Tests.RecordTestResult;
using DVLD.WinForms.Features.Tests.ScheduleTest;
using DVLD.WinForms.Features.Tests.Appointments;
using DVLD.WinForms.Features.Tests.Appointments.ManageTestAppointments;
using DVLD.WinForms.Shared.Dialogs;
using DVLD.WinForms.Shared.Helpers;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Dashboard
{
    public partial class AdminDashboardForm : Form, IAdminDashboardView
    {
        private const int NavIconSize = 20;
        private string _avatarInitials = "AA";

        public event EventHandler? LoadDashboardRequested;
        public event EventHandler? LoadApplicationsRequested;
        public event EventHandler? NewApplicationRequested;
        public event EventHandler? AccountSettingsRequested;
        public event EventHandler? TestAppointmentsRequested;
        public event EventHandler? RenewLicenseRequested;
        public event EventHandler? ReplaceLicenseRequested;
        public event EventHandler? DetainReleaseRequested;
        public event EventHandler? InternationalLicenseRequested;
        public event EventHandler? PeopleDirectoryRequested;
        public event EventHandler? DriversDirectoryRequested;
        public event EventHandler? UsersManagementRequested;
        public event EventHandler? ServiceFeesRequested;
        public event EventHandler? AuditLogsRequested;
        public event EventHandler? LogoutRequested;
        public event EventHandler? BackRequested;
        public event EventHandler? ForwardRequested;
        public event EventHandler? RefreshRequested;
        public event EventHandler? ViewClosed;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object MainContentPanel => this.MainPanal;

        private readonly System.Windows.Forms.Timer _clockTimer;
        private readonly ToolTip _toolTip = new();
        private Guna2Button? _activeSidebarButton;
        private bool _isAdmin = true;
        private bool _isApiOnline = true;

        public AdminDashboardForm()
        {
            InitializeComponent();
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            DataGridViewUIHelper.EnableDoubleBuffering(MainPanal);
            InitializeInteractiveChrome();

            _clockTimer = new System.Windows.Forms.Timer { Interval = 5000 };
            _clockTimer.Tick += (_, _) => UpdateShiftClock();
            UpdateShiftClock();
            _clockTimer.Start();

            FormClosed += (_, _) =>
            {
                _clockTimer.Stop();
                _clockTimer.Dispose();
                _toolTip.Dispose();
                ViewClosed?.Invoke(this, EventArgs.Empty);
            };
        }

        private void InitializeInteractiveChrome()
        {
            var navButtons = new[]
            {
                btnDashboard, ApplicationsButton, btnTestAppointments,
                btnRenewLicense, btnReplaceLicense, btnDetainRelease, btnInternationalLicense,
                btnDriversPeople, btnDrivers,
                btnUsers, btnServiceFees, btnAuditLogs
            };

            foreach (var button in navButtons)
            {
                button.Paint += SidebarNavButton_Paint;
                button.ImageSize = new Size(NavIconSize, NavIconSize);
            }

            pictureBox1.Image = Properties.Resources.icons8_steering_wheel_48;

            guna2GradientButton1.ImageSize = new Size(16, 16);
            guna2GradientButton1.ImageOffset = new Point(8, 0);
            guna2GradientButton1.TextAlign = HorizontalAlignment.Left;
            guna2GradientButton1.TextOffset = new Point(8, 0);

            btnLogout.Text = string.Empty;
            btnLogout.Image = Properties.Resources.icons8_logout_32;
            btnLogout.ImageSize = new Size(16, 16);
            btnLogout.ImageAlign = HorizontalAlignment.Center;
            btnLogout.TextAlign = HorizontalAlignment.Center;

            pnlUserProfile.MouseEnter += (_, _) =>
            {
                if (_isAdmin)
                    pnlUserProfile.FillColor = UITheme.SidebarSurfaceRaised;
            };
            pnlUserProfile.MouseLeave += (_, _) => pnlUserProfile.FillColor = Color.FromArgb(23, 35, 56);

            _avatarInitials = string.IsNullOrWhiteSpace(btnUserAvatar.Text) ? "AA" : btnUserAvatar.Text.Trim();
            btnUserAvatar.Text = string.Empty;
            btnUserAvatar.Paint += (_, e) => TextRenderer.DrawText(
                e.Graphics,
                _avatarInitials,
                btnUserAvatar.Font,
                btnUserAvatar.ClientRectangle,
                Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);

            _toolTip.SetToolTip(btnNavBack, "Back (Alt+Left)");
            _toolTip.SetToolTip(btnNavForward, "Forward (Alt+Right)");
            _toolTip.SetToolTip(btnNavRefresh, "Refresh current page (F5)");
            _toolTip.SetToolTip(btnLogout, "Sign out");
            _toolTip.SetToolTip(guna2GradientButton1, "Create a new local driving license application");
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Alt | Keys.Left) && btnNavBack.Enabled)
            {
                BackRequested?.Invoke(this, EventArgs.Empty);
                return true;
            }

            if (keyData == (Keys.Alt | Keys.Right) && btnNavForward.Enabled)
            {
                ForwardRequested?.Invoke(this, EventArgs.Empty);
                return true;
            }

            if (keyData == Keys.F5)
            {
                RefreshRequested?.Invoke(this, EventArgs.Empty);
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void SidebarNavButton_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Guna2Button button || !ReferenceEquals(button, _activeSidebarButton))
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(UITheme.NavIndicator);
            using var path = new GraphicsPath();
            var bar = new Rectangle(3, 6, 3, Math.Max(10, button.Height - 12));
            path.AddArc(bar.X, bar.Y, 3, 3, 180, 90);
            path.AddArc(bar.Right - 3, bar.Y, 3, 3, 270, 90);
            path.AddArc(bar.Right - 3, bar.Bottom - 3, 3, 3, 0, 90);
            path.AddArc(bar.X, bar.Bottom - 3, 3, 3, 90, 90);
            path.CloseFigure();
            e.Graphics.FillPath(brush, path);
        }

        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {
            btnDashboard_Click(this, EventArgs.Empty);
        }

        // --- Sidebar Navigation Click Events ---

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadDashboardRequested?.Invoke(this, EventArgs.Empty);
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            NewApplicationRequested?.Invoke(this, EventArgs.Empty);
        }

        private void ApplicationsButton_Click(object sender, EventArgs e)
        {
            LoadApplicationsRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnTestAppointments_Click(object sender, EventArgs e)
        {
            TestAppointmentsRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnRenewLicense_Click(object sender, EventArgs e)
        {
            RenewLicenseRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnReplaceLicense_Click(object sender, EventArgs e)
        {
            ReplaceLicenseRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnDetainRelease_Click(object sender, EventArgs e)
        {
            DetainReleaseRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnInternationalLicense_Click(object sender, EventArgs e)
        {
            InternationalLicenseRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnDriversPeople_Click(object sender, EventArgs e)
        {
            PeopleDirectoryRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnDrivers_Click(object sender, EventArgs e)
        {
            DriversDirectoryRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            UsersManagementRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnServiceFees_Click(object sender, EventArgs e)
        {
            ServiceFeesRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnAuditLogs_Click(object sender, EventArgs e)
        {
            AuditLogsRequested?.Invoke(this, EventArgs.Empty);
        }

        private void pnlUserProfile_Click(object sender, EventArgs e)
        {
            if (!_isAdmin)
                return;

            AccountSettingsRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LogoutRequested?.Invoke(this, EventArgs.Empty);
        }

        // --- Top Bar History Navigation (Back / Next / Refresh) ---

        private void btnNavBack_Click(object sender, EventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnNavForward_Click(object sender, EventArgs e)
        {
            ForwardRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnNavRefresh_Click(object sender, EventArgs e)
        {
            RefreshRequested?.Invoke(this, EventArgs.Empty);
        }

        public void SetCurrentUserProfile(string displayName, string roleText, string initials)
        {
            lblCurrentUserName.Text = displayName;
            lblCurrentUserRole.Text = roleText;
            _avatarInitials = string.IsNullOrWhiteSpace(initials) ? "AA" : initials.Trim();
            btnUserAvatar.Text = string.Empty;
            btnUserAvatar.Invalidate();
        }

        public void ApplyRolePermissions(bool isAdmin)
        {
            _isAdmin = isAdmin;

            lblNavSection4.Visible = isAdmin;
            btnUsers.Visible = isAdmin;
            btnServiceFees.Visible = isAdmin;
            btnAuditLogs.Visible = isAdmin;

            Cursor profileCursor = isAdmin ? Cursors.Hand : Cursors.Default;
            pnlUserProfile.Cursor = profileCursor;
            btnUserAvatar.Cursor = profileCursor;
            lblCurrentUserName.Cursor = profileCursor;
            lblCurrentUserRole.Cursor = profileCursor;

            string? profileTip = isAdmin ? "Account Settings" : null;
            _toolTip.SetToolTip(pnlUserProfile, profileTip);
            _toolTip.SetToolTip(btnUserAvatar, profileTip);
            _toolTip.SetToolTip(lblCurrentUserName, profileTip);
            _toolTip.SetToolTip(lblCurrentUserRole, profileTip);
        }

        public void UpdateNavigationButtons(bool canGoBack, bool canGoForward)
        {
            btnNavBack.Enabled = canGoBack;
            btnNavForward.Enabled = canGoForward;
            btnNavBack.Invalidate();
            btnNavForward.Invalidate();
        }

        public void SetApiConnectionStatus(bool isOnline)
        {
            if (IsDisposed)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => SetApiConnectionStatus(isOnline)));
                return;
            }

            _isApiOnline = isOnline;
            if (isOnline)
            {
                lblTopStatus.Text = "Online";
                lblTopStatus.ForeColor = Color.FromArgb(15, 118, 110);
                pnlStatusClock.FillColor = Color.FromArgb(248, 250, 252);
                pnlStatusClock.BorderColor = Color.FromArgb(226, 232, 240);
                lblApiStatus.Text = "● API connected";
                lblApiStatus.ForeColor = Color.FromArgb(16, 185, 129);
            }
            else
            {
                lblTopStatus.Text = "Offline";
                lblTopStatus.ForeColor = Color.FromArgb(185, 28, 28);
                pnlStatusClock.FillColor = Color.FromArgb(254, 242, 242);
                pnlStatusClock.BorderColor = Color.FromArgb(254, 202, 202);
                lblApiStatus.Text = "● API offline";
                lblApiStatus.ForeColor = Color.FromArgb(239, 68, 68);
            }

            pnlStatusDot.Invalidate();
        }

        private void UpdateShiftClock()
        {
            string formatted = DateTime.Now.ToString("ddd, MMM d  ·  h:mm tt", CultureInfo.InvariantCulture);
            if (!string.Equals(lblShiftClock.Text, formatted, StringComparison.Ordinal))
                lblShiftClock.Text = formatted;
        }

        private void pnlStatusDot_Paint(object? sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color dotColor = _isApiOnline
                ? Color.FromArgb(16, 185, 129)
                : Color.FromArgb(239, 68, 68);
            using var brush = new SolidBrush(dotColor);
            e.Graphics.FillEllipse(brush, 1f, 1f, 8f, 8f);
        }

        public void SyncActivePage(Type presenterType)
        {
            if (presenterType == typeof(DashboardPresenter))
            {
                SelectNavigationButton(btnDashboard, "DVLD  /  OPERATIONS", "Dashboard");
            }
            else if (presenterType == typeof(ApplicationsPresenter))
            {
                SelectNavigationButton(ApplicationsButton, "DVLD  /  OPERATIONS", "Applications");
            }
            else if (presenterType == typeof(NewLocalDrivingLicensePresenter))
            {
                SelectNavigationButton(ApplicationsButton, "DVLD  /  OPERATIONS", "New Application");
            }
            else if (presenterType == typeof(ApplicationDetailPresenter))
            {
                SelectNavigationButton(ApplicationsButton, "DVLD  /  OPERATIONS", "Application Details");
            }
            else if (presenterType == typeof(IssueDrivingLicensePresenter))
            {
                SelectNavigationButton(ApplicationsButton, "DVLD  /  OPERATIONS", "Issue Driving License");
            }
            else if (presenterType == typeof(ManageTestAppointmentsPresenter) ||
                     presenterType == typeof(ListTestAppointmentsPresenter) ||
                     presenterType == typeof(ScheduleTestPresenter) ||
                     presenterType == typeof(RecordTestResultPresenter))
            {
                SelectNavigationButton(btnTestAppointments, "DVLD  /  OPERATIONS", "Test Appointments");
            }
            else if (presenterType == typeof(RenewLicensePresenter))
            {
                SelectNavigationButton(btnRenewLicense, "DVLD  /  LICENSE SERVICES", "Renew License");
            }
            else if (presenterType == typeof(ReplaceLicensePresenter))
            {
                SelectNavigationButton(btnReplaceLicense, "DVLD  /  LICENSE SERVICES", "Replace License");
            }
            else if (presenterType == typeof(DetainReleaseLicensePresenter))
            {
                SelectNavigationButton(btnDetainRelease, "DVLD  /  LICENSE SERVICES", "Detain & Release");
            }
            else if (presenterType == typeof(InternationalPermitPresenter))
            {
                SelectNavigationButton(btnInternationalLicense, "DVLD  /  LICENSE SERVICES", "International Permit");
            }
            else if (presenterType == typeof(PeoplePresenter))
            {
                SelectNavigationButton(btnDriversPeople, "DVLD  /  DIRECTORIES", "People");
            }
            else if (presenterType == typeof(DriversPresenter) ||
                     presenterType == typeof(LicenseHistoryPresenter))
            {
                SelectNavigationButton(btnDrivers, "DVLD  /  DIRECTORIES", "Drivers");
            }
            else if (presenterType == typeof(UsersPresenter))
            {
                SelectNavigationButton(btnUsers, "DVLD  /  ADMINISTRATION", "Users Management");
            }
            else if (presenterType == typeof(SettingsPresenter))
            {
                lblPageSubtitle.Text = "DVLD  /  ACCOUNT";
                lblPageTitle.Text = "Settings";
                ResetAllSidebarButtons();
            }
            else if (presenterType == typeof(ServiceFeesPresenter))
            {
                SelectNavigationButton(btnServiceFees, "DVLD  /  ADMINISTRATION", "Service Fees & Types");
            }
            else if (presenterType == typeof(AuditLogsPresenter))
            {
                SelectNavigationButton(btnAuditLogs, "DVLD  /  ADMINISTRATION", "Audit Logs");
            }
        }

        // --- Crisp Vector Icon Painting (`<`, `>`, and `↻` with dot) ---

        private void btnNavBack_Paint(object sender, PaintEventArgs e)
        {
            DrawChevronIcon(e.Graphics, btnNavBack.ClientRectangle, isLeft: true, btnNavBack.Enabled);
        }

        private void btnNavForward_Paint(object sender, PaintEventArgs e)
        {
            DrawChevronIcon(e.Graphics, btnNavForward.ClientRectangle, isLeft: false, btnNavForward.Enabled);
        }

        private void btnNavRefresh_Paint(object sender, PaintEventArgs e)
        {
            DrawRefreshIcon(e.Graphics, btnNavRefresh.ClientRectangle);
        }

        private static void DrawChevronIcon(Graphics g, Rectangle bounds, bool isLeft, bool enabled)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color iconColor = enabled
                ? Color.FromArgb(30, 41, 59)    // Active slate
                : Color.FromArgb(186, 198, 213); // Muted disabled gray

            using var pen = new Pen(iconColor, 2.0f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };

            float cx = bounds.Width / 2f;
            float cy = bounds.Height / 2f;
            float dx = 3.0f;
            float dy = 5.5f;

            if (isLeft)
            {
                g.DrawLines(pen, new[]
                {
                    new PointF(cx + dx, cy - dy),
                    new PointF(cx - dx, cy),
                    new PointF(cx + dx, cy + dy)
                });
            }
            else
            {
                g.DrawLines(pen, new[]
                {
                    new PointF(cx - dx, cy - dy),
                    new PointF(cx + dx, cy),
                    new PointF(cx - dx, cy + dy)
                });
            }
        }

        private static void DrawRefreshIcon(Graphics g, Rectangle bounds)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color iconColor = Color.FromArgb(30, 41, 59);

            using var pen = new Pen(iconColor, 1.85f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round
            };
            using var brush = new SolidBrush(iconColor);

            float cx = bounds.Width / 2f;
            float cy = bounds.Height / 2f;
            float r = 6.2f;
            var arcRect = new RectangleF(cx - r, cy - r, r * 2, r * 2);

            // Circular arc with a small gap on the bottom-right, matching the reference icon
            g.DrawArc(pen, arcRect, 45f, 300f);

            // Solid dot at the end of the arc (around 345 degrees / 3 o'clock)
            double angleRad = -15.0 * Math.PI / 180.0;
            float dotX = cx + (float)(r * Math.Cos(angleRad));
            float dotY = cy + (float)(r * Math.Sin(angleRad));
            float dotRadius = 2.2f;
            g.FillEllipse(brush, dotX - dotRadius, dotY - dotRadius, dotRadius * 2, dotRadius * 2);
        }

        // --- Simple UI Helper Methods ---

        private void SelectNavigationButton(Guna2Button selectedButton, string sectionText, string pageTitle)
        {
            // 1. Update top header text
            lblPageSubtitle.Text = sectionText;
            lblPageTitle.Text = pageTitle;

            // 2. Reset all sidebar buttons to default (inactive) style
            ResetAllSidebarButtons();

            // 3. Highlight the clicked button as active with Arctic Teal fill + live left indicator
            _activeSidebarButton = selectedButton;
            selectedButton.FillColor = UITheme.NavItemActiveFill;
            selectedButton.ForeColor = UITheme.NavItemActiveFore;
            selectedButton.Invalidate();
        }

        private void ResetAllSidebarButtons()
        {
            _activeSidebarButton = null;
            ResetButtonStyle(btnDashboard);
            ResetButtonStyle(ApplicationsButton);
            ResetButtonStyle(btnTestAppointments);
            ResetButtonStyle(btnRenewLicense);
            ResetButtonStyle(btnReplaceLicense);
            ResetButtonStyle(btnDetainRelease);
            ResetButtonStyle(btnInternationalLicense);
            ResetButtonStyle(btnDriversPeople);
            ResetButtonStyle(btnDrivers);
            ResetButtonStyle(btnUsers);
            ResetButtonStyle(btnServiceFees);
            ResetButtonStyle(btnAuditLogs);
        }

        private void ResetButtonStyle(Guna2Button button)
        {
            button.FillColor = Color.Transparent;
            button.ForeColor = UITheme.NavItemMuted;
            button.Invalidate();
        }

        public bool ConfirmSignOut()
        {
            return ConfirmDialog.Confirm(
                this,
                "Sign Out of DVLD",
                "You will be returned to the sign-in screen. Any unsaved work on open pages will be lost.",
                confirmText: "Sign Out",
                cancelText: "Stay Signed In",
                tone: ConfirmDialogTone.Warning);
        }

        public void RunOnUiThread(Action action)
        {
            if (IsDisposed)
                return;

            if (InvokeRequired)
                BeginInvoke(action);
            else
                action();
        }

        public void ShowSessionExpiredAlert()
        {
            if (IsDisposed)
                return;

            ConfirmDialog.Alert(
                this,
                "Session Expired",
                "Your operator session has expired for security reasons. Please sign in again to continue.",
                okText: "Return to Sign In",
                tone: ConfirmDialogTone.Warning);
        }

        public void CloseView()
        {
            if (!IsDisposed)
                Close();
        }
    }
}
