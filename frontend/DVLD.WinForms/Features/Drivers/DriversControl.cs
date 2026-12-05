#nullable enable
using DVLD.Contracts.Drivers;
using DVLD.WinForms.Shared.Helpers;
using DVLD.WinForms.Shared.Notifications;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Drivers
{
    public partial class DriversControl : UserControl, IDriversView
    {
        private static readonly Font ActiveBadgeFont = new("Segoe UI Semibold", 8.25F, FontStyle.Bold);

        private readonly ScreenStateComponent _screenState;

        public event EventHandler? LoadRequested;
        public event EventHandler? RefreshRequested;
        public event EventHandler<int>? PageRequested;
        public event EventHandler? SearchOrFilterChanged;
        public event EventHandler<int>? ViewPersonRequested;
        public event EventHandler<int>? ViewLicenseHistoryRequested;

        public string SearchTerm => filterBar.SearchText;
        public int SelectedFilterIndex => filterBar.SelectedFilterIndex;

        public DriversControl()
        {
            InitializeComponent();
            filterBar.SetFilterItems("All Drivers", "With Active Licenses", "No Active Licenses");

            filterBar.SearchChanged += (_, _) => SearchOrFilterChanged?.Invoke(this, EventArgs.Empty);
            filterBar.FilterChanged += (_, _) => SearchOrFilterChanged?.Invoke(this, EventArgs.Empty);
            filterBar.PrimaryActionClicked += (_, _) => RefreshRequested?.Invoke(this, EventArgs.Empty);
            paginationBar.PageRequested += (_, page) => PageRequested?.Invoke(this, page);
            driversGrid.CellContentClick += OnGridCellContentClick;
            driversGrid.CellDoubleClick += OnGridCellDoubleClick;
            driversGrid.CellPainting += OnGridCellPainting;
            driversGrid.KeyDown += OnGridKeyDown;

            DataGridViewUIHelper.AttachSmoothRowHover(
                driversGrid,
                UITheme.HoverRowBg,
                Color.White,
                UITheme.RowHoverSubtle);

            _screenState = new ScreenStateComponent(this)
                .UsePagination(paginationBar)
                .OnLoadingChanged(isLoading =>
                {
                    filterBar.PrimaryButtonEnabled = !isLoading;
                    if (isLoading && driversGrid.Rows.Count == 0)
                    {
                        lblEmptyState.Text = "Loading drivers…";
                        lblEmptyState.Visible = true;
                    }
                });
        }

        private void DriversControl_Load(object? sender, EventArgs e)
        {
            LoadRequested?.Invoke(this, EventArgs.Empty);
        }

        public void DisplayItems(IEnumerable<DriversListResponse> drivers)
        {
            driversGrid.SuspendLayout();
            try
            {
                driversGrid.Rows.Clear();
                if (drivers is not null)
                {
                    foreach (var driver in drivers)
                    {
                        int rowIndex = driversGrid.Rows.Add();
                        var row = driversGrid.Rows[rowIndex];
                        row.Cells["DriverId"].Value = driver.DriverId;
                        row.Cells["PersonId"].Value = driver.PersonId;
                        row.Cells["NationalNo"].Value = driver.NationNo;
                        row.Cells["FullName"].Value = driver.FullName;
                        row.Cells["CreateDate"].Value = driver.CreateDate;
                        row.Cells["ActiveLicenses"].Value = driver.ActiveLicenses;
                    }
                }

                bool hasRows = driversGrid.Rows.Count > 0;
                bool hasActiveFilter = !string.IsNullOrWhiteSpace(filterBar.SearchText) || filterBar.SelectedFilterIndex > 0;
                lblEmptyState.Text = !hasRows
                    ? (hasActiveFilter ? "No drivers match the current search filter." : "No drivers registered yet.")
                    : string.Empty;
                lblEmptyState.Visible = !hasRows;
                driversGrid.ClearSelection();
            }
            finally
            {
                driversGrid.ResumeLayout();
            }
        }

        public void DisplayPagination(int pageNumber, int totalPages, int totalCount)
        {
            paginationBar.DisplayPagination(pageNumber, totalPages, totalCount, driversGrid.Rows.Count, "drivers");
            filterBar.CountText = $"{totalCount} {(totalCount == 1 ? "driver" : "drivers")}";
        }

        public void SetLoading(bool isLoading) => _screenState.SetLoading(isLoading);

        public void ShowError(string message)
        {
            if (driversGrid.Rows.Count == 0)
            {
                lblEmptyState.Text = message;
                lblEmptyState.Visible = true;
            }

            Notifier.ShowError(this, message);
        }

        private void OnGridKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5 && !_screenState.IsLoading)
            {
                e.Handled = true;
                RefreshRequested?.Invoke(this, EventArgs.Empty);
                return;
            }

            if (e.KeyCode == Keys.Enter && !_screenState.IsLoading && driversGrid.SelectedRows.Count > 0)
            {
                if (int.TryParse(driversGrid.SelectedRows[0].Cells["PersonId"].Value?.ToString(), out int personId) && personId > 0)
                {
                    e.Handled = true;
                    ViewLicenseHistoryRequested?.Invoke(this, personId);
                }
            }
        }

        private void OnGridCellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (_screenState.IsLoading || e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string colName = driversGrid.Columns[e.ColumnIndex].Name;
            if (colName != "ViewPerson" && colName != "ViewHistory")
                return;

            if (!int.TryParse(driversGrid.Rows[e.RowIndex].Cells["PersonId"].Value?.ToString(), out int personId) || personId <= 0)
                return;

            if (colName == "ViewPerson")
                ViewPersonRequested?.Invoke(this, personId);
            else
                ViewLicenseHistoryRequested?.Invoke(this, personId);
        }

        private void OnGridCellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics is null)
                return;

            string colName = driversGrid.Columns[e.ColumnIndex].Name;
            if (colName == "FullName")
            {
                DataGridViewUIHelper.DrawAvatarAndName(e);
                return;
            }

            if (colName == "ActiveLicenses")
            {
                e.Handled = true;
                e.PaintBackground(e.CellBounds, true);
                e.Paint(e.ClipBounds, DataGridViewPaintParts.Border);

                _ = int.TryParse(e.Value?.ToString(), out int count);
                bool hasActive = count > 0;
                Color bgColor = hasActive ? UITheme.SuccessBg : UITheme.NeutralBg;
                Color fgColor = hasActive ? UITheme.SuccessText : UITheme.NeutralText;
                string label = hasActive ? $"{count} active" : "0 active";

                var state = e.Graphics.Save();
                try
                {
                    e.Graphics.SetClip(e.CellBounds, CombineMode.Intersect);
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    int measured = TextRenderer.MeasureText(
                        e.Graphics,
                        label,
                        ActiveBadgeFont,
                        Size.Empty,
                        TextFormatFlags.NoPrefix).Width;
                    const int pillHeight = 24;
                    int pillWidth = Math.Min(Math.Max(24, e.CellBounds.Width - 16), Math.Max(74, measured + 26));
                    if (pillWidth < 24)
                        return;

                    int x = e.CellBounds.X + 10;
                    int y = e.CellBounds.Y + (e.CellBounds.Height - pillHeight) / 2;
                    var pillRect = new Rectangle(x, y, pillWidth, pillHeight);

                    using (var path = DataGridViewUIHelper.CreateRoundedPath(pillRect, 11))
                        e.Graphics.FillPath(DataGridViewUIHelper.GetCachedBrush(bgColor), path);

                    e.Graphics.FillEllipse(DataGridViewUIHelper.GetCachedBrush(fgColor), x + 8, y + 9, 6, 6);

                    TextRenderer.DrawText(
                        e.Graphics,
                        label,
                        ActiveBadgeFont,
                        new Rectangle(x + 20, y, Math.Max(0, pillWidth - 24), pillHeight),
                        fgColor,
                        TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                }
                finally
                {
                    e.Graphics.Restore(state);
                }
            }
        }

        private void OnGridCellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (_screenState.IsLoading || e.RowIndex < 0)
                return;

            if (int.TryParse(driversGrid.Rows[e.RowIndex].Cells["PersonId"].Value?.ToString(), out int personId) && personId > 0)
                ViewLicenseHistoryRequested?.Invoke(this, personId);
        }
    }
}
