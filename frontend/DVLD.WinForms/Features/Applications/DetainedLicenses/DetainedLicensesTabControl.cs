#nullable enable
using DVLD.WinForms.Shared.Helpers;
using DVLD.WinForms.Shared.Notifications;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Applications.DetainedLicenses
{
    public partial class DetainedLicensesTabControl : UserControl, IDetainedLicensesTabView
    {
        private static readonly Image SearchIcon = Properties.Resources.icons8_search_32;
        private static readonly Image LockIcon = Properties.Resources.icons8_lock_32;
        private static readonly Image DriverIcon = Properties.Resources.icons8_driver_48;
        private static readonly Image CardIcon = Properties.Resources.icons8_id_card_30;
        private static readonly Image HistoryIcon = Properties.Resources.icons8_history_48;

        private readonly SearchDebounceHelper _searchDebounce;
        private readonly ScreenStateComponent _screenState;

        public event EventHandler? SearchOrFilterChanged;
        public event EventHandler<int>? PageRequested;
        public event EventHandler<int>? ViewPersonRequested;
        public event EventHandler<int>? ViewLicenseRequested;
        public event EventHandler<int>? ViewHistoryRequested;
        public event EventHandler<int>? ReleaseDetainedLicenseRequested;
        public event EventHandler? OpenDetainReleaseScreenRequested;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SearchTerm => txtDetainedSearch.Text.Trim();

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedFilterIndex => cbDetainedStatus.SelectedIndex;

        public DetainedLicensesTabControl()
        {
            InitializeComponent();
            ApplicationsUIHelper.Configure(
                DetainedDataGridView,
                detainedPaginationFooter,
                DetainedActionMenu);

            ReleaseDate.DefaultCellStyle.NullValue = "—";
            ReleaseAppId.DefaultCellStyle.NullValue = "—";

            txtDetainedSearch.IconLeft = SearchIcon;
            txtDetainedSearch.IconLeftSize = new Size(16, 16);
            txtDetainedSearch.TextOffset = new Point(0, 0);

            btnDetainShortcut.Image = LockIcon;
            btnDetainShortcut.ImageSize = new Size(16, 16);
            btnDetainShortcut.ImageOffset = new Point(-2, 0);

            DetainedShowPerson.Image = DriverIcon;
            DetainedShowLicense.Image = CardIcon;
            DetainedShowHistory.Image = HistoryIcon;
            DetainedReleaseAction.Image = LockIcon;

            cbDetainedStatus.SelectedIndex = 0;

            _searchDebounce = SearchDebounceHelper.Attach(
                txtDetainedSearch,
                () => SearchOrFilterChanged?.Invoke(this, EventArgs.Empty));
            cbDetainedStatus.SelectedIndexChanged += (_, _) =>
            {
                _searchDebounce.CancelPending();
                SearchOrFilterChanged?.Invoke(this, EventArgs.Empty);
            };
            btnDetainShortcut.Click += (_, _) => OpenDetainReleaseScreenRequested?.Invoke(this, EventArgs.Empty);
            detainedPaginationFooter.PageRequested += (_, page) => PageRequested?.Invoke(this, page);
            DetainedDataGridView.CellMouseDown += OnCellMouseDown;
            DetainedActionMenu.Opening += (_, e) => UpdateMenuState(e);

            DetainedShowPerson.Click += (_, _) => RaiseIntCellEvent("DetainedPersonId", ViewPersonRequested, "Person record ID is unavailable for this entry.");
            DetainedShowHistory.Click += (_, _) => RaiseIntCellEvent("DetainedPersonId", ViewHistoryRequested, "Person record ID is unavailable for this entry.");
            DetainedShowLicense.Click += (_, _) => RaiseIntCellEvent("DetainedLicenseId", ViewLicenseRequested, null);
            DetainedReleaseAction.Click += (_, _) => RaiseIntCellEvent("DetainedLicenseId", ReleaseDetainedLicenseRequested, null);

            Disposed += (_, _) =>
            {
                _searchDebounce.Dispose();
                DetainedActionMenu.Dispose();
            };

            _screenState = new ScreenStateComponent(this)
                .UsePagination(detainedPaginationFooter, useWaitCursor: false);
        }

        public void DisplayItems(IEnumerable<DetainedLicenseRowItem> items)
        {
            DetainedDataGridView.SuspendLayout();
            try
            {
                DetainedDataGridView.Rows.Clear();
                var list = items ?? Array.Empty<DetainedLicenseRowItem>();

                foreach (var item in list)
                {
                    int rowIndex = DetainedDataGridView.Rows.Add();
                    var row = DetainedDataGridView.Rows[rowIndex];
                    row.Tag = item;
                    row.Cells["DetainId"].Value = item.DetainId;
                    row.Cells["DetainedLicenseId"].Value = item.LicenseId;
                    row.Cells["FullName"].Value = item.FullName;
                    row.Cells["NationalNo"].Value = item.NationalNo;
                    row.Cells["DetainDate"].Value = item.DetainDate;
                    row.Cells["FineFees"].Value = item.FineFees;
                    row.Cells["Status"].Value = item.StatusLabel;
                    row.Cells["ReleaseDate"].Value = item.ReleaseDate.HasValue ? item.ReleaseDate.Value : null;
                    row.Cells["ReleaseAppId"].Value = item.ReleaseApplicationId.HasValue ? item.ReleaseApplicationId.Value : null;
                    row.Cells["DetainedPersonId"].Value = item.PersonId;
                }

                lblDetainedMessage.Visible = DetainedDataGridView.Rows.Count == 0;
            }
            finally
            {
                DetainedDataGridView.ResumeLayout();
            }
        }

        public void DisplayPagination(int pageNumber, int totalPages, int totalCount)
        {
            detainedPaginationFooter.DisplayPagination(
                pageNumber,
                totalPages,
                totalCount,
                DetainedDataGridView.Rows.Count,
                "detained licenses");
        }

        public void SetLoading(bool isLoading) => _screenState.SetLoading(isLoading);

        public void ShowError(string message)
        {
            if (FindForm() is { } form)
                Notifier.ShowError(form, message);
        }

        private void OnCellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.RowIndex < DetainedDataGridView.Rows.Count)
                DetainedDataGridView.CurrentCell = DetainedDataGridView.Rows[e.RowIndex].Cells["DetainId"];
        }

        private void UpdateMenuState(CancelEventArgs e)
        {
            if (DetainedDataGridView.SelectedRows.Count == 0 ||
                DetainedDataGridView.SelectedRows[0].Tag is not DetainedLicenseRowItem item)
            {
                e.Cancel = true;
                DetainedReleaseAction.Enabled = false;
                return;
            }

            DetainedReleaseAction.Enabled = item.CanRelease;
        }

        private void RaiseIntCellEvent(string columnName, EventHandler<int>? handler, string? missingMessage)
        {
            if (DetainedDataGridView.SelectedRows.Count == 0)
                return;

            if (int.TryParse(DetainedDataGridView.SelectedRows[0].Cells[columnName].Value?.ToString(), out int value) && value > 0)
            {
                handler?.Invoke(this, value);
            }
            else if (!string.IsNullOrWhiteSpace(missingMessage))
            {
                ShowError(missingMessage);
            }
        }
    }
}
