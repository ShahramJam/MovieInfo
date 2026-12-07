using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MovieInfo.Service.Contracts;
using MovieInfo.Shared.DTOs.Actors;
using MovieInfo.Shared.DTOs.Paging;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Presentation.Controllers.v1;

[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")] // URL: /api/v1/actors
[ApiController]
public class ActorsController(IServiceManager services) : ControllerBase
{
    [HttpGet]
    public async Task<Ok<PagedResult<ActorResponse>>> GetActors([FromQuery] PaginationParams pagination, CancellationToken ct = default) =>
        TypedResults.Ok(await services.Actors.GetActorsAsync(pagination, ct));

    [HttpGet("{id:int}", Name = nameof(GetActor))]
    public async Task<Ok<ActorResponse>> GetActor(int id, CancellationToken ct = default) =>
        TypedResults.Ok(await services.Actors.GetActorByIdAsync(id, ct));

    [HttpPost]
    public async Task<CreatedAtRoute<ActorResponse>> CreateActor(CreateActorRequest request, CancellationToken ct = default)
    {
        var created = await services.Actors.CreateActorAsync(request, ct);
        return TypedResults.CreatedAtRoute(created, nameof(GetActor), new { id = created.Id });
    }

    [HttpPut("{id:int}")]
    public async Task<NoContent> UpdateActor(int id, UpdateActorRequest request, CancellationToken ct = default)
    {
        await services.Actors.UpdateActorAsync(id, request, ct);
        return TypedResults.NoContent();
    }
}
