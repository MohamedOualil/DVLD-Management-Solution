#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.Persons;
using DVLD.WinForms.Shared.Dialogs;
using DVLD.WinForms.Shared.Helpers;
using DVLD.WinForms.Shared.Notifications;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Persons.ManagePeople
{
    public partial class PeopleControl : UserControl, IPeopleView
    {
        private bool _canDelete;
        private readonly ScreenStateComponent _screenState;

        public event EventHandler? LoadRequested;
        public event EventHandler<int>? PageRequested;
        public event EventHandler? SearchOrFilterChanged;
        public event EventHandler? AddPersonRequested;
        public event EventHandler<int>? ViewPersonRequested;
        public event EventHandler<int>? EditPersonRequested;
        public event EventHandler<int>? DeletePersonRequested;

        public string SearchTerm => filterBar.SearchText;
        public int SelectedFilterIndex => filterBar.SelectedFilterIndex;

        public PeopleControl()
        {
            InitializeComponent();
            filterBar.SetFilterItems("All Genders", "Male", "Female");

            filterBar.SearchChanged += (_, _) => SearchOrFilterChanged?.Invoke(this, EventArgs.Empty);
            filterBar.FilterChanged += (_, _) => SearchOrFilterChanged?.Invoke(this, EventArgs.Empty);
            filterBar.PrimaryActionClicked += (_, _) => AddPersonRequested?.Invoke(this, EventArgs.Empty);
            paginationBar.PageRequested += (_, page) => PageRequested?.Invoke(this, page);
            peopleGrid.CellContentClick += OnGridCellContentClick;
            peopleGrid.CellDoubleClick += OnGridCellDoubleClick;
            peopleGrid.CellPainting += OnGridCellPainting;
            peopleGrid.KeyDown += OnGridKeyDown;

            DataGridViewUIHelper.AttachSmoothRowHover(
                peopleGrid,
                UITheme.HoverRowBg,
                Color.White,
                UITheme.RowHoverSubtle);

            _screenState = new ScreenStateComponent(this)
                .UsePagination(paginationBar)
                .OnLoadingChanged(isLoading =>
                {
                    filterBar.PrimaryButtonEnabled = !isLoading;
                    if (isLoading && peopleGrid.Rows.Count == 0)
                    {
                        lblEmptyState.Text = "Loading people directory…";
                        lblEmptyState.Visible = true;
                    }
                });
        }

        private void PeopleControl_Load(object? sender, EventArgs e)
        {
            LoadRequested?.Invoke(this, EventArgs.Empty);
        }

        public void DisplayItems(IEnumerable<GetAllPersonResponse> people)
        {
            peopleGrid.SuspendLayout();
            try
            {
                peopleGrid.Rows.Clear();
                if (people is not null)
                {
                    foreach (var person in people)
                    {
                        int rowIndex = peopleGrid.Rows.Add();
                        var row = peopleGrid.Rows[rowIndex];
                        row.Tag = person;
                        row.Cells[colPersonId.Name].Value = person.PersonId;
                        row.Cells[colNationalNo.Name].Value = person.NationalNo;
                        row.Cells[colFullName.Name].Value = BuildFullName(person);
                        row.Cells[colGender.Name].Value = Enum.IsDefined(typeof(Gender), (byte)person.Gender)
                            ? ((Gender)person.Gender).ToString()
                            : "—";
                        row.Cells[colDateOfBirth.Name].Value = person.DateOfBirth;
                        row.Cells[colPhone.Name].Value = person.Phone;
                        row.Cells[colEmail.Name].Value = string.IsNullOrWhiteSpace(person.Email) ? "—" : person.Email;
                    }
                }

                bool hasRows = peopleGrid.Rows.Count > 0;
                bool hasActiveFilter = !string.IsNullOrWhiteSpace(filterBar.SearchText) || filterBar.SelectedFilterIndex > 0;
                lblEmptyState.Text = !hasRows
                    ? (hasActiveFilter ? "No people match the current search filter." : "No people records found.")
                    : string.Empty;
                lblEmptyState.Visible = !hasRows;
                peopleGrid.ClearSelection();
            }
            finally
            {
                peopleGrid.ResumeLayout();
            }
        }

        public void DisplayPagination(int pageNumber, int totalPages, int totalCount)
        {
            paginationBar.DisplayPagination(pageNumber, totalPages, totalCount, peopleGrid.Rows.Count, "people");
            filterBar.CountText = $"{totalCount} {(totalCount == 1 ? "person" : "people")}";
        }

        public void SetLoading(bool isLoading) => _screenState.SetLoading(isLoading);

        public void SetCanDelete(bool canDelete)
        {
            _canDelete = canDelete;
            colDeletePerson.Visible = canDelete;
        }

        public bool ConfirmDelete(int personId)
        {
            GetAllPersonResponse? person = peopleGrid.Rows
                .Cast<DataGridViewRow>()
                .Select(r => r.Tag as GetAllPersonResponse)
                .FirstOrDefault(p => p?.PersonId == personId);

            string detailBadge = person is not null
                ? $"Person #{personId} · {BuildFullName(person)} ({person.NationalNo})"
                : $"Person #{personId}";

            return ConfirmDialog.Confirm(
                this,
                "Delete Person Record",
                "This permanently removes the citizen record from the DVLD registry. This action cannot be undone.",
                confirmText: "Delete Person",
                cancelText: "Cancel",
                tone: ConfirmDialogTone.Danger,
                detailBadge: detailBadge);
        }

        public void ShowSuccess(string message) => Notifier.ShowSuccess(this, message);

        public void ShowError(string message)
        {
            if (peopleGrid.Rows.Count == 0)
            {
                lblEmptyState.Text = message;
                lblEmptyState.Visible = true;
            }

            Notifier.ShowError(this, message);
        }

        private void OnGridKeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                e.Handled = true;
                LoadRequested?.Invoke(this, EventArgs.Empty);
                return;
            }

            if (peopleGrid.SelectedRows.Count == 0 || _screenState.IsLoading)
                return;

            if (!int.TryParse(peopleGrid.SelectedRows[0].Cells[colPersonId.Name].Value?.ToString(), out int personId) || personId <= 0)
                return;

            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                ViewPersonRequested?.Invoke(this, personId);
            }
            else if (e.KeyCode == Keys.Delete && _canDelete)
            {
                e.Handled = true;
                DeletePersonRequested?.Invoke(this, personId);
            }
        }

        private void OnGridCellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (_screenState.IsLoading || e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string colName = peopleGrid.Columns[e.ColumnIndex].Name;
            if (colName != colViewCard.Name && colName != colEditPerson.Name && colName != colDeletePerson.Name)
                return;

            if (!int.TryParse(peopleGrid.Rows[e.RowIndex].Cells[colPersonId.Name].Value?.ToString(), out int personId) || personId <= 0)
                return;

            if (colName == colViewCard.Name)
                ViewPersonRequested?.Invoke(this, personId);
            else if (colName == colEditPerson.Name)
                EditPersonRequested?.Invoke(this, personId);
            else
                DeletePersonRequested?.Invoke(this, personId);
        }

        private void OnGridCellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (_screenState.IsLoading || e.RowIndex < 0)
                return;

            if (int.TryParse(peopleGrid.Rows[e.RowIndex].Cells[colPersonId.Name].Value?.ToString(), out int personId) && personId > 0)
                ViewPersonRequested?.Invoke(this, personId);
        }

        private void OnGridCellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (peopleGrid.Columns[e.ColumnIndex].Name == colFullName.Name)
                DataGridViewUIHelper.DrawAvatarAndName(e);
        }

        private static string BuildFullName(GetAllPersonResponse p) =>
            string.Join(" ", new[] { p.FirstName, p.SecondName, p.ThirdName, p.LastName }
                .Where(s => !string.IsNullOrWhiteSpace(s)));
    }
}
