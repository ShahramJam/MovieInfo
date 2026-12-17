using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using MovieInfo.Service.Contracts;
using MovieInfo.Shared.DTOs.Actors;
using MovieInfo.Shared.DTOs.Paging;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Presentation.Controllers.v1;

/// <summary>
/// Manages actor records and paginated actor listings.
/// </summary>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")] // URL: /api/v1/actors
[ApiController]
public class ActorsController(IServiceManager services) : ControllerBase
{
    /// <summary>
    /// Retrieves a paginated list of actors.
    /// </summary>
    /// <param name="pagination">Pagination parameters (page number and page size).</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="200">Returns the paginated list of actors.</response>
    [HttpGet]
    public async Task<Ok<PagedResult<ActorResponse>>> GetActors([FromQuery] PaginationParams pagination, CancellationToken ct = default) =>
        TypedResults.Ok(await services.Actors.GetActorsAsync(pagination, ct));

    /// <summary>
    /// Retrieves a specific actor by their unique identifier.
    /// </summary>
    /// <param name="id" example="1">The unique identifier of the actor.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="200">Returns the requested actor.</response>
    /// <response code="404">No actor was found with the specified ID.</response>
    [HttpGet("{id:int}", Name = nameof(GetActor))]
    public async Task<Ok<ActorResponse>> GetActor(int id, CancellationToken ct = default) =>
        TypedResults.Ok(await services.Actors.GetActorByIdAsync(id, ct));

    /// <summary>
    /// Creates a new actor record.
    /// </summary>
    /// <param name="request">The actor details to create.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="201">Returns the newly created actor and its Location header.</response>
    /// <response code="400">The request payload is invalid.</response>
    /// <response code="401">Authentication is required to create an actor.</response>
    /// <response code="409">An actor with conflicting details already exists.</response>
    [HttpPost]
    [Authorize]
    public async Task<CreatedAtRoute<ActorResponse>> CreateActor(CreateActorRequest request, CancellationToken ct = default)
    {
        var created = await services.Actors.CreateActorAsync(request, ct);
        return TypedResults.CreatedAtRoute(created, nameof(GetActor), new { id = created.Id });
    }

    /// <summary>
    /// Updates an existing actor record.
    /// </summary>
    /// <param name="id" example="1">The unique identifier of the actor to update.</param>
    /// <param name="request">The updated actor details.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="204">The actor was successfully updated.</response>
    /// <response code="400">The request payload is invalid.</response>
    /// <response code="401">Authentication is required to update an actor.</response>
    /// <response code="404">No actor was found with the specified ID.</response>
    /// <response code="409">The update conflicts with an existing actor record.</response>
    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<NoContent> UpdateActor(int id, UpdateActorRequest request, CancellationToken ct = default)
    {
        await services.Actors.UpdateActorAsync(id, request, ct);
        return TypedResults.NoContent();
    }
}
