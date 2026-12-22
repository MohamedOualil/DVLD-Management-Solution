#nullable enable
using DVLD.WinForms.Shared.Helpers;
using DVLD.WinForms.Shared.Notifications;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Applications.InternationalLicenses
{
    public partial class InternationalLicensesTabControl : UserControl, IInternationalLicensesTabView
    {
        private static readonly Image SearchIcon = Properties.Resources.icons8_search_32;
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

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SearchTerm => txtIntlSearch.Text.Trim();

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedFilterIndex => cbIntlStatus.SelectedIndex;

        public InternationalLicensesTabControl()
        {
            InitializeComponent();
            ApplicationsUIHelper.Configure(
                IntlDataGridView,
                intlPaginationFooter,
                IntlActionMenu);

            txtIntlSearch.IconLeft = SearchIcon;
            txtIntlSearch.IconLeftSize = new Size(16, 16);
            txtIntlSearch.TextOffset = new Point(0, 0);

            IntlShowPerson.Image = DriverIcon;
            IntlShowLicense.Image = CardIcon;
            IntlShowHistory.Image = HistoryIcon;

            cbIntlStatus.SelectedIndex = 0;

            _searchDebounce = SearchDebounceHelper.Attach(
                txtIntlSearch,
                () => SearchOrFilterChanged?.Invoke(this, EventArgs.Empty));
            cbIntlStatus.SelectedIndexChanged += (_, _) =>
            {
                _searchDebounce.CancelPending();
                SearchOrFilterChanged?.Invoke(this, EventArgs.Empty);
            };
            intlPaginationFooter.PageRequested += (_, page) => PageRequested?.Invoke(this, page);
            IntlDataGridView.CellMouseDown += OnCellMouseDown;
            IntlActionMenu.Opening += (_, e) => e.Cancel = IntlDataGridView.SelectedRows.Count == 0;

            IntlShowPerson.Click += (_, _) => RaiseIntCellEvent("IntlPersonId", ViewPersonRequested, "Person record ID is unavailable for this entry.");
            IntlShowHistory.Click += (_, _) => RaiseIntCellEvent("IntlPersonId", ViewHistoryRequested, "Person record ID is unavailable for this entry.");
            IntlShowLicense.Click += (_, _) => RaiseIntCellEvent("IntlLocalLicenseId", ViewLicenseRequested, null);

            Disposed += (_, _) =>
            {
                _searchDebounce.Dispose();
                IntlActionMenu.Dispose();
            };

            _screenState = new ScreenStateComponent(this)
                .UsePagination(intlPaginationFooter, useWaitCursor: false);
        }

        public void DisplayItems(IEnumerable<InternationalLicenseRowItem> items)
        {
            IntlDataGridView.SuspendLayout();
            try
            {
                IntlDataGridView.Rows.Clear();
                var list = items ?? Array.Empty<InternationalLicenseRowItem>();

                foreach (var item in list)
                {
                    int rowIndex = IntlDataGridView.Rows.Add();
                    var row = IntlDataGridView.Rows[rowIndex];
                    row.Cells["IntlLicenseId"].Value = item.InternationalLicenseId;
                    row.Cells["FullName"].Value = item.FullName;
                    row.Cells["NationalNo"].Value = item.NationalNo;
                    row.Cells["IntlLocalLicenseId"].Value = item.LocalLicenseId;
                    row.Cells["IntlApplicationId"].Value = item.ApplicationId;
                    row.Cells["IntlIssueDate"].Value = item.IssueDate;
                    row.Cells["IntlExpirationDate"].Value = item.ExpirationDate;
                    row.Cells["Status"].Value = item.StatusLabel;
                    row.Cells["IntlPersonId"].Value = item.PersonId;
                }

                lblIntlMessage.Visible = IntlDataGridView.Rows.Count == 0;
            }
            finally
            {
                IntlDataGridView.ResumeLayout();
            }
        }

        public void DisplayPagination(int pageNumber, int totalPages, int totalCount)
        {
            intlPaginationFooter.DisplayPagination(
                pageNumber,
                totalPages,
                totalCount,
                IntlDataGridView.Rows.Count,
                "international licenses");
        }

        public void SetLoading(bool isLoading) => _screenState.SetLoading(isLoading);

        public void ShowError(string message)
        {
            if (FindForm() is { } form)
                Notifier.ShowError(form, message);
        }

        private void OnCellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0 && e.RowIndex < IntlDataGridView.Rows.Count)
                IntlDataGridView.CurrentCell = IntlDataGridView.Rows[e.RowIndex].Cells["IntlLicenseId"];
        }

        private void RaiseIntCellEvent(string columnName, EventHandler<int>? handler, string? missingMessage)
        {
            if (IntlDataGridView.SelectedRows.Count == 0)
                return;

            if (int.TryParse(IntlDataGridView.SelectedRows[0].Cells[columnName].Value?.ToString(), out int value) && value > 0)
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
