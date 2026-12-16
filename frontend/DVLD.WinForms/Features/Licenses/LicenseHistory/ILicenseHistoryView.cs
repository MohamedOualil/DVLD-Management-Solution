#nullable enable
using DVLD.Contracts.Persons;
using System;
using System.Collections.Generic;

namespace DVLD.WinForms.Features.Licenses.LicenseHistory
{
    public sealed record LocalLicenseHistoryRowItem(
        int LicenseId,
        int LocalId,
        string ClassName,
        DateTime IssueDate,
        DateTime ExpirationDate,
        string StatusLabel);

    public sealed record InternationalLicenseHistoryRowItem(
        int InternationalLicenseId,
        int ApplicationId,
        int LicenseId,
        DateTime IssueDate,
        DateTime ExpirationDate,
        string StatusLabel);

    public interface ILicenseHistoryView
    {
        event EventHandler<int>? ViewLocalLicenseRequested;
        event EventHandler<int>? ViewInternationalLicenseRequested;
        event EventHandler<int>? LocalPageRequested;
        event EventHandler<int>? InternationalPageRequested;
        event EventHandler? FilterChanged;
        event EventHandler? CloseRequested;

        string FilterText { get; }

        void DisplayPerson(PersonResponse person);
        void DisplayLocalLicenses(IEnumerable<LocalLicenseHistoryRowItem> licenses, string? emptyMessage = null);
        void DisplayInternationalLicenses(IEnumerable<InternationalLicenseHistoryRowItem> licenses, string? emptyMessage = null);
        void SetDriverStanding(bool hasAnyRecords, bool hasActiveLicense);
        void DisplayLocalPagination(int pageNumber, int totalPages, int totalCount);
        void DisplayInternationalPagination(int pageNumber, int totalPages, int totalCount);
        void SetLocalLoading(bool isLoading);
        void SetInternationalLoading(bool isLoading);
        void ShowError(string message);
    }
}
