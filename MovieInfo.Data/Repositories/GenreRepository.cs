using Microsoft.EntityFrameworkCore;
using MovieInfo.Core.Interfaces;
using MovieInfo.Core.Models;
using MovieInfo.Data.Context;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Data.Repositories;

public sealed class GenreRepository(MovieInfoDbContext context) : IGenreRepository
{
    private readonly MovieInfoDbContext _context = context;

    public async Task<List<Genre>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var uniqueIds = ids.Distinct().ToArray();
        return await _context.Genres
            .Where(genre => uniqueIds.Contains(genre.Id))
            .ToListAsync(ct);
    }
}