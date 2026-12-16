#nullable enable
using DVLD.Contracts.Users;
using DVLD.WinForms.Shared.Controls;
using DVLD.WinForms.Shared.Dialogs;
using DVLD.WinForms.Shared.Helpers;
using DVLD.WinForms.Shared.Notifications;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD.WinForms.Features.Administration.Users
{
    public partial class UsersControl : UserControl, IUsersView
    {
        private bool _isAdmin;
        private readonly ScreenStateComponent _screenState;

        public event EventHandler? LoadRequested;
        public event EventHandler<int>? PageRequested;
        public event EventHandler? SearchOrFilterChanged;
        public event EventHandler? AddUserRequested;
        public event EventHandler<int>? ViewPersonRequested;
        public event EventHandler<int>? EditUserRequested;
        public event EventHandler<int>? ChangePasswordRequested;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SearchTerm => filterBar.SearchText;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedFilterIndex => filterBar.SelectedFilterIndex;

        public UsersControl()
        {
            InitializeComponent();
            DoubleBuffered = true;
            DataGridViewUIHelper.AttachSmoothRowHover(usersGrid, UITheme.HoverRowBg, Color.White, Color.FromArgb(250, 252, 255));

            filterBar.SetFilterItems("Active Users", "Inactive Users", "All Users");

            filterBar.SearchChanged += (_, _) => SearchOrFilterChanged?.Invoke(this, EventArgs.Empty);
            filterBar.FilterChanged += (_, _) => SearchOrFilterChanged?.Invoke(this, EventArgs.Empty);
            filterBar.PrimaryActionClicked += (_, _) => AddUserRequested?.Invoke(this, EventArgs.Empty);
            paginationBar.PageRequested += (_, page) => PageRequested?.Invoke(this, page);
            usersGrid.CellContentClick += OnGridCellContentClick;
            usersGrid.CellDoubleClick += OnGridCellDoubleClick;
            usersGrid.CellPainting += OnCellPainting;

            _screenState = new ScreenStateComponent(this)
                .UsePagination(paginationBar);
        }

        public void NotifyPasswordUpdatedAndReturnToSignIn()
        {
            ConfirmDialog.Alert(
                FindForm(),
                "Password Updated",
                "Your password has been updated and active sessions were revoked for security. Please sign in again with your new password.",
                okText: "Return to Sign In",
                tone: ConfirmDialogTone.Info);

            FindForm()?.Close();
        }

        private void UsersControl_Load(object? sender, EventArgs e)
        {
            LoadRequested?.Invoke(this, EventArgs.Empty);
        }

        public void SetAdminAccessState(bool isAdmin, string title, string description, HeaderBadgeTone tone)
        {
            _isAdmin = isAdmin;
            statusBanner.SetBanner(title, description, tone);
            filterBar.ShowPrimaryButton = isAdmin;
            colEditUser.Visible = isAdmin;
            colChangePassword.Visible = isAdmin;

            if (!isAdmin)
            {
                usersGrid.Rows.Clear();
                lblEmptyState.Text = description;
                lblEmptyState.Visible = true;
            }
        }

        public void DisplayItems(IEnumerable<UsersListResponse> users)
        {
            usersGrid.SuspendLayout();
            try
            {
                usersGrid.Rows.Clear();
                if (users is not null)
                {
                    foreach (var user in users)
                    {
                        int rowIndex = usersGrid.Rows.Add();
                        var row = usersGrid.Rows[rowIndex];
                        row.Tag = user;
                        row.Cells[colUserId.Name].Value = user.UserId;
                        row.Cells[colPersonId.Name].Value = user.PersonId;
                        row.Cells[colFullName.Name].Value = user.FullName ?? "—";
                        row.Cells[colUserName.Name].Value = user.UserName ?? "—";
                        row.Cells[colRole.Name].Value = user.Role.ToString();
                        row.Cells[colStatus.Name].Value = user.IsActive ? "Active" : "Inactive";
                    }
                }
            }
            finally
            {
                usersGrid.ResumeLayout();
            }

            bool hasRows = usersGrid.Rows.Count > 0;
            lblEmptyState.Text = !hasRows
                ? (string.IsNullOrWhiteSpace(filterBar.SearchText)
                    ? "No user accounts found for this filter."
                    : "No user accounts match your search.")
                : string.Empty;
            lblEmptyState.Visible = !hasRows;
        }

        public void DisplayPagination(int pageNumber, int totalPages, int totalCount)
        {
            paginationBar.DisplayPagination(pageNumber, totalPages, totalCount, usersGrid.Rows.Count, "users");
            filterBar.CountText = $"{totalCount} {(totalCount == 1 ? "user" : "users")}";
        }

        public void SetLoading(bool isLoading) => _screenState.SetLoading(isLoading);

        public void ShowSuccess(string message) => Notifier.ShowSuccess(this, message);

        public void ShowError(string message)
        {
            if (usersGrid.Rows.Count == 0)
            {
                lblEmptyState.Text = message;
                lblEmptyState.Visible = true;
            }

            Notifier.ShowError(this, message);
        }

        private void OnGridCellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= usersGrid.Rows.Count || e.ColumnIndex < 0)
                return;

            string colName = usersGrid.Columns[e.ColumnIndex].Name;
            var row = usersGrid.Rows[e.RowIndex];

            if (colName == colViewPerson.Name &&
                int.TryParse(row.Cells[colPersonId.Name].Value?.ToString(), out int personId) &&
                personId > 0)
            {
                ViewPersonRequested?.Invoke(this, personId);
            }
            else if (_isAdmin &&
                     colName == colEditUser.Name &&
                     int.TryParse(row.Cells[colUserId.Name].Value?.ToString(), out int editUserId) &&
                     editUserId > 0)
            {
                EditUserRequested?.Invoke(this, editUserId);
            }
            else if (_isAdmin &&
                     colName == colChangePassword.Name &&
                     int.TryParse(row.Cells[colUserId.Name].Value?.ToString(), out int pwdUserId) &&
                     pwdUserId > 0)
            {
                ChangePasswordRequested?.Invoke(this, pwdUserId);
            }
        }

        private void OnGridCellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (!_isAdmin || e.RowIndex < 0 || e.RowIndex >= usersGrid.Rows.Count || e.ColumnIndex < 0)
                return;

            string colName = usersGrid.Columns[e.ColumnIndex].Name;
            if (colName == colViewPerson.Name || colName == colEditUser.Name || colName == colChangePassword.Name)
                return;

            if (int.TryParse(usersGrid.Rows[e.RowIndex].Cells[colUserId.Name].Value?.ToString(), out int userId) && userId > 0)
                EditUserRequested?.Invoke(this, userId);
        }

        private void OnCellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string columnName = usersGrid.Columns[e.ColumnIndex].Name;
            if (columnName == colFullName.Name)
            {
                DataGridViewUIHelper.DrawAvatarAndName(e);
            }
            else if (columnName == colRole.Name)
            {
                string role = e.Value?.ToString() ?? "Employee";
                bool isAdminRole = string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase);
                DataGridViewUIHelper.DrawStatusBadge(
                    e,
                    isAdminRole ? UITheme.ExamBadgeBg : UITheme.NeutralBg,
                    isAdminRole ? UITheme.ExamBadgeText : UITheme.NeutralText,
                    role);
            }
            else if (columnName == colStatus.Name)
            {
                bool isInactive = string.Equals(e.Value?.ToString(), "Inactive", StringComparison.OrdinalIgnoreCase);
                if (isInactive)
                    DataGridViewUIHelper.DrawStatusBadge(e, UITheme.DangerBg, UITheme.DangerText, "Inactive");
                else
                    DataGridViewUIHelper.DrawStatusBadge(e);
            }
        }
    }
}
