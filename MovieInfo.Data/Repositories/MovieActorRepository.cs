using Microsoft.EntityFrameworkCore;
using MovieInfo.Core.Interfaces;
using MovieInfo.Core.Models;
using MovieInfo.Data.Context;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Data.Repositories;

public sealed class MovieActorRepository(MovieInfoDbContext context) : IMovieActorRepository
{
    private readonly MovieInfoDbContext _context = context;

    public Task<bool> ExistsAsync(int movieId, int actorId, CancellationToken ct = default)
    {
        return _context.MovieActors.AnyAsync(
            movieActor => movieActor.MovieId == movieId && movieActor.ActorId == actorId,
            ct);
    }

    public void Add(MovieActor movieActor)
    {
        _context.MovieActors.Add(movieActor);
    }
}