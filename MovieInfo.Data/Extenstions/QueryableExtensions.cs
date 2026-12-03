using Microsoft.EntityFrameworkCore;
using MovieInfo.Core.DTOs.Paging;
 
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Data.Extenstions;

public static class QueryableExtensions
{
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        PaginationParams pagination,
        CancellationToken ct = default)
    {
        var totalItems = await query.CountAsync(ct);

        var items = await query
            .Skip((pagination.Page - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(ct);

        return PagedResult<T>.Create(items, totalItems, pagination);
    }
}
