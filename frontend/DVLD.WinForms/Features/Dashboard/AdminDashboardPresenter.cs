using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Features.Administration.AuditLogs;
using DVLD.WinForms.Features.Administration.ServiceFees;
using DVLD.WinForms.Features.Administration.Users;
using DVLD.WinForms.Features.Applications;
using DVLD.WinForms.Features.Applications.AddLocalDrivingLicenseApplication;
using DVLD.WinForms.Features.Auth;
using DVLD.WinForms.Features.Drivers;
using DVLD.WinForms.Features.Licenses.DetainRelease;
using DVLD.WinForms.Features.Licenses.InternationalPermit;
using DVLD.WinForms.Features.Licenses.RenewLicense;
using DVLD.WinForms.Features.Licenses.ReplaceLicense;
using DVLD.WinForms.Features.Persons.ManagePeople;
using DVLD.WinForms.Features.Settings;
using DVLD.WinForms.Features.Tests.Appointments.ManageTestAppointments;
using System;

namespace DVLD.WinForms.Features.Dashboard
{
    public class AdminDashboardPresenter : BasePresenter<IAdminDashboardView>
    {
        private readonly IAuthService _authService;
        private readonly IRefreshTokenService _refreshTokenService;
        private bool _isLoggingOut;
        private bool _sessionExpiredHandled;
        private bool _cleanedUp;

        public AdminDashboardPresenter(
            IAdminDashboardView view,
            IAuthService authService,
            AppSession session,
            INavigationService navigationService,
            IRefreshTokenService refreshTokenService)
            : base(view, session, navigationService)
        {
            _authService = authService;
            _refreshTokenService = refreshTokenService;

            View.LoadDashboardRequested += OnLoadDashboardRequested;
            View.LoadApplicationsRequested += OnLoadApplicationsRequested;
            View.NewApplicationRequested += OnNewApplicationRequested;
            View.AccountSettingsRequested += OnAccountSettingsRequested;
            View.TestAppointmentsRequested += OnTestAppointmentsRequested;
            View.RenewLicenseRequested += OnRenewLicenseRequested;
            View.ReplaceLicenseRequested += OnReplaceLicenseRequested;
            View.DetainReleaseRequested += OnDetainReleaseRequested;
            View.InternationalLicenseRequested += OnInternationalLicenseRequested;
            View.PeopleDirectoryRequested += OnPeopleDirectoryRequested;
            View.DriversDirectoryRequested += OnDriversDirectoryRequested;
            View.UsersManagementRequested += OnUsersManagementRequested;
            View.ServiceFeesRequested += OnServiceFeesRequested;
            View.AuditLogsRequested += OnAuditLogsRequested;
            View.BackRequested += OnBackRequested;
            View.ForwardRequested += OnForwardRequested;
            View.RefreshRequested += OnRefreshRequested;
            View.LogoutRequested += OnLogoutRequested;
            View.ViewClosed += OnViewClosed;

            _navigationService.HistoryChanged += HandleHistoryChanged;
            _navigationService.PageHeaderChanged += HandlePageHeaderChanged;
            _navigationService.SetMainContentPanel(View.MainContentPanel);

            _refreshTokenService.OnSessionExpired += HandleSessionExpired;
            _session.ApiConnectionChanged += HandleApiConnectionChanged;

            InitializeCurrentUserBadge();
            View.SetApiConnectionStatus(_session.IsApiOnline);
        }

        private void OnLoadDashboardRequested(object? sender, EventArgs e) => LoadDashboardControl();
        private void OnLoadApplicationsRequested(object? sender, EventArgs e) => LoadApplicationsControl();
        private void OnNewApplicationRequested(object? sender, EventArgs e) => OpenNewApplication();
        private void OnAccountSettingsRequested(object? sender, EventArgs e) => OpenAccountSettings();
        private void OnTestAppointmentsRequested(object? sender, EventArgs e) => _navigationService.NavigateTo<ManageTestAppointmentsPresenter, IManageTestAppointmentsView>();
        private void OnRenewLicenseRequested(object? sender, EventArgs e) => _navigationService.NavigateTo<RenewLicensePresenter, IRenewLicenseView>();
        private void OnReplaceLicenseRequested(object? sender, EventArgs e) => _navigationService.NavigateTo<ReplaceLicensePresenter, IReplaceLicenseView>();
        private void OnDetainReleaseRequested(object? sender, EventArgs e) => _navigationService.NavigateTo<DetainReleaseLicensePresenter, IDetainReleaseLicenseView>();
        private void OnInternationalLicenseRequested(object? sender, EventArgs e) => _navigationService.NavigateTo<InternationalPermitPresenter, IInternationalPermitView>();
        private void OnPeopleDirectoryRequested(object? sender, EventArgs e) => _navigationService.NavigateTo<PeoplePresenter, IPeopleView>();
        private void OnDriversDirectoryRequested(object? sender, EventArgs e) => _navigationService.NavigateTo<DriversPresenter, IDriversView>();
        private void OnUsersManagementRequested(object? sender, EventArgs e) { if (_session.IsAdmin) _navigationService.NavigateTo<UsersPresenter, IUsersView>(); }
        private void OnServiceFeesRequested(object? sender, EventArgs e) { if (_session.IsAdmin) _navigationService.NavigateTo<ServiceFeesPresenter, IServiceFeesView>(); }
        private void OnAuditLogsRequested(object? sender, EventArgs e) { if (_session.IsAdmin) _navigationService.NavigateTo<AuditLogsPresenter, IAuditLogsView>(); }
        private void OnBackRequested(object? sender, EventArgs e) => _navigationService.GoBack();
        private void OnForwardRequested(object? sender, EventArgs e) => _navigationService.GoForward();
        private void OnRefreshRequested(object? sender, EventArgs e) => _navigationService.Refresh();
        private void OnViewClosed(object? sender, EventArgs e) => UnsubscribeAll();

        private void HandleApiConnectionChanged(object? sender, bool isOnline)
        {
            if (!IsDisposed)
                View.SetApiConnectionStatus(isOnline);
        }

        private void InitializeCurrentUserBadge()
        {
            string displayName = string.IsNullOrWhiteSpace(_session.Username)
                ? "Administrator"
                : _session.Username;

            string roleText = _session.IsAdmin ? "● Administrator" : $"● {_session.Role}";

            var parts = displayName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string initials = parts.Length switch
            {
                0 => "AD",
                1 => parts[0].Length >= 2 ? parts[0][..2].ToUpperInvariant() : parts[0].ToUpperInvariant(),
                _ => $"{parts[0][0]}{parts[^1][0]}".ToUpperInvariant()
            };

            View.SetCurrentUserProfile(displayName, roleText, initials);
            View.ApplyRolePermissions(_session.IsAdmin);
        }

        private void OpenAccountSettings()
        {
            if (!_session.IsAdmin)
                return;

            _navigationService.NavigateTo<SettingsPresenter, ISettingsView>();
        }

        private void HandleHistoryChanged(object? sender, EventArgs e)
        {
            if (IsDisposed) return;

            View.UpdateNavigationButtons(_navigationService.CanGoBack, _navigationService.CanGoForward);

            if (_navigationService.CurrentPresenterType is { } presenterType)
            {
                View.SyncActivePage(presenterType);
                if (_navigationService.CurrentPageHeader is { } header)
                    View.SetPageHeaderContext(header);
            }
        }

        private void HandlePageHeaderChanged(object? sender, ShellPageHeaderState? state)
        {
            if (!IsDisposed)
                View.SetPageHeaderContext(state);
        }

        private async void OnLogoutRequested(object? sender, EventArgs e)
        {
            if (_isLoggingOut || IsDisposed)
                return;

            _isLoggingOut = true;
            try
            {
                if (!View.ConfirmSignOut())
                {
                    return;
                }

                string refreshToken = _session.RefreshToken;
                if (!string.IsNullOrWhiteSpace(refreshToken))
                    await _authService.LogoutAsync(refreshToken);

                if (IsDisposed)
                    return;

                _session.Logout();
                View.CloseView();
            }
            finally
            {
                _isLoggingOut = false;
            }
        }

        private void HandleSessionExpired(object? sender, EventArgs e)
        {
            if (IsDisposed)
                return;

            View.RunOnUiThread(() =>
            {
                if (_sessionExpiredHandled || IsDisposed)
                    return;

                _sessionExpiredHandled = true;
                View.ShowSessionExpiredAlert();
                View.CloseView();
            });
        }

        protected override void OnDisposing() => UnsubscribeAll();

        private void UnsubscribeAll()
        {
            if (_cleanedUp)
                return;

            _cleanedUp = true;

            View.LoadDashboardRequested -= OnLoadDashboardRequested;
            View.LoadApplicationsRequested -= OnLoadApplicationsRequested;
            View.NewApplicationRequested -= OnNewApplicationRequested;
            View.AccountSettingsRequested -= OnAccountSettingsRequested;
            View.TestAppointmentsRequested -= OnTestAppointmentsRequested;
            View.RenewLicenseRequested -= OnRenewLicenseRequested;
            View.ReplaceLicenseRequested -= OnReplaceLicenseRequested;
            View.DetainReleaseRequested -= OnDetainReleaseRequested;
            View.InternationalLicenseRequested -= OnInternationalLicenseRequested;
            View.PeopleDirectoryRequested -= OnPeopleDirectoryRequested;
            View.DriversDirectoryRequested -= OnDriversDirectoryRequested;
            View.UsersManagementRequested -= OnUsersManagementRequested;
            View.ServiceFeesRequested -= OnServiceFeesRequested;
            View.AuditLogsRequested -= OnAuditLogsRequested;
            View.BackRequested -= OnBackRequested;
            View.ForwardRequested -= OnForwardRequested;
            View.RefreshRequested -= OnRefreshRequested;
            View.LogoutRequested -= OnLogoutRequested;
            View.ViewClosed -= OnViewClosed;

            _navigationService.HistoryChanged -= HandleHistoryChanged;
            _navigationService.PageHeaderChanged -= HandlePageHeaderChanged;
            _refreshTokenService.OnSessionExpired -= HandleSessionExpired;
            _session.ApiConnectionChanged -= HandleApiConnectionChanged;
        }

        public void LoadDashboardControl()
        {
            _navigationService.NavigateTo<DashboardPresenter, IDashboardView>();
        }

        private void OpenNewApplication()
        {
            _navigationService.NavigateTo<NewLocalDrivingLicensePresenter, INewLocalDrivingLicenseView>(presenter =>
            {
                presenter.LoadPersonInfoStep();
            });
        }

        public void LoadApplicationsControl()
        {
            _navigationService.NavigateTo<ApplicationsPresenter, IApplicationsView>();
        }
    }
}
