using DVLD.Contracts.LocalLicenseApplications;
using System;
using System.Collections.Generic;

namespace DVLD.WinForms.Features.Dashboard
{
    public interface IDashboardView
    {
        event EventHandler? LoadRequested;
        event EventHandler? ViewAllApplicationsRequested;
        event EventHandler<int>? OpenApplicationDetailsRequested;

        void SetWelcomeHeader(string displayName, string roleText, string currentDateText);
        void SetKpiMetrics(int totalApplications, int pendingApplications, int completedApplications, int activeUsers);
        void SetPipelineOverview(int awaitingVision, int awaitingWritten, int awaitingStreet, int readyToIssue);
        void SetDepartmentOverview(int cancelledApplications, string completionRateText, string topLicenseClass);
        void DisplayRecentApplications(IEnumerable<GetAllLocalApplicationsResponse> applications);
        void SetLoading(bool isLoading);
        void ShowError(string message);
    }
}
