using DVLD.Contracts.LocalLicenseApplications;
using DVLD.WinForms.Shared.Helpers;
using DVLD.WinForms.Shared.Notifications;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Dashboard
{
    public partial class DashboardControl : UserControl, IDashboardView
    {
        public event EventHandler? LoadRequested;
        public event EventHandler? ViewAllApplicationsRequested;
        public event EventHandler<int>? OpenApplicationDetailsRequested;

        private readonly Font _avatarFont = new Font("Segoe UI Semibold", 8F);
        private readonly Font _nameFont = new Font("Segoe UI Semibold", 9F);
        private readonly Font _progressFont = new Font("Segoe UI Semibold", 8.75F);

        public DashboardControl()
        {
            DoubleBuffered = true;
            InitializeComponent();
            InitializeDashboardAccents();
            ConfigureGridFormatting();
        }

        private void InitializeDashboardAccents()
        {
            pnlWelcomeBanner.Paint += (_, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var brush = new SolidBrush(Color.FromArgb(20, 184, 166));
                e.Graphics.FillRectangle(brush, 16, pnlWelcomeBanner.Height - 3, Math.Max(0, pnlWelcomeBanner.Width - 32), 3);
            };

            AttachKpiAccent(cardKpiTotal, Color.FromArgb(13, 148, 136), Color.FromArgb(153, 246, 228));
            AttachKpiAccent(cardKpiPending, Color.FromArgb(217, 119, 6), Color.FromArgb(253, 230, 138));
            AttachKpiAccent(cardKpiCompleted, Color.FromArgb(5, 150, 105), Color.FromArgb(167, 243, 208));
            AttachKpiAccent(cardKpiUsers, Color.FromArgb(2, 132, 199), Color.FromArgb(186, 230, 253));
        }

        private static void AttachKpiAccent(Guna.UI2.WinForms.Guna2Panel card, Color stripeColor, Color hoverBorderColor)
        {
            Color restBorder = card.BorderColor;
            card.Paint += (_, e) =>
            {
                using var brush = new SolidBrush(stripeColor);
                e.Graphics.FillRectangle(brush, 18, 1, Math.Max(0, card.Width - 36), 3);
            };

            void OnEnter(object? s, EventArgs e) => card.BorderColor = hoverBorderColor;
            void OnLeave(object? s, EventArgs e)
            {
                if (!card.ClientRectangle.Contains(card.PointToClient(Cursor.Position)))
                    card.BorderColor = restBorder;
            }

            card.MouseEnter += OnEnter;
            card.MouseLeave += OnLeave;
            foreach (Control child in card.Controls)
            {
                child.MouseEnter += OnEnter;
                child.MouseLeave += OnLeave;
            }
        }

        private void ConfigureGridFormatting()
        {
            colLocalId.DefaultCellStyle.Format = "\\#0";
            colLocalId.DefaultCellStyle.ForeColor = UITheme.MutedInk;

            colApplicationDate.DefaultCellStyle.Format = "MMM dd, yyyy";
            colApplicationDate.DefaultCellStyle.ForeColor = UITheme.MutedInk;

            dgvRecentApps.CellPainting += DgvRecentApps_CellPainting;
            DataGridViewUIHelper.AttachSmoothRowHover(dgvRecentApps, UITheme.RowHoverSubtle, Color.White);
            pnlRecentGridWrap.SizeChanged += (_, _) => CenterEmptyLabel();
            Disposed += (_, _) =>
            {
                _avatarFont.Dispose();
                _nameFont.Dispose();
                _progressFont.Dispose();
            };
        }

        private void DashboardControl_Load(object? sender, EventArgs e)
        {
            LoadRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnViewAllApps_Click(object? sender, EventArgs e)
            => ViewAllApplicationsRequested?.Invoke(this, EventArgs.Empty);

        private void dgvRecentApps_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvRecentApps.Rows.Count)
                return;

            var value = dgvRecentApps.Rows[e.RowIndex].Cells["colLocalId"].Value;
            if (value != null && int.TryParse(value.ToString(), out int localId) && localId > 0)
            {
                OpenApplicationDetailsRequested?.Invoke(this, localId);
            }
        }

        // --- IDashboardView Implementation ---

        public void SetWelcomeHeader(string displayName, string roleText, string currentDateText)
        {
            string safeName = string.IsNullOrWhiteSpace(displayName) ? "Administrator" : displayName.Trim();
            lblWelcomeTitle.Text = $"Welcome back, {safeName}";
            lblWelcomeSubtitle.Text = "Live overview of driving license applications, examination stages, and daily operations.";
            lblRoleBadge.Text = $"● {roleText}";
            lblDateBadge.Text = currentDateText;
        }

        public void SetKpiMetrics(int totalApplications, int pendingApplications, int completedApplications, int activeUsers)
        {
            lblKpiValTotal.Text = totalApplications.ToString("N0");
            lblKpiValPending.Text = pendingApplications.ToString("N0");
            lblKpiValCompleted.Text = completedApplications.ToString("N0");
            lblKpiValUsers.Text = activeUsers.ToString("N0");
        }

        public void SetPipelineOverview(int awaitingVision, int awaitingWritten, int awaitingStreet, int readyToIssue)
        {
            lblVisionCount.Text = $"{awaitingVision:N0} waiting";
            lblWrittenCount.Text = $"{awaitingWritten:N0} waiting";
            lblStreetCount.Text = $"{awaitingStreet:N0} waiting";
            lblReadyIssueCount.Text = $"{readyToIssue:N0} ready";
        }

        public void SetDepartmentOverview(int cancelledApplications, string completionRateText, string topLicenseClass)
        {
            lblCompletionRate.Text = string.IsNullOrWhiteSpace(completionRateText) ? "0%" : completionRateText;
            lblCancelledCount.Text = $"{cancelledApplications:N0} cancelled";
            lblTopClass.Text = string.IsNullOrWhiteSpace(topLicenseClass) ? "—" : topLicenseClass;
        }

        public void DisplayRecentApplications(IEnumerable<GetAllLocalApplicationsResponse> applications)
        {
            dgvRecentApps.SuspendLayout();
            try
            {
                dgvRecentApps.Rows.Clear();

                foreach (var app in applications)
                {
                    int rowIndex = dgvRecentApps.Rows.Add();
                    var row = dgvRecentApps.Rows[rowIndex];
                    row.Cells["colLocalId"].Value = app.LocalApplicationId;
                    row.Cells["colFullName"].Value = app.FullName;
                    row.Cells["colDrivingClass"].Value = app.DrivingClass;
                    row.Cells["colApplicationDate"].Value = app.ApplicationDate;
                    row.Cells["colStatus"].Value = app.StatusName;
                    row.Cells["colPassedTest"].Value = $"{app.PassedTest}/3";
                    row.Cells["colPassedTestId"].Value = app.PassedTest;
                }

                if (dgvRecentApps.Rows.Count == 0)
                {
                    lblRecentEmpty.Text = "No recent applications found.";
                    lblRecentEmpty.ForeColor = UITheme.MutedInk;
                    lblRecentEmpty.Visible = true;
                    CenterEmptyLabel();
                }
                else
                {
                    lblRecentEmpty.Visible = false;
                    dgvRecentApps.ClearSelection();
                }
            }
            finally
            {
                dgvRecentApps.ResumeLayout();
            }
        }

        public void SetLoading(bool isLoading)
        {
            if (isLoading && dgvRecentApps.Rows.Count == 0)
            {
                lblRecentEmpty.Text = "Loading recent applications...";
                lblRecentEmpty.ForeColor = UITheme.MutedInk;
                lblRecentEmpty.Visible = true;
                CenterEmptyLabel();
            }
            else if (!isLoading && dgvRecentApps.Rows.Count > 0)
            {
                lblRecentEmpty.Visible = false;
            }
        }

        public void ShowError(string message)
        {
            lblRecentEmpty.Text = string.IsNullOrWhiteSpace(message)
                ? "Unable to load recent applications."
                : message;
            lblRecentEmpty.ForeColor = UITheme.DangerText;
            lblRecentEmpty.Visible = true;
            CenterEmptyLabel();
            if (FindForm() is { } form)
                Notifier.ShowError(form, lblRecentEmpty.Text);
        }

        private void CenterEmptyLabel()
        {
            lblRecentEmpty.Location = new Point(
                Math.Max(0, (pnlRecentGridWrap.ClientSize.Width - lblRecentEmpty.Width) / 2),
                Math.Max(0, (pnlRecentGridWrap.ClientSize.Height - lblRecentEmpty.Height) / 2));
        }

        // --- Custom Cell Painting ---

        private void DgvRecentApps_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics is null || e.Value is null)
                return;

            string column = dgvRecentApps.Columns[e.ColumnIndex].Name;
            if (column == "colStatus")
            {
                DataGridViewUIHelper.DrawStatusBadge(e);
                return;
            }

            if (column != "colFullName" && column != "colPassedTest")
                return;

            e.Handled = true;
            e.PaintBackground(e.CellBounds, true);
            e.Paint(e.ClipBounds, DataGridViewPaintParts.Border);

            var state = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(e.CellBounds, CombineMode.Intersect);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                int x = e.CellBounds.X + 10;
                int middle = e.CellBounds.Y + e.CellBounds.Height / 2;
                string text = e.Value.ToString() ?? string.Empty;

                if (column == "colFullName")
                {
                    PaintApplicantCell(e.Graphics, e.CellBounds, x, middle, text);
                }
                else
                {
                    int.TryParse(dgvRecentApps.Rows[e.RowIndex].Cells["colPassedTestId"].Value?.ToString(), out int passed);
                    Color badgeColor = passed >= 3 ? UITheme.SuccessText : UITheme.BodyInk;
                    TextRenderer.DrawText(e.Graphics, text, _progressFont,
                        new Rectangle(x, e.CellBounds.Y, Math.Max(0, e.CellBounds.Width - 14), e.CellBounds.Height),
                        badgeColor, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                }
            }
            finally
            {
                e.Graphics.Restore(state);
            }
        }

        private void PaintApplicantCell(Graphics g, Rectangle cell, int x, int middle, string name)
        {
            const int size = 28;
            var (back, fore) = UITheme.AvatarPalette[(uint)name.GetHashCode() % (uint)UITheme.AvatarPalette.Length];
            var circle = new Rectangle(x, middle - size / 2, size, size);

            g.FillEllipse(DataGridViewUIHelper.GetCachedBrush(back), circle);

            TextRenderer.DrawText(g, DataGridViewUIHelper.ExtractInitials(name), _avatarFont, circle, fore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            var textBounds = new Rectangle(circle.Right + 8, cell.Y, Math.Max(0, cell.Right - circle.Right - 12), cell.Height);
            TextRenderer.DrawText(g, name, _nameFont, textBounds, UITheme.HeadingInk,
                TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }
}
