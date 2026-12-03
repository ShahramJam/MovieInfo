using MovieInfo.Core.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Core.Interfaces;

public interface IGenreRepository
{
    Task<List<Genre>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);
}