#nullable enable
using DVLD.Contracts.LocalLicenseApplications;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Events;
using System;

namespace DVLD.WinForms.Features.Applications.LocalApplications
{
    public interface ILocalApplicationsTabView : IPagedListView<GetAllLocalApplicationsResponse>
    {
        event EventHandler<ApplicationMenuEventArgs>? OpeningActionMenu;
        event EventHandler<PageModeEventArgs>? ApplicationDetailsRequested;
        event EventHandler<int>? CancelApplicationRequested;
        event EventHandler<int>? DeleteApplicationRequested;
        event EventHandler<ScheduleTestEventArgs>? ScheduleTestRequested;
        event EventHandler<int>? IssueDrivingLicenseRequested;
        event EventHandler<int>? ViewLicenseRequested;
        event EventHandler<int>? LicenseHistoryRequested;

        int SelectedFilterIndex { get; }

        bool IsEditOptionEnabled { set; }
        bool IsCancelOptionEnabled { set; }
        bool IsDeleteOptionEnabled { set; }
        bool IsIssueLicenseOptionEnabled { set; }
        bool IsScheduleTestOptionEnabled { set; }
        bool IsViewLicenseOptionEnabled { set; }

        bool IsScheduleVisionTestEnabled { set; }
        bool IsScheduleWrittenTestEnabled { set; }
        bool IsScheduleStreetTestEnabled { set; }

        bool ConfirmCancel(int localApplicationId);
        bool ConfirmDelete(int localApplicationId);
    }
}
