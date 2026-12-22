#nullable enable
using DVLD.WinForms.Shared.Helpers;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD.WinForms.Shared.Controls
{
    public partial class DirectoryFilterBarControl : UserControl
    {
        private static readonly Image RefreshIcon = Properties.Resources.icons8_renew_48;
        private static readonly Image AddIcon = Properties.Resources.icons8_add_properties_24;
        private static readonly Image SearchIcon = Properties.Resources.icons8_search_32;

        private const int RowOneTop = 11;
        private const int RowTwoTop = 57;
        private const int SingleRowBarHeight = 60;
        private const int TwoRowBarHeight = 106;
        private const int MinSearchWidth = 160;
        private const int SearchDebounceMs = 300;

        private readonly SearchDebounceHelper _searchDebounce;
        private bool _showDateRange;
        private bool _suppressDateRangeChanged;
        private bool _updatingLayout;
        private int _preferredBarHeight = SingleRowBarHeight;

        public event EventHandler? SearchChanged;
        public event EventHandler? FilterChanged;
        public event EventHandler? PrimaryActionClicked;
        public event EventHandler? DateRangeChanged;
        public event EventHandler? PreferredBarHeightChanged;

        public DirectoryFilterBarControl()
        {
            InitializeComponent();
            ApplyVectorIcons();

            _searchDebounce = SearchDebounceHelper.Attach(
                txtSearch,
                () => SearchChanged?.Invoke(this, EventArgs.Empty),
                SearchDebounceMs);

            cmbFilter.SelectedIndexChanged += (_, _) => FilterChanged?.Invoke(this, EventArgs.Empty);
            btnPrimaryAction.Click += (_, _) => PrimaryActionClicked?.Invoke(this, EventArgs.Empty);
            dtpFromDate.ValueChanged += OnDateValueChanged;
            dtpToDate.ValueChanged += OnDateValueChanged;
            filterCard.SizeChanged += (_, _) => UpdateToolbarLayout();
            SizeChanged += (_, _) => UpdateToolbarLayout();
            VisibleChanged += (_, _) => UpdateToolbarLayout();
            Disposed += (_, _) => _searchDebounce.Dispose();
        }

        [Category("Appearance")]
        [DefaultValue("")]
        public string SearchText
        {
            get => txtSearch.Text.Trim();
            set => txtSearch.Text = value ?? string.Empty;
        }

        [Category("Appearance")]
        [DefaultValue("Search records...")]
        public string SearchPlaceholder
        {
            get => txtSearch.PlaceholderText;
            set => txtSearch.PlaceholderText = value ?? "Search records...";
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedFilterIndex
        {
            get => cmbFilter.SelectedIndex;
            set
            {
                if (value >= 0 && value < cmbFilter.Items.Count)
                    cmbFilter.SelectedIndex = value;
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedFilterText => cmbFilter.SelectedItem?.ToString() ?? string.Empty;

        [Category("Appearance")]
        [DefaultValue("0 records")]
        public string CountText
        {
            get => lblCountBadge.Text;
            set => lblCountBadge.Text = string.IsNullOrWhiteSpace(value) ? "0 records" : value;
        }

        [Category("Appearance")]
        [DefaultValue("+ Add Record")]
        public string PrimaryButtonText
        {
            get => btnPrimaryAction.Text;
            set => ApplyPrimaryButtonAppearance(value);
        }

        private void ApplyVectorIcons()
        {
            txtSearch.IconLeft = SearchIcon;
            txtSearch.IconLeftSize = new Size(16, 16);
            txtSearch.TextOffset = new Point(0, 0);

            ApplyPrimaryButtonAppearance(btnPrimaryAction.Text);
        }

        [Category("Behavior")]
        [DefaultValue(true)]
        public bool PrimaryButtonEnabled
        {
            get => btnPrimaryAction.Enabled;
            set => btnPrimaryAction.Enabled = value;
        }

        private void ApplyPrimaryButtonAppearance(string? value)
        {
            string raw = value?.Trim() ?? string.Empty;
            bool isRefresh = raw.Contains("Refresh", StringComparison.OrdinalIgnoreCase) ||
                             raw.StartsWith("↻", StringComparison.Ordinal);

            btnPrimaryAction.Image = isRefresh ? RefreshIcon : AddIcon;
            btnPrimaryAction.ImageSize = new Size(15, 15);
            btnPrimaryAction.ImageOffset = new Point(-2, 0);
            btnPrimaryAction.Text = NormalizePrimaryButtonText(raw);
        }

        private static string NormalizePrimaryButtonText(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "Add Record";

            string trimmed = value.Trim();
            if (trimmed.StartsWith("+", StringComparison.Ordinal) || trimmed.StartsWith("↻", StringComparison.Ordinal))
                trimmed = trimmed.TrimStart('+', '↻').TrimStart();

            return string.IsNullOrWhiteSpace(trimmed) ? "Add Record" : trimmed;
        }

        [Category("Appearance")]
        [DefaultValue(true)]
        public bool ShowPrimaryButton
        {
            get => btnPrimaryAction.Visible;
            set
            {
                btnPrimaryAction.Visible = value;
                UpdateToolbarLayout();
            }
        }

        [Category("Appearance")]
        [DefaultValue(true)]
        public bool ShowFilterCombo
        {
            get => cmbFilter.Visible;
            set
            {
                cmbFilter.Visible = value;
                UpdateToolbarLayout();
            }
        }

        public void SetFilterItems(params string[] items)
        {
            cmbFilter.Items.Clear();
            if (items is { Length: > 0 })
            {
                cmbFilter.Items.AddRange(items);
                cmbFilter.SelectedIndex = 0;
            }
        }

        [Category("Appearance")]
        [DefaultValue(false)]
        public bool ShowDateRange
        {
            get => _showDateRange;
            set
            {
                _showDateRange = value;
                lblFromDate.Visible = value;
                dtpFromDate.Visible = value;
                lblToDate.Visible = value;
                dtpToDate.Visible = value;
                UpdateToolbarLayout();
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime FromDate => dtpFromDate.Value.Date;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime ToDate => dtpToDate.Value.Date;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int PreferredBarHeight => _preferredBarHeight;

        public void SetDateRange(DateTime fromDate, DateTime toDate)
        {
            _suppressDateRangeChanged = true;
            try
            {
                dtpFromDate.Value = fromDate.Date;
                dtpToDate.Value = toDate.Date < fromDate.Date ? fromDate.Date : toDate.Date;
            }
            finally
            {
                _suppressDateRangeChanged = false;
            }
        }

        private void OnDateValueChanged(object? sender, EventArgs e)
        {
            if (_suppressDateRangeChanged)
                return;

            if (dtpFromDate.Value.Date > dtpToDate.Value.Date)
            {
                _suppressDateRangeChanged = true;
                try
                {
                    if (ReferenceEquals(sender, dtpFromDate))
                        dtpToDate.Value = dtpFromDate.Value.Date;
                    else
                        dtpFromDate.Value = dtpToDate.Value.Date;
                }
                finally
                {
                    _suppressDateRangeChanged = false;
                }
            }

            DateRangeChanged?.Invoke(this, EventArgs.Empty);
        }

        private void UpdateToolbarLayout()
        {
            if (_updatingLayout)
                return;

            _updatingLayout = true;
            filterCard.SuspendLayout();
            try
            {
                int rightEdge = filterCard.ClientSize.Width - 16;

                if (btnPrimaryAction.Visible)
                {
                    btnPrimaryAction.Location = new Point(rightEdge - btnPrimaryAction.Width, btnPrimaryAction.Top);
                    rightEdge = btnPrimaryAction.Left - 12;
                }

                lblCountBadge.Location = new Point(rightEdge - lblCountBadge.Width, lblCountBadge.Top);
                rightEdge = lblCountBadge.Left - 12;

                if (cmbFilter.Visible)
                {
                    cmbFilter.Location = new Point(rightEdge - cmbFilter.Width, cmbFilter.Top);
                    rightEdge = cmbFilter.Left - 12;
                }

                bool wrapDateRange = false;
                if (_showDateRange)
                {
                    int dateRangeWidth = GetDateRangeWidth();
                    wrapDateRange = rightEdge - dateRangeWidth - 12 - txtSearch.Left < MinSearchWidth;

                    if (wrapDateRange)
                    {
                        LayoutDateRange(txtSearch.Left, RowTwoTop);
                    }
                    else
                    {
                        LayoutDateRange(rightEdge - dateRangeWidth, RowOneTop);
                        rightEdge -= dateRangeWidth + 12;
                    }
                }

                int searchWidth = Math.Max(MinSearchWidth, rightEdge - txtSearch.Left);
                txtSearch.Size = new Size(searchWidth, txtSearch.Height);

                SetPreferredBarHeight(wrapDateRange ? TwoRowBarHeight : SingleRowBarHeight);
            }
            finally
            {
                filterCard.ResumeLayout(false);
                _updatingLayout = false;
            }
        }

        private int GetDateRangeWidth()
        {
            return lblFromDate.PreferredWidth + 6 + dtpFromDate.Width + 12 +
                   lblToDate.PreferredWidth + 6 + dtpToDate.Width;
        }

        private void LayoutDateRange(int left, int top)
        {
            int labelTop = top + (dtpFromDate.Height - lblFromDate.PreferredHeight) / 2;

            lblFromDate.Location = new Point(left, labelTop);
            left += lblFromDate.PreferredWidth + 6;

            dtpFromDate.Location = new Point(left, top);
            left += dtpFromDate.Width + 12;

            lblToDate.Location = new Point(left, labelTop);
            left += lblToDate.PreferredWidth + 6;

            dtpToDate.Location = new Point(left, top);
        }

        private void SetPreferredBarHeight(int height)
        {
            if (_preferredBarHeight == height)
                return;

            _preferredBarHeight = height;
            PreferredBarHeightChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
