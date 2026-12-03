using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MovieInfo.Core.DTOs.Actors;
using MovieInfo.Core.DTOs.Mappings;
using MovieInfo.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.API.Controllers;

[Route("api/actors")]
[ApiController]
public class ActorsController(IUnitOfWork unitOfWork) : ControllerBase
{ 
    [HttpGet]
    public async Task<Ok<IReadOnlyList<ActorResponse>>> GetActors(CancellationToken ct = default)
    {
        var actors = await unitOfWork.Actors.GetAllAsync(ct);

        return TypedResults.Ok<IReadOnlyList<ActorResponse>>(
            [.. actors.Select(actor => actor.ToResponse())]);
    }

    [HttpGet("{id:int}", Name = nameof(GetActor))]
    public async Task<Results<Ok<ActorResponse>, NotFound>> GetActor(int id, CancellationToken ct = default)
    {
        var actor = await unitOfWork.Actors.GetByIdAsync(id, ct);

        return actor is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(actor.ToResponse());
    }

    [HttpPost]
    public async Task<CreatedAtRoute<ActorResponse>> CreateActor(
        CreateActorRequest request,
        CancellationToken ct = default)
    {
        var actor = request.ToEntity();

        unitOfWork.Actors.Add(actor);
        await unitOfWork.SaveChangesAsync(ct);

        return TypedResults.CreatedAtRoute(actor.ToResponse(), nameof(GetActor), new { id = actor.Id });
    }

    [HttpPut("{id:int}")]
    public async Task<Results<NoContent, NotFound>> UpdateActor(
        int id,
        UpdateActorRequest request,
        CancellationToken ct = default)
    {
        var actor = await unitOfWork.Actors.FindByIdAsync(id, ct);
        if (actor is null)
        {
            return TypedResults.NotFound();
        }

        request.UpdateEntity(actor);
        await unitOfWork.SaveChangesAsync(ct);

        return TypedResults.NoContent();
    }
}