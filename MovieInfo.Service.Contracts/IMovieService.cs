using Microsoft.AspNetCore.JsonPatch;
using MovieInfo.Shared.DTOs.Actors;
using MovieInfo.Shared.DTOs.MovieActors;
using MovieInfo.Shared.DTOs.Movies;
using MovieInfo.Shared.DTOs.Paging;
using System.Threading;
using System.Threading.Tasks;


namespace MovieInfo.Service.Contracts;

public interface IMovieService
{
    Task<PagedResult<MovieResponse>> GetMoviesAsync(MovieQueryParams queryParams, CancellationToken ct = default);
    Task<MovieResponse> GetMovieByIdAsync(int id, bool withActors, CancellationToken ct = default);
    Task<MovieDetailResponse> GetMovieDetailsByIdAsync(int id, CancellationToken ct = default);
    Task<MovieResponse> CreateMovieAsync(CreateMovieRequest request, CancellationToken ct = default);
    Task UpdateMovieAsync(int id, UpdateMovieRequest request, CancellationToken ct = default);
    Task PatchMovieAsync(int id, JsonPatchDocument<PatchMovieDto> patchDoc, CancellationToken ct = default);
    Task DeleteMovieAsync(int id, CancellationToken ct = default);
    Task<ActorResponse> AddActorToMovieAsync(int movieId, AddMovieActorRequest request, CancellationToken ct = default);
    Task<ActorResponse> AddActorRoleToMovieAsync(int movieId, int actorId, AddMovieActorRoleRequest request, CancellationToken ct = default);
}
