#nullable enable
using DVLD.Contracts.Enums;
using DVLD.Contracts.Users;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Controls;
using System;

namespace DVLD.WinForms.Features.Administration.Users
{
    public enum UserEditorMode
    {
        Create,
        EditRoleAndStatus,
        ChangePassword
    }

    public interface IUserEditorView : IEditorDialogView
    {
        event EventHandler? LookupPersonRequested;
        event EventHandler? LookupInputChanged;

        string PersonLookupQuery { get; }
        string UsernameInput { get; }
        Role SelectedRole { get; }
        bool IsActiveInput { get; }
        string CurrentPasswordInput { get; }
        string PasswordInput { get; }
        string ConfirmPasswordInput { get; }

        void SetCreateMode();
        void SetEditMode(UserResponse user, bool isSelf);
        void SetChangePasswordMode(UserResponse user, bool isSelf);
        void SetLookupBusy(bool isBusy);
        void DisplayLinkedPerson(int personId, string fullName, string nationalNo);
        void ClearLinkedPerson();
        void SetStatusBanner(string title, string description, HeaderBadgeTone tone);
    }
}
