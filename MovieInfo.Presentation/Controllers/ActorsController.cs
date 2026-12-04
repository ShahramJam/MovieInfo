using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MovieInfo.Core.DTOs.Actors;
using MovieInfo.Core.DTOs.Paging;
using MovieInfo.Service.Contracts;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Presentation.Controllers;

[Route("api/actors")]
[ApiController]
public class ActorsController(IServiceManager services) : ControllerBase
{
    [HttpGet]
    public async Task<Ok<PagedResult<ActorResponse>>> GetActors([FromQuery] PaginationParams pagination, CancellationToken ct = default)
    { 
        return TypedResults.Ok(await services.Actors.GetActorsAsync(pagination, ct));
    }


    [HttpGet("{id:int}", Name = nameof(GetActor))]
    public async Task<Results<Ok<ActorResponse>, NotFound>> GetActor([FromRoute] int id, CancellationToken ct = default)
    {
        var actorResponse = await services.Actors.GetActorByIdAsync(id, ct);
        return actorResponse is null ? TypedResults.NotFound() : TypedResults.Ok(actorResponse);
    }

    [HttpPost]
    public async Task<CreatedAtRoute<ActorResponse>> CreateActor([FromBody] CreateActorRequest request, CancellationToken ct = default)
    {
        var actorResponse = await services.Actors.CreateActorAsync(request, ct);

        return TypedResults.CreatedAtRoute(actorResponse, nameof(GetActor), new { id = actorResponse.Id });
    }

    [HttpPut("{id:int}")]
    public async Task<Results<NoContent, NotFound>> UpdateActor([FromRoute] int id, [FromBody] UpdateActorRequest request, CancellationToken ct = default)
    {
        var updated = await services.Actors.UpdateActorAsync(id, request, ct);

        return updated ? TypedResults.NoContent() : TypedResults.NotFound();
    }

}