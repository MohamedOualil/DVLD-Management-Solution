#nullable enable
using DVLD.Contracts.Drivers;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using System;

namespace DVLD.WinForms.Features.Drivers
{
    public interface IDriversView : ILoadablePagedListView<DriversListResponse>
    {
        event EventHandler? RefreshRequested;
        event EventHandler<int>? ViewPersonRequested;
        event EventHandler<int>? ViewLicenseHistoryRequested;

        int SelectedFilterIndex { get; }
    }
}
