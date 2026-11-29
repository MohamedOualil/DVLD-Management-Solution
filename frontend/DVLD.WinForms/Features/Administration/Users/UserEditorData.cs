#nullable enable
using DVLD.Contracts.Enums;

namespace DVLD.WinForms.Features.Administration.Users
{
    public sealed record UserEditorCreateData(
        int PersonId,
        string Username,
        Role SelectedRole,
        bool IsActive,
        string Password,
        string ConfirmPassword);

    public sealed record UserEditorEditData(
        Role SelectedRole,
        bool IsActive,
        bool IsSelfEdit);

    public sealed record UserPersonLookupData(string Query);
}
