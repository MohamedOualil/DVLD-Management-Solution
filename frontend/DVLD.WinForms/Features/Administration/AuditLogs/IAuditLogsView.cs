#nullable enable
using DVLD.Contracts.Administration;
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using DVLD.WinForms.Shared.Controls;
using System;

namespace DVLD.WinForms.Features.Administration.AuditLogs
{
    public interface IAuditLogsView : ILoadablePagedListView<AuditLogItemDto>
    {
        int SelectedFilterIndex { get; }
        DateTime FromDate { get; }
        DateTime ToDate { get; }

        void SetSourceBanner(string title, string description, HeaderBadgeTone tone);
    }
}
