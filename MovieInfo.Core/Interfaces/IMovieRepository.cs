using MovieInfo.Core.Models;
using MovieInfo.Shared.DTOs.Movies;
using MovieInfo.Shared.DTOs.Paging;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Core.Interfaces;

public interface IMovieRepository
{
    Task<PagedResult<Movie>> GetPagedMoviesAsync(MovieQueryParams queryParams, CancellationToken ct = default);
    Task<Movie?> GetByIdAsync(int id, bool withActors, CancellationToken ct = default);
    Task<MovieDetailResponse?> GetDetailsByIdAsync(int id, CancellationToken ct = default);
    Task<Movie?> GetForUpdateAsync(int id, CancellationToken ct = default);
    Task<Movie?> FindByIdAsync(int id, CancellationToken ct = default);
    Task<bool> ExistsAsync(int id, CancellationToken ct = default);
    void Add(Movie movie);
    void Remove(Movie movie);
    Task<bool> TitleExistsAsync(string title, int? excludeMovieId = null, CancellationToken ct = default);
    Task<Movie?> GetWithGenresAndActorCountAsync(int id, CancellationToken ct = default);
}

//public interface IMovieRepository2
//{
//    Task<IEnumerable<Movie>> GetAllAsync();
//    Task<Movie> GetAsync(int id); 
//    Task<bool> AnyAsync(int id); 
//    void Add(Movie movie); 
//    void Update(Movie movie); 
//    void Remove(Movie movie);
//}