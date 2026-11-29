#nullable enable
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using System;

namespace DVLD.WinForms.Features.Applications.DetainedLicenses
{
    public sealed record DetainedLicenseRowItem(
        int DetainId,
        int LicenseId,
        string FullName,
        string NationalNo,
        DateTime DetainDate,
        decimal FineFees,
        string StatusLabel,
        DateTime? ReleaseDate,
        int? ReleaseApplicationId,
        int PersonId,
        bool CanRelease);

    public interface IDetainedLicensesTabView : IPagedListView<DetainedLicenseRowItem>
    {
        event EventHandler<int>? ViewPersonRequested;
        event EventHandler<int>? ViewLicenseRequested;
        event EventHandler<int>? ViewHistoryRequested;
        event EventHandler<int>? ReleaseDetainedLicenseRequested;
        event EventHandler? OpenDetainReleaseScreenRequested;

        int SelectedFilterIndex { get; }
    }
}
