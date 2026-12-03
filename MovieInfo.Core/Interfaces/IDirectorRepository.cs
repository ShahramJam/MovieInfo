using MovieInfo.Core.Models;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Core.Interfaces;

public interface IDirectorRepository
{
    Task<Director?> FindByIdAsync(int id, CancellationToken ct = default);
}