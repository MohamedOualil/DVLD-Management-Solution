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

            ApiResponse<DashboardOverviewResponse> response = await _dashboardService.GetOverviewAsync(ct);
            if (IsDisposed || response.IsCancelled || ct.IsCancellationRequested)
                return;

            View.SetLoading(false);

            if (!response.IsSuccess || response.Data is null)
            {
                View.DisplayRecentApplications(Array.Empty<GetAllLocalApplicationsResponse>());
                View.SetKpiMetrics(0, 0, 0, 0);
                View.SetPipelineOverview(0, 0, 0, 0);
                View.SetDepartmentOverview(0, "0%", "—");
                View.ShowError(response.GetErrorMessage(
                    "Unable to load dashboard overview.",
                    "Unable to reach the dashboard service."));
                return;
            }

            DashboardOverviewResponse data = response.Data;
            int totalApplications = data.TotalApplications;
            int completedApplications = data.CompletedApplications;
            string completionRateText = totalApplications > 0
                ? $"{(int)Math.Round(data.CompletionRatePercent)}% ({completedApplications}/{totalApplications})"
                : "0%";

            View.DisplayRecentApplications(data.RecentApplications ?? Array.Empty<GetAllLocalApplicationsResponse>());
            View.SetKpiMetrics(totalApplications, data.PendingApplications, completedApplications, data.ActiveSystemOperators);
            View.SetPipelineOverview(data.AwaitingVisionCount, data.AwaitingWrittenCount, data.AwaitingStreetCount, data.ReadyToIssueCount);
            View.SetDepartmentOverview(data.CancelledApplications, completionRateText, FormatLicenseClassDisplayName(data.TopLicenseClassName));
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
