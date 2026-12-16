using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace DVLD.Contracts.Common
{
    public sealed class PagedList<T>
    {
        public IReadOnlyList<T> Items => _items.AsReadOnly();

        private readonly List<T> _items;
        public int PageNumber { get; }
        public int PageSize { get; }
        public int TotalCount { get; }
        public int TotalPages { get; }

        public bool HasNextPage => PageNumber < TotalPages;
        public bool HasPreviousPage => PageNumber > 1;

        [JsonConstructor]
        public PagedList(IReadOnlyList<T> items, int totalCount, int pageNumber, int pageSize)
        {
            _items = items?.ToList() ?? [];
            PageNumber = pageNumber;
            PageSize = pageSize;
            TotalCount = totalCount;

            TotalPages = pageSize > 0
                ? (int)Math.Ceiling(totalCount / (double)pageSize)
                : 0;
        }
    }
}
