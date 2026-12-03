using MovieInfo.Core.Interfaces;
using MovieInfo.Core.Models;
using MovieInfo.Data.Context;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Data.Repositories;

public sealed class CountryRepository(MovieInfoDbContext context) : ICountryRepository
{
    private readonly MovieInfoDbContext _context = context;

    public async Task<Country?> FindByIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.Countries.FindAsync(new object?[] { id }, ct);
    }
}