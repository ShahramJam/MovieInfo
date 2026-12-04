using MovieInfo.Core.DTOs.Actors;
using MovieInfo.Core.DTOs.Mappings;
using MovieInfo.Core.DTOs.Paging;
using MovieInfo.Core.Interfaces;
using MovieInfo.Service.Contracts;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Services;

public sealed class ActorService(IUnitOfWork unitOfWork) : IActorService
{
    public async Task<PagedResult<ActorResponse>> GetActorsAsync(PaginationParams pagination, CancellationToken ct = default)
    {
        var pagedActors = await unitOfWork.Actors.GetPagedAsync(pagination, ct);
        return pagedActors.Map(actor => actor.ToResponse());
    }

    public async Task<ActorResponse?> GetActorByIdAsync(int id, CancellationToken ct = default)
    {
        var actor = await unitOfWork.Actors.GetByIdAsync(id, ct);
        return actor?.ToResponse();
    }

    public async Task<ActorResponse> CreateActorAsync(CreateActorRequest request, CancellationToken ct = default)
    {
        var actor = request.ToEntity();
        unitOfWork.Actors.Add(actor);
        await unitOfWork.SaveChangesAsync(ct);
        return actor.ToResponse();
    }

    public async Task<bool> UpdateActorAsync(int id, UpdateActorRequest request, CancellationToken ct = default)
    {
        var actor = await unitOfWork.Actors.FindByIdAsync(id, ct);
        if (actor is null)
        {
            return false;
        }

        request.UpdateEntity(actor);
        await unitOfWork.SaveChangesAsync(ct);
        return true;
    }
}

