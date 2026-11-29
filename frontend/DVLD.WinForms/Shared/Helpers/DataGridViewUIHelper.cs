#nullable enable
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;

namespace DVLD.WinForms.Shared.Helpers
{
    /// <summary>
    /// Custom cell painters for DataGridView columns (status pills, circular initials, progress bars)
    /// and shared grid performance/interaction helpers.
    /// All fonts, brushes, and pens are cached statically so scrolling stays fast without GDI+ allocations.
    /// </summary>
    public static class DataGridViewUIHelper
    {
        private static readonly PropertyInfo? DoubleBufferedProperty = typeof(Control).GetProperty(
            "DoubleBuffered",
            BindingFlags.Instance | BindingFlags.NonPublic);

        private static readonly Font BadgeFont = new("Segoe UI", 8.5f, FontStyle.Bold);
        private static readonly Font CellBoldFont = new("Segoe UI", 9.5f, FontStyle.Bold);
        private static readonly SolidBrush AvatarCircleBrush = new(UITheme.InfoBg);

        private static readonly Dictionary<Color, SolidBrush> CachedBrushes = new();
        private static readonly object BrushCacheLock = new();

        private static readonly Pen ProgressTrackPen = new(UITheme.SubtleBorder, 6f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        };
        private static readonly Pen ProgressFillPen = new(UITheme.SuccessAccent, 6f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        };

        public static void EnableDoubleBuffering(Control control)
        {
            if (control is null || control.IsDisposed)
                return;

            DoubleBufferedProperty?.SetValue(control, true);
        }

        public static SolidBrush GetCachedBrush(Color color)
        {
            lock (BrushCacheLock)
            {
                if (!CachedBrushes.TryGetValue(color, out SolidBrush? brush))
                {
                    brush = new SolidBrush(color);
                    CachedBrushes[color] = brush;
                }
                return brush;
            }
        }

        public static void AttachSmoothRowHover(
            DataGridView grid,
            Color hoverBackColor,
            Color defaultBackColor,
            Color? alternatingBackColor = null,
            Func<int, int, bool>? shouldUseHandCursor = null)
        {
            ArgumentNullException.ThrowIfNull(grid);

            EnableDoubleBuffering(grid);

            int hoveredRowIndex = -1;

            void RestoreRow(int rowIndex)
            {
                if (rowIndex < 0 || rowIndex >= grid.Rows.Count)
                    return;

                Color baseColor = alternatingBackColor.HasValue && (rowIndex % 2 == 1)
                    ? alternatingBackColor.Value
                    : defaultBackColor;
                grid.Rows[rowIndex].DefaultCellStyle.BackColor = baseColor;
            }

            grid.CellMouseEnter += (_, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= grid.Rows.Count)
                {
                    if (hoveredRowIndex >= 0)
                    {
                        RestoreRow(hoveredRowIndex);
                        hoveredRowIndex = -1;
                    }
                    grid.Cursor = Cursors.Default;
                    return;
                }

                if (hoveredRowIndex != e.RowIndex)
                {
                    RestoreRow(hoveredRowIndex);
                    hoveredRowIndex = e.RowIndex;
                    grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = hoverBackColor;
                }

                bool useHand = shouldUseHandCursor is null || shouldUseHandCursor(e.RowIndex, e.ColumnIndex);
                grid.Cursor = useHand ? Cursors.Hand : Cursors.Default;
            };

            grid.MouseLeave += (_, _) =>
            {
                if (hoveredRowIndex >= 0)
                {
                    RestoreRow(hoveredRowIndex);
                    hoveredRowIndex = -1;
                }
                grid.Cursor = Cursors.Default;
            };

            grid.DataBindingComplete += (_, _) => hoveredRowIndex = -1;
            grid.RowsRemoved += (_, _) => hoveredRowIndex = -1;
        }

        // --- 1. STATUS PILL BADGE DRAWER ---
        public static void DrawStatusBadge(DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Graphics is null)
                return;

            string rawText = e.Value?.ToString() ?? string.Empty;
            string statusText = rawText.TrimStart('●', '○', '•', ' ').Trim();
            if (string.IsNullOrEmpty(statusText))
                statusText = "—";

            var (bgColor, textColor) = UITheme.ResolveStatusPillColors(statusText);
            DrawStatusBadge(e, bgColor, textColor, statusText);
        }

        public static void DrawStatusBadge(
            DataGridViewCellPaintingEventArgs e,
            Color bgColor,
            Color textColor,
            string? overrideText = null)
        {
            if (e.RowIndex < 0 || e.Graphics is null)
                return;

            e.Handled = true;
            e.PaintBackground(e.CellBounds, true);
            e.Paint(e.ClipBounds, DataGridViewPaintParts.Border);

            string statusText = overrideText ?? (e.Value?.ToString() ?? string.Empty).TrimStart('●', '○', '•', ' ').Trim();
            if (string.IsNullOrEmpty(statusText))
                statusText = "—";

            var state = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(e.CellBounds, CombineMode.Intersect);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                const int pillHeight = 24;
                int measuredWidth = TextRenderer.MeasureText(
                    e.Graphics,
                    statusText,
                    BadgeFont,
                    Size.Empty,
                    TextFormatFlags.NoPrefix).Width;
                int pillWidth = Math.Max(78, measuredWidth + 28);
                pillWidth = Math.Min(Math.Max(24, e.CellBounds.Width - 16), pillWidth);
                if (pillWidth < 24)
                    return;

                int y = e.CellBounds.Y + (e.CellBounds.Height - pillHeight) / 2;
                int x = e.CellBounds.X + 10;

                Rectangle pillRect = new Rectangle(x, y, pillWidth, pillHeight);

                using (GraphicsPath path = CreateRoundedPath(pillRect, 10))
                {
                    e.Graphics.FillPath(GetCachedBrush(bgColor), path);
                }

                e.Graphics.FillEllipse(GetCachedBrush(textColor), x + 8, y + 9, 6, 6);

                TextRenderer.DrawText(
                    e.Graphics,
                    statusText,
                    BadgeFont,
                    new Rectangle(x + 20, y, Math.Max(0, pillWidth - 24), pillHeight),
                    textColor,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
            finally
            {
                e.Graphics.Restore(state);
            }
        }

        public static void DrawCompactStatusPill(
            Graphics g,
            Rectangle cellBounds,
            int x,
            int middleY,
            Font badgeFont,
            string statusText,
            int minWidth,
            int rightReserve)
        {
            var (back, fore) = UITheme.ResolveStatusPillColors(statusText);

            int width = Math.Min(
                cellBounds.Width - rightReserve,
                TextRenderer.MeasureText(statusText, badgeFont).Width + 30);
            if (width <= minWidth)
                return;

            var pill = new Rectangle(x, middleY - 12, width, 24);
            using (var path = CreateRoundedPath(pill, 12))
                g.FillPath(GetCachedBrush(back), path);

            g.FillEllipse(GetCachedBrush(fore), pill.X + 10, middleY - 3, 6, 6);

            TextRenderer.DrawText(
                g,
                statusText,
                badgeFont,
                new Rectangle(pill.X + 20, pill.Y, pill.Width - 22, pill.Height),
                fore,
                TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        // --- 2. AVATAR CIRCLE & FULL NAME DRAWER ---
        public static void DrawAvatarAndName(DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Graphics is null)
                return;

            e.Handled = true;
            e.PaintBackground(e.CellBounds, true);
            e.Paint(e.ClipBounds, DataGridViewPaintParts.Border);

            string fullName = e.Value?.ToString() ?? string.Empty;
            string initials = ExtractInitials(fullName);
            if (initials.Length == 0) return;

            var state = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(e.CellBounds, CombineMode.Intersect);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                const int circleSize = 30;
                int y = e.CellBounds.Y + (e.CellBounds.Height - circleSize) / 2;
                int x = e.CellBounds.X + 10;

                e.Graphics.FillEllipse(AvatarCircleBrush, x, y, circleSize, circleSize);

                TextRenderer.DrawText(
                    e.Graphics,
                    initials,
                    BadgeFont,
                    new Rectangle(x, y, circleSize, circleSize),
                    UITheme.InfoText,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

                TextRenderer.DrawText(
                    e.Graphics,
                    fullName,
                    CellBoldFont,
                    new Rectangle(x + circleSize + 10, e.CellBounds.Y, Math.Max(0, e.CellBounds.Width - circleSize - 24), e.CellBounds.Height),
                    UITheme.HeadingInk,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
            finally
            {
                e.Graphics.Restore(state);
            }
        }

        // Scans the name span directly to extract first and last initials without allocating a string array.
        public static string ExtractInitials(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return "?";

            ReadOnlySpan<char> span = fullName.AsSpan();

            int firstStart = 0;
            while (firstStart < span.Length && span[firstStart] == ' ')
                firstStart++;

            if (firstStart >= span.Length)
                return "?";

            int lastEnd = span.Length - 1;
            while (lastEnd > firstStart && span[lastEnd] == ' ')
                lastEnd--;

            int lastStart = lastEnd;
            while (lastStart > firstStart && span[lastStart - 1] != ' ')
                lastStart--;

            char first = char.ToUpperInvariant(span[firstStart]);
            if (firstStart == lastStart)
                return first.ToString();

            char last = char.ToUpperInvariant(span[lastStart]);
            return string.Create(2, (first, last), static (dst, state) =>
            {
                dst[0] = state.first;
                dst[1] = state.last;
            });
        }

        public static GraphicsPath CreateRoundedPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = Math.Max(2, Math.Min(radius * 2, Math.Min(rect.Width, rect.Height)));
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        // --- 3. TEST PROGRESS BAR DRAWER ---
        public static void DrawProgressBar(DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.Graphics is null)
                return;

            e.Handled = true;
            e.PaintBackground(e.CellBounds, true);
            e.Paint(e.ClipBounds, DataGridViewPaintParts.Border);

            string? progressText = e.Value?.ToString();
            if (string.IsNullOrWhiteSpace(progressText)) return;

            GraphicsState state = e.Graphics.Save();
            try
            {
                e.Graphics.SetClip(e.CellBounds, CombineMode.Intersect);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                int x = e.CellBounds.X + 10;
                Size textSize = TextRenderer.MeasureText(e.Graphics, progressText, CellBoldFont, Size.Empty, TextFormatFlags.NoPrefix);
                TextRenderer.DrawText(
                    e.Graphics,
                    progressText,
                    CellBoldFont,
                    new Rectangle(x, e.CellBounds.Y, textSize.Width, e.CellBounds.Height),
                    UITheme.HeadingInk,
                    TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPrefix);

                x += textSize.Width + 15;

                int passed = 0;
                int total = 3;

                ReadOnlySpan<char> span = progressText.AsSpan();
                int slashIndex = span.IndexOf('/');
                if (slashIndex >= 0)
                {
                    int.TryParse(span[..slashIndex].Trim(), out passed);
                    int.TryParse(span[(slashIndex + 1)..].Trim(), out total);
                }
                else
                {
                    int.TryParse(span.Trim(), out passed);
                }

                float percentage = total > 0 ? (float)passed / total : 0f;
                percentage = Math.Clamp(percentage, 0f, 1f);

                int barWidth = Math.Min(60, Math.Max(0, e.CellBounds.Right - x - 10));
                if (barWidth < 8)
                    return;

                int barY = e.CellBounds.Y + (e.CellBounds.Height / 2);
                e.Graphics.DrawLine(ProgressTrackPen, x, barY, x + barWidth, barY);

                if (percentage > 0f)
                {
                    int fillWidth = (int)(barWidth * percentage);
                    if (fillWidth > 0)
                    {
                        e.Graphics.DrawLine(ProgressFillPen, x, barY, x + fillWidth, barY);
                    }
                }
            }
            finally
            {
                e.Graphics.Restore(state);
            }
        }
    }
}

