using MovieInfo.Core.Models;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Core.Interfaces;

public interface IMovieActorRepository
{
    Task<bool> ExistsAsync(int movieId, int actorId, CancellationToken ct = default);
    void Add(MovieActor movieActor);
}