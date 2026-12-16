using DVLD.WinForms.Shared.Helpers;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Applications
{
    internal static class ApplicationsUIHelper
    {
        private const int ContentInset = 16;

        public static void Configure(
            DataGridView grid,
            Control paginationFooter,
            ContextMenuStrip actionMenu,
            params ToolStripItem[] destructiveItems)
        {
            _ = paginationFooter;
            ConfigureGrid(grid);
            ConfigureActionMenu(actionMenu, destructiveItems);
        }

        private static void ConfigureActionMenu(ContextMenuStrip actionMenu, ToolStripItem[] destructiveItems)
        {
            foreach (var item in destructiveItems)
                item.Tag = "destructive";

            ModernContextMenuRenderer.Apply(actionMenu);
        }

        private static void ConfigureGrid(DataGridView grid)
        {
            foreach (string idColName in new[] { "LocalID", "IntlLicenseId", "DetainId", "DetainedLicenseId", "IntlLocalLicenseId", "IntlApplicationId", "ReleaseAppId" })
            {
                if (grid.Columns[idColName] is { } idCol)
                {
                    idCol.DefaultCellStyle.Format = "\\#0";
                    idCol.DefaultCellStyle.ForeColor = UITheme.MutedInk;
                }
            }

            foreach (string dateColName in new[] { "ApplicationDate", "IntlIssueDate", "IntlExpirationDate", "DetainDate", "ReleaseDate" })
            {
                if (grid.Columns[dateColName] is { } dateCol)
                {
                    dateCol.DefaultCellStyle.Format = "MMM dd, yyyy";
                    dateCol.DefaultCellStyle.ForeColor = UITheme.MutedInk;
                }
            }

            if (grid.Columns["NationalNo"] is { } nationalNoCol)
            {
                nationalNoCol.DefaultCellStyle.ForeColor = UITheme.MutedInk;
            }

            Color defaultBack = grid.DefaultCellStyle.BackColor.IsEmpty ? Color.White : grid.DefaultCellStyle.BackColor;
            Color? altBack = grid.AlternatingRowsDefaultCellStyle.BackColor.IsEmpty
                ? null
                : grid.AlternatingRowsDefaultCellStyle.BackColor;

            DataGridViewUIHelper.AttachSmoothRowHover(grid, UITheme.HoverRowBg, defaultBack, altBack);

            var fonts = new CellFonts();
            grid.CellPainting += (_, e) => PaintApplicationCell(grid, fonts, e);
            grid.Disposed += (_, _) => fonts.Dispose();
        }

        private static void PaintApplicationCell(DataGridView grid, CellFonts fonts, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics is null || e.Value is null)
                return;

            string column = grid.Columns[e.ColumnIndex].Name;
            if (column != "Status" && column != "ExamStage" && column != "PassedTest" && column != "FullName")
                return;

            e.Handled = true;
            e.PaintBackground(e.CellBounds, true);
            e.Paint(e.ClipBounds, DataGridViewPaintParts.Border);

            var state = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(e.CellBounds, CombineMode.Intersect);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                int x = e.CellBounds.X + ContentInset;
                int middle = e.CellBounds.Y + e.CellBounds.Height / 2;
                string text = e.Value.ToString() ?? string.Empty;

                switch (column)
                {
                    case "FullName":
                        PaintApplicant(e.Graphics, fonts, e.CellBounds, x, middle, text);
                        break;

                    case "Status":
                    case "ExamStage":
                        PaintStatusPill(e.Graphics, fonts, e.CellBounds, x, middle, text);
                        break;

                    default:
                        int.TryParse(grid.Rows[e.RowIndex].Cells["PassedTestId"].Value?.ToString(), out int passed);
                        PaintProgress(e.Graphics, fonts, e.CellBounds, x, middle, text, passed);
                        break;
                }
            }
            finally
            {
                e.Graphics.Restore(state);
            }
        }

        private static void PaintApplicant(Graphics g, CellFonts fonts, Rectangle cell, int x, int middle, string name)
        {
            const int size = 34;
            var palette = UITheme.AvatarPalette;
            uint hash = string.IsNullOrEmpty(name) ? 0u : (uint)name.GetHashCode();
            var (back, fore) = palette[hash % (uint)palette.Length];
            var circle = new Rectangle(x, middle - size / 2, size, size);

            g.FillEllipse(DataGridViewUIHelper.GetCachedBrush(back), circle);

            TextRenderer.DrawText(
                g,
                DataGridViewUIHelper.ExtractInitials(name),
                fonts.Avatar,
                circle,
                fore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            var textBounds = new Rectangle(circle.Right + 10, cell.Y, Math.Max(0, cell.Right - circle.Right - 18), cell.Height);
            TextRenderer.DrawText(
                g,
                name,
                fonts.Name,
                textBounds,
                UITheme.HeadingInk,
                TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        private static void PaintStatusPill(Graphics g, CellFonts fonts, Rectangle cell, int x, int middle, string text) =>
            DataGridViewUIHelper.DrawCompactStatusPill(g, cell, x, middle, fonts.Badge, text, minWidth: 20, rightReserve: ContentInset + 8);

        private static void PaintProgress(Graphics g, CellFonts fonts, Rectangle cell, int x, int middle, string text, int passed)
        {
            Color active = passed >= 3 ? UITheme.SuccessAccent : UITheme.PrimaryBlue;
            SolidBrush activeBrush = DataGridViewUIHelper.GetCachedBrush(active);
            SolidBrush trackBrush = DataGridViewUIHelper.GetCachedBrush(UITheme.SubtleBorder);

            for (int i = 0; i < 3; i++)
            {
                var segment = new Rectangle(x + i * 18, middle - 3, 14, 6);
                using var path = DataGridViewUIHelper.CreateRoundedPath(segment, 3);
                g.FillPath(i < passed ? activeBrush : trackBrush, path);
            }

            TextRenderer.DrawText(g, text, fonts.Progress,
                new Rectangle(x + 62, cell.Y, Math.Max(0, cell.Width - ContentInset - 62), cell.Height), UITheme.BodyInk,
                TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        private sealed class CellFonts : IDisposable
        {
            public Font Name { get; } = new Font("Segoe UI Semibold", 9.5F);
            public Font Badge { get; } = new Font("Segoe UI Semibold", 8.25F);
            public Font Progress { get; } = new Font("Segoe UI Semibold", 9F);
            public Font Avatar { get; } = new Font("Segoe UI Semibold", 8.5F);

            public void Dispose()
            {
                Name.Dispose();
                Badge.Dispose();
                Progress.Dispose();
                Avatar.Dispose();
            }
        }
    }
}
