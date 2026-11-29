using DVLD.Contracts.Dashboard;
using DVLD.Contracts.LocalLicenseApplications;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Features.Applications;
using DVLD.WinForms.Features.Applications.Detail;
using DVLD.WinForms.Shared.Enums;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Dashboard
{
    public class DashboardPresenter : BasePresenter<IDashboardView>
    {
        private readonly IDashboardService _dashboardService;

        public DashboardPresenter(
            IDashboardView view,
            IDashboardService dashboardService,
            AppSession session,
            INavigationService navigationService)
            : base(view, session, navigationService)
        {
            _dashboardService = dashboardService;

            View.LoadRequested += OnLoadRequested;
            View.ViewAllApplicationsRequested += OnViewAllApplicationsRequested;
            View.OpenApplicationDetailsRequested += OnOpenApplicationDetailsRequested;
        }

        private async void OnLoadRequested(object? sender, EventArgs e)
        {
            if (IsDisposed) return;

            string displayName = string.IsNullOrWhiteSpace(_session.Username)
                ? "Administrator"
                : _session.Username;
            string roleText = _session.IsAdmin ? "Administrator" : _session.Role.ToString();
            string dateText = DateTime.Now.ToString("ddd, MMM dd, yyyy");

            View.SetWelcomeHeader(displayName, roleText, dateText);

            await LoadOverviewDataAsync();
        }

        private async Task LoadOverviewDataAsync()
        {
            if (IsDisposed) return;

            CancellationToken ct = ResetLoadToken();
            View.SetLoading(true);

            int totalApplications = 0;
            int pendingApplications = 0;
            int completedApplications = 0;
            int cancelledApplications = 0;
            int activeUsers = 0;

            int awaitingVision = 0;
            int awaitingWritten = 0;
            int awaitingStreet = 0;
            int readyToIssue = 0;
            double completionRatePercent = 0;
            string topLicenseClass = "—";
            bool loadFailed = false;
            string? loadError = null;

            try
            {
                var response = await _dashboardService.GetOverviewAsync(ct);
                if (IsDisposed || ct.IsCancellationRequested) return;

                if (response.IsSuccess && response.Data is not null)
                {
                    DashboardOverviewResponse data = response.Data;
                    totalApplications = data.TotalApplications;
                    pendingApplications = data.PendingApplications;
                    completedApplications = data.CompletedApplications;
                    cancelledApplications = data.CancelledApplications;
                    activeUsers = data.ActiveSystemOperators;

                    awaitingVision = data.AwaitingVisionCount;
                    awaitingWritten = data.AwaitingWrittenCount;
                    awaitingStreet = data.AwaitingStreetCount;
                    readyToIssue = data.ReadyToIssueCount;
                    completionRatePercent = data.CompletionRatePercent;
                    topLicenseClass = FormatLicenseClassDisplayName(data.TopLicenseClassName);

                    View.DisplayRecentApplications(data.RecentApplications ?? Array.Empty<GetAllLocalApplicationsResponse>());
                }
                else
                {
                    loadFailed = true;
                    loadError = response.GetErrorMessage("Unable to load dashboard overview.");
                    View.DisplayRecentApplications(Array.Empty<GetAllLocalApplicationsResponse>());
                }
            }
            catch (Exception ex) when (IsCallerCancellation(ex, ct))
            {
                return;
            }
            catch
            {
                if (!IsDisposed && !ct.IsCancellationRequested)
                {
                    loadFailed = true;
                    loadError = "Unable to reach the dashboard service.";
                    View.DisplayRecentApplications(Array.Empty<GetAllLocalApplicationsResponse>());
                }
            }
            finally
            {
                if (!IsDisposed && !ct.IsCancellationRequested)
                {
                    string completionRateText = totalApplications > 0
                        ? $"{(int)Math.Round(completionRatePercent)}% ({completedApplications}/{totalApplications})"
                        : "0%";

                    View.SetKpiMetrics(totalApplications, pendingApplications, completedApplications, activeUsers);
                    View.SetPipelineOverview(awaitingVision, awaitingWritten, awaitingStreet, readyToIssue);
                    View.SetDepartmentOverview(cancelledApplications, completionRateText, topLicenseClass);
                    View.SetLoading(false);

                    if (loadFailed && !string.IsNullOrWhiteSpace(loadError))
                        View.ShowError(loadError);
                }
            }
        }

        private static string FormatLicenseClassDisplayName(string? className)
        {
            if (string.IsNullOrWhiteSpace(className))
                return "—";

            string trimmed = className.Trim();
            const string classPrefix = "Class ";
            if (trimmed.StartsWith(classPrefix, StringComparison.OrdinalIgnoreCase))
            {
                int dashIndex = trimmed.IndexOf(" - ", StringComparison.Ordinal);
                if (dashIndex > 0 && dashIndex + 3 < trimmed.Length)
                    return trimmed[(dashIndex + 3)..].Trim();
            }

            return trimmed;
        }

        private void OnViewAllApplicationsRequested(object? sender, EventArgs e)
        {
            if (IsDisposed) return;

            _navigationService.NavigateTo<ApplicationsPresenter, IApplicationsView>();
        }

        private void OnOpenApplicationDetailsRequested(object? sender, int localApplicationId)
        {
            if (IsDisposed || localApplicationId <= 0) return;

            _navigationService.NavigateTo<ApplicationDetailPresenter, IApplicationDetailView>(
                presenter => presenter.LoadApplicationDetails(localApplicationId, StatusMode.ViewMode));
        }

        protected override void OnDisposing()
        {
            View.LoadRequested -= OnLoadRequested;
            View.ViewAllApplicationsRequested -= OnViewAllApplicationsRequested;
            View.OpenApplicationDetailsRequested -= OnOpenApplicationDetailsRequested;
        }
    }
}
