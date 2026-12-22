#nullable enable
using DVLD.WinForms.Shared.Infrastructure;
using DVLD.WinForms.Shared.Base;
using System;

namespace DVLD.WinForms.Features.Applications.InternationalLicenses
{
    public sealed record InternationalLicenseRowItem(
        int InternationalLicenseId,
        string FullName,
        string NationalNo,
        int LocalLicenseId,
        int ApplicationId,
        DateTime IssueDate,
        DateTime ExpirationDate,
        string StatusLabel,
        int PersonId);

    public interface IInternationalLicensesTabView : IPagedListView<InternationalLicenseRowItem>
    {
        event EventHandler<int>? ViewPersonRequested;
        event EventHandler<int>? ViewLicenseRequested;
        event EventHandler<int>? ViewHistoryRequested;

        int SelectedFilterIndex { get; }
    }
}
