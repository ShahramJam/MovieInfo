using MovieInfo.Core.DTOs.Actors;
using MovieInfo.Core.DTOs.Paging;
using System.Threading;
using System.Threading.Tasks;


namespace MovieInfo.Service.Contracts;

public interface IActorService
{
    Task<PagedResult<ActorResponse>> GetActorsAsync(PaginationParams pagination, CancellationToken ct = default);
    Task<ActorResponse?> GetActorByIdAsync(int id, CancellationToken ct = default);
    Task<ActorResponse> CreateActorAsync(CreateActorRequest request, CancellationToken ct = default);
    Task<bool> UpdateActorAsync(int id, UpdateActorRequest request, CancellationToken ct = default);
}
