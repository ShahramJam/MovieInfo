using Microsoft.AspNetCore.JsonPatch;
using MovieInfo.Core.DTOs.Actors;
using MovieInfo.Core.DTOs.MovieActors;
using MovieInfo.Core.DTOs.Movies;
using MovieInfo.Core.DTOs.Paging;
using System.Threading;
using System.Threading.Tasks;


namespace MovieInfo.Service.Contracts;

public interface IMovieService
{
    Task<PagedResult<MovieResponse>> GetMoviesAsync(MovieQueryParams queryParams, CancellationToken ct = default);
    Task<MovieResponse?> GetMovieByIdAsync(int id, bool withActors, CancellationToken ct = default);
    Task<MovieDetailResponse?> GetMovieDetailsByIdAsync(int id, CancellationToken ct = default);
    Task<MovieResponse> CreateMovieAsync(CreateMovieRequest request, CancellationToken ct = default);
    Task<bool> UpdateMovieAsync(int id, UpdateMovieRequest request, CancellationToken ct = default);
    Task<bool> PatchMovieAsync(int id, JsonPatchDocument<PatchMovieDto> patchDoc, CancellationToken ct = default);
    Task<bool> DeleteMovieAsync(int id, CancellationToken ct = default);
    Task<ActorResponse?> AddActorToMovieAsync(int movieId, AddMovieActorRequest request, CancellationToken ct = default);
    Task<ActorResponse?> AddActorRoleToMovieAsync(int movieId, int actorId, AddMovieActorRoleRequest request, CancellationToken ct = default);
}
