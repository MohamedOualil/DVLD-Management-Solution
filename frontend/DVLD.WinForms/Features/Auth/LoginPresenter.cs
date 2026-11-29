#nullable enable
using DVLD.Contracts.Auth;
using DVLD.Contracts.Enums;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Features.Dashboard;
using System;
using System.Threading.Tasks;

using DVLD.WinForms.Shared.Validation;

namespace DVLD.WinForms.Features.Auth
{
    public class LoginPresenter : BasePresenter<ILoginView>
    {
        private readonly IAuthService _authService;
        private readonly IValidationService _validation;
        private readonly IRememberMeService _rememberMeService;

        public LoginPresenter(
            ILoginView view,
            IAuthService authService,
            IValidationService validation,
            AppSession session,
            INavigationService navigationService,
            IRememberMeService? rememberMeService = null)
            : base(view, session, navigationService)
        {
            _authService = authService;
            _validation = validation;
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

            if (!TryValidate(_validation, request, actionVerb: "signing in"))
                return;

            View.SetLoading(true);

            ApiResponse<LoginResponse> result;
            try
            {
                result = await _authService.LoginAsync(View.Username, View.Password);
            }
            catch
            {
                if (!IsDisposed)
                {
                    View.Errors.ShowGlobalError("Unable to reach the authentication server. Please check your connection and try again.");
                }

                return;
            }
            finally
            {
                if (!IsDisposed)
                {
                    View.SetLoading(false);
                }
            }

            if (IsDisposed)
            {
                return;
            }

            if (!result.IsSuccess || result.Data is null)
            {
                ApplyApiError(result.Error, "Login failed.", actionVerb: "signing in");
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

            _session.UpdateTokens(result.Data.Token);
            _session.Role = result.Data.Role;
            _session.PersonId = result.Data.PersonId;
            _session.UserId = result.Data.UserId;
            _session.Username = result.Data.Username;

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
