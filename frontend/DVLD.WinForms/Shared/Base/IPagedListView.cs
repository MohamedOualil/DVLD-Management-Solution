#nullable enable
using System;
using System.Collections.Generic;

namespace DVLD.WinForms.Shared.Base
{
    public interface IPagedListView<TItem>
    {
        event EventHandler<int>? PageRequested;
        event EventHandler? SearchOrFilterChanged;

        string SearchTerm { get; }

        void DisplayItems(IEnumerable<TItem> items);
        void DisplayPagination(int pageNumber, int totalPages, int totalCount);
        void SetLoading(bool isLoading);
        void ShowError(string message);
    }

    public interface ILoadablePagedListView<TItem> : IPagedListView<TItem>
    {
        event EventHandler? LoadRequested;
    }
}
