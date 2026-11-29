#nullable enable
using DVLD.Contracts.Persons;
using DVLD.WinForms.Features.Persons.Detail;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Helpers;
using DVLD.WinForms.Shared.Notifications;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Licenses.LicenseHistory;

public partial class LicenseHistoryControl : UserControl, ILicenseHistoryView
{
    private static readonly Color Ink = UITheme.HeadingInk;
    private static readonly Color SecondaryInk = UITheme.MutedInk;
    private static readonly Color PrimaryBlue = UITheme.PrimaryBlue;
    private static readonly Color SoftBlueBack = Color.FromArgb(240, 253, 250);
    private static readonly Color SoftBlueBorder = UITheme.InfoBorder;
    private static readonly Color Outline = UITheme.SubtleBorder;
    private static readonly Color RowHover = UITheme.InputSurface;
    private static readonly Font TabActiveFont = new("Segoe UI Semibold", 9F, FontStyle.Bold);
    private static readonly Font TabInactiveFont = new("Segoe UI Semibold", 9F, FontStyle.Regular);

    private static readonly Pen ToolbarBorderPen = new(Outline);
    private static readonly Pen ActionPillDefaultPen = new(SoftBlueBorder, 1);
    private static readonly Pen ActionPillHoverPen = new(PrimaryBlue, 1);

    private readonly GridCellFonts _cellFonts = new();
    private int _hoveredLocalRow = -1;
    private int _hoveredLocalCol = -1;
    private int _hoveredIntlRow = -1;
    private int _hoveredIntlCol = -1;
    private int _localTotalCount;
    private int _intlTotalCount;

    public event EventHandler<int>? ViewLocalLicenseRequested;
    public event EventHandler<int>? ViewInternationalLicenseRequested;
    public event EventHandler<int>? LocalPageRequested;
    public event EventHandler<int>? InternationalPageRequested;
    public event EventHandler? FilterChanged;
    public event EventHandler? CloseRequested;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public PersonDetailControl PersonCard => personDetails;

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string FilterText => txtFilterHistory.Text.Trim();

    public LicenseHistoryControl()
    {
        InitializeComponent();
        DoubleBuffered = true;
        ConfigureStyling();
        WireEvents();
        SwitchTab(showLocal: true);
        RefreshEmptyStates();
    }

    private void ConfigureStyling()
    {
        using var iconPath = new GraphicsPath();
        iconPath.AddEllipse(0, 0, hintIcon.Width, hintIcon.Height);
        hintIcon.Region = new Region(iconPath);

        txtFilterHistory.IconLeft = Properties.Resources.icons8_search_32;
        txtFilterHistory.IconLeftSize = new Size(16, 16);
        txtFilterHistory.TextOffset = new Point(0, 0);

        historyToolbar.Paint += PaintToolbarBottomBorder;
    }

    private void WireEvents()
    {
        ConfigureGridInteractions(localGrid, isLocal: true);
        ConfigureGridInteractions(internationalGrid, isLocal: false);

        btnLocalTab.Click += (_, _) => SwitchTab(showLocal: true);
        btnInternationalTab.Click += (_, _) => SwitchTab(showLocal: false);
        txtFilterHistory.TextChanged += (_, _) => FilterChanged?.Invoke(this, EventArgs.Empty);

        localPaginationBar.PageRequested += (_, page) => LocalPageRequested?.Invoke(this, page);
        internationalPaginationBar.PageRequested += (_, page) => InternationalPageRequested?.Invoke(this, page);
        pageHeader.BackRequested += (_, _) => CloseRequested?.Invoke(this, EventArgs.Empty);

        Disposed += (_, _) =>
        {
            _cellFonts.Dispose();
            Region? region = hintIcon.Region;
            hintIcon.Region = null;
            region?.Dispose();
        };
    }

    private void SwitchTab(bool showLocal)
    {
        localTab.Visible = showLocal;
        internationalTab.Visible = !showLocal;

        if (showLocal)
            localTab.BringToFront();
        else
            internationalTab.BringToFront();

        StyleTabButton(btnLocalTab, isActive: showLocal);
        StyleTabButton(btnInternationalTab, isActive: !showLocal);
    }

    private static void StyleTabButton(
        Guna.UI2.WinForms.Guna2Button button,
        bool isActive)
    {
        if (isActive)
        {
            button.FillColor = PrimaryBlue;
            button.ForeColor = Color.White;
            button.HoverState.FillColor = UITheme.PrimaryBlueHover;
            button.HoverState.ForeColor = Color.White;
            button.Font = TabActiveFont;
        }
        else
        {
            button.FillColor = Color.Transparent;
            button.ForeColor = SecondaryInk;
            button.HoverState.FillColor = UITheme.InputSurface;
            button.HoverState.ForeColor = Ink;
            button.Font = TabInactiveFont;
        }
    }

    private void ConfigureGridInteractions(DataGridView grid, bool isLocal)
    {
        DataGridViewUIHelper.EnableDoubleBuffering(grid);
        grid.CellPainting += (_, e) => PaintHistoryCell(grid, e, isLocal);

        grid.CellMouseEnter += (_, e) =>
        {
            if (e.RowIndex < 0 || e.RowIndex >= grid.Rows.Count) return;

            if (isLocal)
            {
                _hoveredLocalRow = e.RowIndex;
                _hoveredLocalCol = e.ColumnIndex;
            }
            else
            {
                _hoveredIntlRow = e.RowIndex;
                _hoveredIntlCol = e.ColumnIndex;
            }

            grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = RowHover;
            string colName = e.ColumnIndex >= 0 ? grid.Columns[e.ColumnIndex].Name : string.Empty;
            grid.Cursor = colName == "ViewLicense" ? Cursors.Hand : Cursors.Default;
            grid.InvalidateRow(e.RowIndex);
        };

        grid.CellMouseLeave += (_, e) =>
        {
            if (e.RowIndex < 0 || e.RowIndex >= grid.Rows.Count) return;

            if (isLocal)
            {
                _hoveredLocalRow = -1;
                _hoveredLocalCol = -1;
            }
            else
            {
                _hoveredIntlRow = -1;
                _hoveredIntlCol = -1;
            }

            grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.White;
            grid.Cursor = Cursors.Default;
            grid.InvalidateRow(e.RowIndex);
        };

        grid.CellClick += (_, e) => HandleActionCellTrigger(grid, e, isLocal);
        grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (grid.Columns[e.ColumnIndex].Name == "ViewLicense")
                return;

            RaiseViewLicense(grid, e.RowIndex, isLocal);
        };
    }

    public void DisplayPerson(PersonResponse person)
    {
        ArgumentNullException.ThrowIfNull(person);

        personDetails.PersonInitialized(person);

        pageHeader.BadgeText = "● Driver Loaded";
        pageHeader.BadgeTone = HeaderBadgeTone.Info;

        standingPanel.FillColor = SoftBlueBack;
        standingPanel.BorderColor = SoftBlueBorder;
        lblStandingTitle.ForeColor = UITheme.InfoText;
        lblStandingTitle.Text = "● Driver Profile Loaded";
        lblStandingDesc.ForeColor = UITheme.BodyInk;
        lblStandingDesc.Text = "Review local and international credentials in the tabs below";
    }

    public void DisplayLocalLicenses(IEnumerable<LocalLicenseHistoryRowItem> licenses, string? emptyMessage = null)
    {
        ArgumentNullException.ThrowIfNull(licenses);

        localGrid.SuspendLayout();
        try
        {
            localGrid.DataSource = null;
            localGrid.Rows.Clear();

            foreach (var item in licenses)
            {
                int rowIndex = localGrid.Rows.Add();
                var row = localGrid.Rows[rowIndex];
                row.Cells["LicenseId"].Value = item.LicenseId;
                row.Cells["LocalApplicationId"].Value = item.LocalId;
                row.Cells["LicenseClass"].Value = item.ClassName;
                row.Cells["IssueDate"].Value = item.IssueDate;
                row.Cells["ExpirationDate"].Value = item.ExpirationDate;
                row.Cells["LicenseStatus"].Value = item.StatusLabel;
            }

            localGrid.ClearSelection();
        }
        finally
        {
            localGrid.ResumeLayout();
        }

        RefreshEmptyStates(localEmptyMessage: emptyMessage);
    }

    public void DisplayInternationalLicenses(IEnumerable<InternationalLicenseHistoryRowItem> licenses, string? emptyMessage = null)
    {
        ArgumentNullException.ThrowIfNull(licenses);

        internationalGrid.SuspendLayout();
        try
        {
            internationalGrid.DataSource = null;
            internationalGrid.Rows.Clear();

            foreach (var item in licenses)
            {
                int rowIndex = internationalGrid.Rows.Add();
                var row = internationalGrid.Rows[rowIndex];
                row.Cells["LicenseId"].Value = item.InternationalLicenseId;
                row.Cells["ApplicationId"].Value = item.ApplicationId;
                row.Cells["LocalLicenseId"].Value = item.LicenseId;
                row.Cells["IssueDate"].Value = item.IssueDate;
                row.Cells["ExpirationDate"].Value = item.ExpirationDate;
                row.Cells["LicenseStatus"].Value = item.StatusLabel;
            }

            internationalGrid.ClearSelection();
        }
        finally
        {
            internationalGrid.ResumeLayout();
        }

        RefreshEmptyStates(intlEmptyMessage: emptyMessage);
    }

    public void DisplayLocalPagination(int pageNumber, int totalPages, int totalCount)
    {
        _localTotalCount = Math.Max(0, totalCount);
        localCountValue.Text = Math.Max(_localTotalCount, localGrid.Rows.Count).ToString();

        localPaginationBar.DisplayPagination(
            pageNumber,
            totalPages,
            totalCount,
            localGrid.Rows.Count,
            "local licenses");
    }

    public void DisplayInternationalPagination(int pageNumber, int totalPages, int totalCount)
    {
        _intlTotalCount = Math.Max(0, totalCount);
        internationalCountValue.Text = Math.Max(_intlTotalCount, internationalGrid.Rows.Count).ToString();

        internationalPaginationBar.DisplayPagination(
            pageNumber,
            totalPages,
            totalCount,
            internationalGrid.Rows.Count,
            "international permits");
    }

    public void SetLocalLoading(bool isLoading) => localPaginationBar.SetLoading(isLoading);

    public void SetInternationalLoading(bool isLoading) => internationalPaginationBar.SetLoading(isLoading);

    public void ShowError(string message)
    {
        if (FindForm() is { } form)
            Notifier.ShowError(form, message);
    }

    private void RefreshEmptyStates(string? localEmptyMessage = null, string? intlEmptyMessage = null)
    {
        int localCount = localGrid.Rows.Count;
        int intlCount = internationalGrid.Rows.Count;

        localCountValue.Text = Math.Max(_localTotalCount, localCount).ToString();
        internationalCountValue.Text = Math.Max(_intlTotalCount, intlCount).ToString();

        if (!string.IsNullOrWhiteSpace(localEmptyMessage))
            localMessage.Text = localEmptyMessage;
        else if (localCount == 0)
            localMessage.Text = "No local driving licenses found for this driver.";

        if (!string.IsNullOrWhiteSpace(intlEmptyMessage))
            internationalMessage.Text = intlEmptyMessage;
        else if (intlCount == 0)
            internationalMessage.Text = "No international driving permits found for this driver.";

        localMessage.Visible = localCount == 0;
        internationalMessage.Visible = intlCount == 0;

        if (localGrid.DataSource is null)
        {
            localPaginationBar.DisplayPagination(
                localPaginationBar.CurrentPage,
                localPaginationBar.TotalPages,
                Math.Max(localPaginationBar.TotalCount, localCount),
                localCount,
                "local licenses");
        }

        if (internationalGrid.DataSource is null)
        {
            internationalPaginationBar.DisplayPagination(
                internationalPaginationBar.CurrentPage,
                internationalPaginationBar.TotalPages,
                Math.Max(internationalPaginationBar.TotalCount, intlCount),
                intlCount,
                "international permits");
        }
    }

    public void SetDriverStanding(bool hasAnyRecords, bool hasActiveLicense)
    {
        if (!hasAnyRecords)
            return;

        if (hasActiveLicense)
        {
            pageHeader.BadgeText = "● Active Driver";
            pageHeader.BadgeTone = HeaderBadgeTone.Success;

            standingPanel.FillColor = UITheme.SuccessBg;
            standingPanel.BorderColor = UITheme.SuccessBorder;
            lblStandingTitle.ForeColor = UITheme.SuccessText;
            lblStandingTitle.Text = "● Driver Standing: Active";
            lblStandingDesc.ForeColor = UITheme.SuccessText;
            lblStandingDesc.Text = "Driver holds at least one active license or permit";
        }
        else
        {
            pageHeader.BadgeText = "○ No Active License";
            pageHeader.BadgeTone = HeaderBadgeTone.Neutral;

            standingPanel.FillColor = UITheme.InputSurface;
            standingPanel.BorderColor = Outline;
            lblStandingTitle.ForeColor = UITheme.NeutralText;
            lblStandingTitle.Text = "○ Driver Standing: Inactive";
            lblStandingDesc.ForeColor = SecondaryInk;
            lblStandingDesc.Text = "No active licenses found in current credential history";
        }
    }

    private void HandleActionCellTrigger(DataGridView grid, DataGridViewCellEventArgs e, bool isLocal)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0)
            return;

        if (grid.Columns[e.ColumnIndex].Name != "ViewLicense")
            return;

        RaiseViewLicense(grid, e.RowIndex, isLocal);
    }

    private void RaiseViewLicense(DataGridView grid, int rowIndex, bool isLocal)
    {
        if (rowIndex < 0 || rowIndex >= grid.Rows.Count)
            return;

        var idObj = grid.Rows[rowIndex].Cells["LicenseId"].Value;
        if (idObj is null || !int.TryParse(idObj.ToString(), out int licenseId))
            return;

        if (isLocal)
            ViewLocalLicenseRequested?.Invoke(this, licenseId);
        else
            ViewInternationalLicenseRequested?.Invoke(this, licenseId);
    }

    private void PaintHistoryCell(DataGridView grid, DataGridViewCellPaintingEventArgs e, bool isLocal)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics is null)
            return;

        string column = grid.Columns[e.ColumnIndex].Name;
        if (column is not ("LicenseId" or "LocalApplicationId" or "ApplicationId" or "LocalLicenseId" or "LicenseClass" or "LicenseStatus" or "ViewLicense"))
            return;

        e.Handled = true;
        e.PaintBackground(e.CellBounds, true);
        e.Paint(e.ClipBounds, DataGridViewPaintParts.Border);

        var state = e.Graphics.Save();
        try
        {
            e.Graphics.SetClip(e.CellBounds, CombineMode.Intersect);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int x = e.CellBounds.X + 12;
            int middle = e.CellBounds.Y + e.CellBounds.Height / 2;

            switch (column)
            {
                case "LicenseId":
                    PaintIdText(e.Graphics, e.CellBounds, x, e.Value, isPrimary: true);
                    break;

                case "LocalApplicationId":
                case "ApplicationId":
                case "LocalLicenseId":
                    PaintIdText(e.Graphics, e.CellBounds, x, e.Value, isPrimary: false);
                    break;

                case "LicenseClass":
                    PaintClassBadge(e.Graphics, e.CellBounds, x, middle, e.Value?.ToString() ?? string.Empty);
                    break;

                case "LicenseStatus":
                    string statusText = e.Value?.ToString() ?? "Inactive";
                    PaintStatusPill(e.Graphics, e.CellBounds, x, middle, statusText);
                    break;

                case "ViewLicense":
                    bool isHovered = isLocal
                        ? (_hoveredLocalRow == e.RowIndex && _hoveredLocalCol == e.ColumnIndex)
                        : (_hoveredIntlRow == e.RowIndex && _hoveredIntlCol == e.ColumnIndex);
                    PaintActionPill(e.Graphics, e.CellBounds, middle, isHovered);
                    break;
            }
        }
        finally
        {
            e.Graphics.Restore(state);
        }
    }

    private void PaintIdText(Graphics g, Rectangle cell, int x, object? value, bool isPrimary)
    {
        string text = value is null ? "—" : $"#{value}";
        var bounds = new Rectangle(x, cell.Y, Math.Max(0, cell.Width - 16), cell.Height);
        TextRenderer.DrawText(
            g,
            text,
            isPrimary ? _cellFonts.BoldId : _cellFonts.SecondaryId,
            bounds,
            isPrimary ? Ink : SecondaryInk,
            TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    private void PaintClassBadge(Graphics g, Rectangle cell, int x, int middle, string className)
    {
        if (string.IsNullOrWhiteSpace(className))
            return;

        var tagRect = new Rectangle(x, middle - 5, 10, 10);
        using (var path = DataGridViewUIHelper.CreateRoundedPath(tagRect, 3))
            g.FillPath(DataGridViewUIHelper.GetCachedBrush(PrimaryBlue), path);

        var textBounds = new Rectangle(x + 18, cell.Y, Math.Max(0, cell.Width - 26), cell.Height);
        TextRenderer.DrawText(
            g,
            className,
            _cellFonts.ClassName,
            textBounds,
            Ink,
            TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    private void PaintStatusPill(Graphics g, Rectangle cell, int x, int middle, string status) =>
        DataGridViewUIHelper.DrawCompactStatusPill(g, cell, x, middle, _cellFonts.Badge, status, minWidth: 24, rightReserve: 18);

    private void PaintActionPill(Graphics g, Rectangle cell, int middle, bool isHovered)
    {
        const string label = "View Card ↗";
        int pillWidth = Math.Min(cell.Width - 16, 94);
        if (pillWidth < 50)
            return;

        int pillX = cell.X + Math.Max(8, (cell.Width - pillWidth) / 2);
        var pill = new Rectangle(pillX, middle - 14, pillWidth, 28);

        Color fill = isHovered ? PrimaryBlue : SoftBlueBack;
        Color fore = isHovered ? Color.White : PrimaryBlue;
        Pen borderPen = isHovered ? ActionPillHoverPen : ActionPillDefaultPen;

        using (var path = DataGridViewUIHelper.CreateRoundedPath(pill, 7))
        {
            g.FillPath(DataGridViewUIHelper.GetCachedBrush(fill), path);
            g.DrawPath(borderPen, path);
        }

        TextRenderer.DrawText(
            g,
            label,
            _cellFonts.Action,
            pill,
            fore,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
    }

    private static void PaintToolbarBottomBorder(object? sender, PaintEventArgs e)
    {
        if (sender is not Control toolbar)
            return;
        e.Graphics.DrawLine(ToolbarBorderPen, 0, toolbar.Height - 1, toolbar.Width, toolbar.Height - 1);
    }

    private sealed class GridCellFonts : IDisposable
    {
        public Font BoldId { get; } = new("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        public Font SecondaryId { get; } = new("Segoe UI", 9.25F);
        public Font ClassName { get; } = new("Segoe UI Semibold", 9.25F, FontStyle.Bold);
        public Font Badge { get; } = new("Segoe UI Semibold", 8.25F, FontStyle.Bold);
        public Font Action { get; } = new("Segoe UI Semibold", 8.25F, FontStyle.Bold);

        public void Dispose()
        {
            BoldId.Dispose();
            SecondaryId.Dispose();
            ClassName.Dispose();
            Badge.Dispose();
            Action.Dispose();
        }
    }
}
