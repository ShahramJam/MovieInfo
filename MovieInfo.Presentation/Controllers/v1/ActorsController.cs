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

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public sealed class ActorsController(IServiceManager services) : ControllerBase
{
    /// <summary>
    /// Retrieves a paginated list of actors.
    /// </summary>
    /// <param name="pagination">Pagination parameters (page number and page size).</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="200">Returns the paginated list of actors and pagination metadata.</response>
    /// <response code="400">Invalid pagination query parameters.</response>
    [HttpGet]
    public async Task<Ok<PagedResult<ActorResponse>>> GetActors(
        [FromQuery] PaginationParams pagination,
        CancellationToken ct = default)
    {
        var result = await services.Actors.GetActorsAsync(pagination, ct);
        return TypedResults.Ok(result);
    }

    /// <summary>
    /// Retrieves a single actor by its unique identifier.
    /// </summary>
    /// <param name="id" example="1">The unique identifier of the actor.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="200">Returns the requested actor.</response>
    /// <response code="404">No actor was found with the specified ID.</response>
    [HttpGet("{id:int}", Name = nameof(GetActorById))]
    public async Task<Ok<ActorResponse>> GetActorById(int id, CancellationToken ct = default)
    {
        var actor = await services.Actors.GetActorByIdAsync(id, ct);
        return TypedResults.Ok(actor);
    }

    /// <summary>
    /// Creates a new actor record.
    /// </summary>
    /// <param name="request">The actor details to create.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="201">Returns the newly created actor along with its Location header.</response>
    /// <response code="400">The request payload failed validation.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Forbidden - Admin role is required.</response>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<CreatedAtRoute<ActorResponse>> CreateActor(
        [FromBody] CreateActorRequest request,
        CancellationToken ct = default)
    {
        var created = await services.Actors.CreateActorAsync(request, ct);
        return TypedResults.CreatedAtRoute(
            created,
            nameof(GetActorById),
            new { id = created.Id });
    }

    /// <summary>
    /// Updates an existing actor record.
    /// </summary>
    /// <param name="id" example="1">The unique identifier of the actor to update.</param>
    /// <param name="request">The updated actor details.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <response code="204">The actor was successfully updated.</response>
    /// <response code="400">The request payload failed validation.</response>
    /// <response code="401">Authentication is required.</response>
    /// <response code="403">Forbidden - Admin role is required.</response>
    /// <response code="404">No actor was found with the specified ID.</response>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<NoContent> UpdateActor(
        int id,
        [FromBody] UpdateActorRequest request,
        CancellationToken ct = default)
    {
        await services.Actors.UpdateActorAsync(id, request, ct);
        return TypedResults.NoContent();
    }
}
