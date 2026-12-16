using DVLD.WinForms.Shared.Infrastructure;
using System;

namespace DVLD.WinForms.Features.Dashboard
{
    public interface IAdminDashboardView
    {
        object MainContentPanel { get; }
        event EventHandler? LoadDashboardRequested;
        event EventHandler? LoadApplicationsRequested;
        event EventHandler? NewApplicationRequested;
        event EventHandler? AccountSettingsRequested;
        event EventHandler? TestAppointmentsRequested;
        event EventHandler? RenewLicenseRequested;
        event EventHandler? ReplaceLicenseRequested;
        event EventHandler? DetainReleaseRequested;
        event EventHandler? InternationalLicenseRequested;
        event EventHandler? PeopleDirectoryRequested;
        event EventHandler? DriversDirectoryRequested;
        event EventHandler? UsersManagementRequested;
        event EventHandler? ServiceFeesRequested;
        event EventHandler? AuditLogsRequested;
        event EventHandler? LogoutRequested;
        event EventHandler? BackRequested;
        event EventHandler? ForwardRequested;
        event EventHandler? RefreshRequested;
        event EventHandler? ViewClosed;

        void SetCurrentUserProfile(string displayName, string roleText, string initials);
        void ApplyRolePermissions(bool isAdmin);
        void UpdateNavigationButtons(bool canGoBack, bool canGoForward);
        void SyncActivePage(Type presenterType);
        void SetPageHeaderContext(ShellPageHeaderState? header);
        void SetApiConnectionStatus(bool isOnline);
        bool ConfirmSignOut();
        void RunOnUiThread(Action action);
        void ShowSessionExpiredAlert();
        void CloseView();
    }
}
