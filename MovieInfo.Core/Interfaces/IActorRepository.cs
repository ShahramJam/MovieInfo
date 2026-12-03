using MovieInfo.Core.DTOs.Paging;
using MovieInfo.Core.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Core.Interfaces;

public interface IActorRepository
{
    Task<List<Actor>> GetAllAsync(CancellationToken ct = default);
    Task<Actor?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Actor?> FindByIdAsync(int id, CancellationToken ct = default);
    Task<List<Actor>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);
    void Add(Actor actor);
    Task<PagedResult<Actor>> GetPagedAsync(PaginationParams pagination, CancellationToken ct = default);
    
}