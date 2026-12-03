using MovieInfo.Core.Interfaces;
using MovieInfo.Core.Models;
using MovieInfo.Data.Context;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Data.Repositories;

public sealed class DirectorRepository(MovieInfoDbContext context) : IDirectorRepository
{
    private readonly MovieInfoDbContext _context = context;

    public async Task<Director?> FindByIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.Directors.FindAsync(new object?[] { id }, ct);
    }
}