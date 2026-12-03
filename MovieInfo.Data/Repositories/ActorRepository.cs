using Microsoft.EntityFrameworkCore;
using MovieInfo.Core.DTOs.Paging;
using MovieInfo.Core.Interfaces;
using MovieInfo.Core.Models;
using MovieInfo.Data.Context;
using MovieInfo.Data.Extenstions;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Data.Repositories;

public sealed class ActorRepository(MovieInfoDbContext context) : IActorRepository
{ 
    public Task<List<Actor>> GetAllAsync(CancellationToken ct = default)
    {
        return context.Actors
            .AsNoTracking()
            .OrderBy(actor => actor.Name)
            .ToListAsync(ct);
    }

    public Task<Actor?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return context.Actors
            .AsNoTracking()
            .FirstOrDefaultAsync(actor => actor.Id == id, ct);
    }

    public async Task<Actor?> FindByIdAsync(int id, CancellationToken ct = default)
    {
        return await context.Actors.FindAsync(new object?[] { id }, ct);
    }

    public async Task<List<Actor>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var uniqueIds = ids.Distinct().ToArray();
        return await context.Actors
            .Where(actor => uniqueIds.Contains(actor.Id))
            .ToListAsync(ct);
    }

    public void Add(Actor actor)
    {
        context.Actors.Add(actor);
    }

    public async Task<PagedResult<Actor>> GetPagedAsync(
        PaginationParams pagination,
        CancellationToken ct = default)
    {
        return await context.Actors.AsNoTracking().OrderBy(a => a.Name).ToPagedResultAsync(pagination, ct); 
    }

}