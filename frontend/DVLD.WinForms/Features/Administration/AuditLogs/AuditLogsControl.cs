#nullable enable
using DVLD.Contracts.Administration;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Helpers;
using DVLD.WinForms.Shared.Notifications;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Administration.AuditLogs
{
    public partial class AuditLogsControl : UserControl, IAuditLogsView
    {
        private const int DefaultDateRangeDays = 7;
        private readonly ScreenStateComponent _screenState;

        public event EventHandler? LoadRequested;
        public event EventHandler<int>? PageRequested;
        public event EventHandler? SearchOrFilterChanged;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SearchTerm => filterBar.SearchText;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedFilterIndex => filterBar.SelectedFilterIndex;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime FromDate => filterBar.FromDate;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime ToDate => filterBar.ToDate;

        public AuditLogsControl()
        {
            InitializeComponent();
            DoubleBuffered = true;
            DataGridViewUIHelper.AttachSmoothRowHover(auditGrid, UITheme.HoverRowBg, Color.White, Color.FromArgb(250, 252, 255));

            filterBar.SetFilterItems("All Outcomes", "Success", "Failed");
            filterBar.SetDateRange(DateTime.Today.AddDays(-(DefaultDateRangeDays - 1)), DateTime.Today);

            filterBar.SearchChanged += (_, _) => SearchOrFilterChanged?.Invoke(this, EventArgs.Empty);
            filterBar.FilterChanged += (_, _) => SearchOrFilterChanged?.Invoke(this, EventArgs.Empty);
            filterBar.DateRangeChanged += (_, _) => SearchOrFilterChanged?.Invoke(this, EventArgs.Empty);
            filterBar.PreferredBarHeightChanged += (_, _) => ApplyFilterBarHeight();
            filterBar.PrimaryActionClicked += (_, _) => LoadRequested?.Invoke(this, EventArgs.Empty);
            paginationBar.PageRequested += (_, page) => PageRequested?.Invoke(this, page);
            auditGrid.SelectionChanged += OnSelectionChanged;
            auditGrid.CellPainting += OnCellPainting;

            ApplyFilterBarHeight();

            _screenState = new ScreenStateComponent(this)
                .UsePagination(paginationBar);
        }

        private void AuditLogsControl_Load(object? sender, EventArgs e)
        {
            filterBar.SetDateRange(DateTime.Today.AddDays(-(DefaultDateRangeDays - 1)), DateTime.Today);
            LoadRequested?.Invoke(this, EventArgs.Empty);
        }

        private void ApplyFilterBarHeight()
        {
            pageLayout.RowStyles[pageLayout.GetRow(filterBar)].Height = filterBar.PreferredBarHeight;
        }

        public void DisplayItems(IEnumerable<AuditLogItemDto> logs)
        {
            var items = logs?.ToList() ?? [];
            auditGrid.SuspendLayout();
            try
            {
                auditGrid.Rows.Clear();

                foreach (var entry in items)
                {
                    int rowIndex = auditGrid.Rows.Add();
                    var row = auditGrid.Rows[rowIndex];
                    row.Tag = entry;
                    row.Cells[colLogId.Name].Value = entry.LogId;
                    row.Cells[colTimestamp.Name].Value = DateTime.SpecifyKind(entry.Timestamp, DateTimeKind.Utc).ToLocalTime();
                    row.Cells[colUsername.Name].Value = entry.Username;
                    row.Cells[colRole.Name].Value = entry.Role;
                    row.Cells[colOperation.Name].Value = entry.Operation;
                    row.Cells[colTargetEntity.Name].Value = entry.TargetEntity;
                    row.Cells[colStatus.Name].Value = entry.Status;
                }
            }
            finally
            {
                auditGrid.ResumeLayout();
            }

            lblEmptyState.Visible = auditGrid.Rows.Count == 0;
            if (auditGrid.Rows.Count > 0)
                auditGrid.Rows[0].Selected = true;
            else
                lblDetailValue.Text = "No audit log entries match the current filter.";
        }

        public void DisplayPagination(int pageNumber, int totalPages, int totalCount)
        {
            paginationBar.DisplayPagination(pageNumber, totalPages, totalCount, auditGrid.Rows.Count, "events");
            filterBar.CountText = $"{totalCount} {(totalCount == 1 ? "event" : "events")}";
        }

        public void SetSourceBanner(string title, string description, HeaderBadgeTone tone)
        {
            statusBanner.SetBanner(title, description, tone);
        }

        public void SetLoading(bool isLoading) => _screenState.SetLoading(isLoading);

        public void ShowError(string message)
        {
            if (FindForm() is { } form)
                Notifier.ShowError(form, message);
        }

        private void OnSelectionChanged(object? sender, EventArgs e)
        {
            if (auditGrid.SelectedRows.Count == 0)
            {
                lblDetailValue.Text = auditGrid.Rows.Count == 0
                    ? "No audit log entries match the current filter."
                    : "Select any audit event row above to inspect detailed payload notes.";
                return;
            }

            if (auditGrid.SelectedRows[0].Tag is AuditLogItemDto item)
            {
                string summary = string.IsNullOrWhiteSpace(item.Details)
                    ? $"{item.Operation} on {item.TargetEntity} by {item.Username} ({item.Status})"
                    : item.Details;

                if (!string.IsNullOrWhiteSpace(item.FailureReason) &&
                    !string.Equals(item.FailureReason.Trim(), item.Details?.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    summary += $" • Reason: {item.FailureReason}";
                }

                lblDetailValue.Text = summary;
            }
        }

        private void OnCellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (auditGrid.Columns[e.ColumnIndex].Name == colStatus.Name)
                DataGridViewUIHelper.DrawStatusBadge(e);
        }
    }
}
