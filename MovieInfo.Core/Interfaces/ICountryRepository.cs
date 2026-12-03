using MovieInfo.Core.Models;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Core.Interfaces;

public interface ICountryRepository
{
    Task<Country?> FindByIdAsync(int id, CancellationToken ct = default);
}