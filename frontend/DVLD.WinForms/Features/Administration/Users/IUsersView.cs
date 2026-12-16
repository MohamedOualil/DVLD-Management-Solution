#nullable enable
using DVLD.Contracts.Users;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Controls;
using System;

namespace DVLD.WinForms.Features.Administration.Users
{
    public interface IUsersView : ILoadablePagedListView<UsersListResponse>
    {
        event EventHandler? AddUserRequested;
        event EventHandler<int>? ViewPersonRequested;
        event EventHandler<int>? EditUserRequested;
        event EventHandler<int>? ChangePasswordRequested;

        int SelectedFilterIndex { get; }

        void SetAdminAccessState(bool isAdmin, string title, string description, HeaderBadgeTone tone);
        void ShowSuccess(string message);
        void NotifyPasswordUpdatedAndReturnToSignIn();
    }
}
