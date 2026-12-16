using Microsoft.Extensions.Logging;
using MovieInfo.Core.Exceptions;
using MovieInfo.Core.Interfaces;
using MovieInfo.Service.Contracts;
using MovieInfo.Services.Logging;
using MovieInfo.Services.Mappings;
using MovieInfo.Shared.DTOs.Actors;
using MovieInfo.Shared.DTOs.Paging;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Services;

public sealed class ActorService(
    IUnitOfWork unitOfWork,
    ILogger<ActorService> logger) : IActorService
{
    public async Task<PagedResult<ActorResponse>> GetActorsAsync(
        PaginationParams pagination,
        CancellationToken ct = default)
    {
        var pagedActors = await unitOfWork.Actors.GetPagedAsync(pagination, ct);
        return pagedActors.Map(actor => actor.ToResponse());
    }

    public async Task<ActorResponse> GetActorByIdAsync(int id, CancellationToken ct = default)
    {
        var actor = await unitOfWork.Actors.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Actor with ID {id} was not found.");

        return actor.ToResponse();
    }

    public async Task<ActorResponse> CreateActorAsync(CreateActorRequest request, CancellationToken ct = default)
    {
        var actor = request.ToEntity();
        unitOfWork.Actors.Add(actor);
        await unitOfWork.SaveChangesAsync(ct);

        logger.ActorCreated(actor.Name, actor.Id);

        return actor.ToResponse();
    }

    public async Task UpdateActorAsync(int id, UpdateActorRequest request, CancellationToken ct = default)
    {
        var actor = await unitOfWork.Actors.FindByIdAsync(id, ct)
            ?? throw new NotFoundException($"Actor with ID {id} was not found.");

        request.UpdateEntity(actor);
        await unitOfWork.SaveChangesAsync(ct);

        logger.ActorUpdated(id);
    }
}
