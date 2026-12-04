using MovieInfo.Shared.DTOs.Actors;
using MovieInfo.Shared.DTOs.Paging;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Service.Contracts;

public interface IActorService
{
    Task<PagedResult<ActorResponse>> GetActorsAsync(PaginationParams pagination, CancellationToken ct = default);
    Task<ActorResponse> GetActorByIdAsync(int id, CancellationToken ct = default);
    Task<ActorResponse> CreateActorAsync(CreateActorRequest request, CancellationToken ct = default);
    Task UpdateActorAsync(int id, UpdateActorRequest request, CancellationToken ct = default);
}
