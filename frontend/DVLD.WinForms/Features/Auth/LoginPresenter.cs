#nullable enable
using DVLD.Contracts.Auth;
using DVLD.Contracts.Enums;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Features.Dashboard;
using System;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Auth
{
    public class LoginPresenter : BasePresenter<ILoginView>
    {
        private readonly IAuthService _authService;
        private readonly IFormFeedback _feedback;
        private readonly IRememberMeService _rememberMeService;

        public LoginPresenter(
            ILoginView view,
            IAuthService authService,
            IFormFeedback feedback,
            AppSession session,
            INavigationService navigationService,
            IRememberMeService? rememberMeService = null)
            : base(view, session, navigationService)
        {
            _authService = authService;
            _feedback = feedback;
            _rememberMeService = rememberMeService ?? new RememberMeService();

            View.LoginRequested += OnLoginRequested;
            View.LoadRequested += OnLoadRequested;
        }

        private void OnLoadRequested(object? sender, EventArgs e)
        {
            if (IsDisposed)
                return;

            LoadRememberedCredentials();
        }

        private async void OnLoginRequested(object? sender, EventArgs e)
        {
            if (IsDisposed)
                return;

            await LoginAsync();
        }

        public void LoadRememberedCredentials()
        {
            if (IsDisposed)
                return;

            var credentials = _rememberMeService.GetStoredCredentials();
            if (credentials.HasValue && !string.IsNullOrWhiteSpace(credentials.Value.Username))
            {
                View.Username = credentials.Value.Username;
                View.Password = credentials.Value.Password;
                View.RememberMe = true;
            }
            else
            {
                View.Username = string.Empty;
                View.Password = string.Empty;
                View.RememberMe = false;
            }
        }

        public async Task LoginAsync()
        {
            if (IsDisposed)
                return;

            var request = new LoginRequest
            {
                Username = View.Username,
                Password = View.Password
            };

            if (!_feedback.Validate(request, View.Errors))
                return;

            View.SetLoading(true);
            ApiResponse<LoginResponse> response = await _authService.LoginAsync(View.Username, View.Password);
            if (IsDisposed)
                return;

            View.SetLoading(false);

            if (!response.IsSuccess || response.Data is null)
            {
                _feedback.ShowApiError(
                    response,
                    View.Errors,
                    fallbackError: "Login failed.",
                    networkError: "Unable to reach the authentication server. Please check your connection and try again.");
                return;
            }

            if (View.RememberMe)
            {
                _rememberMeService.SaveCredentials(View.Username, View.Password);
            }
            else
            {
                _rememberMeService.ClearCredentials();
            }

            _session.UpdateTokens(response.Data.Token);
            _session.Role = response.Data.Role;
            _session.PersonId = response.Data.PersonId;
            _session.UserId = response.Data.UserId;
            _session.Username = response.Data.Username;

            View.HideView();
            _navigationService.ShowForm<AdminDashboardPresenter, IAdminDashboardView>();

            if (!_session.IsLoggedIn && !IsDisposed)
            {
                LoadRememberedCredentials();
                View.ShowView();
            }
            else if (!IsDisposed)
            {
                View.CloseView();
            }
        }

        protected override void OnDisposing()
        {
            View.LoginRequested -= OnLoginRequested;
            View.LoadRequested -= OnLoadRequested;
        }
    }
}
