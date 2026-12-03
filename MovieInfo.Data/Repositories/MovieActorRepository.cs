using Microsoft.EntityFrameworkCore;
using MovieInfo.Core.Interfaces;
using MovieInfo.Core.Models;
using MovieInfo.Data.Context;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Data.Repositories;

public sealed class MovieActorRepository(MovieInfoDbContext context) : IMovieActorRepository
{
    public Task<bool> ExistsAsync(int movieId, int actorId, CancellationToken ct = default)
    {
        return context.MovieActors.AnyAsync(movieActor => movieActor.MovieId == movieId && movieActor.ActorId == actorId, ct);
    }

    public void Add(MovieActor movieActor)
    {
        context.MovieActors.Add(movieActor);
    }
}