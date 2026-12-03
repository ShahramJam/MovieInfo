using System;
using System.Collections.Generic;
using System.Linq;

namespace MovieInfo.Core.DTOs.Paging;

public sealed record PagedResult<T>(
    IReadOnlyList<T> Data,
    PaginationMeta Meta)
{
    public static PagedResult<T> Create(
        IReadOnlyList<T> items,
        int totalItems,
        PaginationParams pagination)
    {
        var totalPages = (int)Math.Ceiling(totalItems / (double)pagination.PageSize);

        return new PagedResult<T>(
            items,
            new PaginationMeta(totalItems, pagination.Page, totalPages, pagination.PageSize));
    }

    public PagedResult<TResult> Map<TResult>(Func<T, TResult> selector) => new([.. Data.Select(selector)], Meta);

}
