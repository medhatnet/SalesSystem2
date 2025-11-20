using System;
using System.Collections.Generic;

namespace SalesSystem.Application.Common.Models
{
    public class PagedResult<T>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public IReadOnlyList<T> Items { get; set; } = Array.Empty<T>();
        public int Page { get; internal set; }
    }
}