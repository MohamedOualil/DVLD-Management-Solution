#nullable enable
using DVLD.Contracts.Administration;
using DVLD.Contracts.Common;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared;
using DVLD.WinForms.Shared.Controls;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DVLD.WinForms.Features.Administration.AuditLogs
{
    public class AuditLogsPresenter : PagedListPresenterBase<IAuditLogsView, AuditLogItemDto>
    {
        private readonly IAdministrationService _administrationService;

        public AuditLogsPresenter(
            IAuditLogsView view,
            IAdministrationService administrationService,
            AppSession session,
            INavigationService navigationService)
            : base(view, session, navigationService)
        {
            _administrationService = administrationService;
        }

        protected override int PageSize => 15;
        protected override string LoadFailedFallbackMessage => "Unable to load audit log entries.";
        protected override string EndpointErrorMessage => "Unable to reach audit logs endpoint.";

        protected override object CaptureFilters()
        {
            string statusFilter = View.SelectedFilterIndex switch
            {
                1 => "Success",
                2 => "Failed",
                _ => "All"
            };

            return (View.SearchTerm, statusFilter, View.FromDate, View.ToDate);
        }

        protected override Task<ApiResponse<PagedList<AuditLogItemDto>>> FetchPageAsync(
            int pageNumber,
            int pageSize,
            object? filterSnapshot,
            CancellationToken cancellationToken)
        {
            var (searchTerm, statusFilter, fromDate, toDate) =
                ((string SearchTerm, string StatusFilter, DateTime FromDate, DateTime ToDate))filterSnapshot!;
            return _administrationService.GetAuditLogsAsync(
                pageNumber,
                pageSize,
                searchTerm,
                statusFilter,
                fromDate,
                toDate,
                cancellationToken);
        }

        protected override void OnPageLoaded(PagedList<AuditLogItemDto> data, PagedList<AuditLogItemDto> page)
        {
            View.SetSourceBanner(
                "Live Audit Stream Connected",
                $"Streaming server audit telemetry ({page.TotalCount} total records).",
                HeaderBadgeTone.Success);
        }

        protected override void OnLoadError(string message, bool isNetworkError)
        {
            View.SetSourceBanner(
                isNetworkError ? "Connection Error" : "Audit Load Failed",
                message,
                HeaderBadgeTone.Danger);
        }
    }
}
