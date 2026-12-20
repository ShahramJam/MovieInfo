using MovieInfo.Shared.DTOs.Auth;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Service.Contracts;

public interface IAuthService
{
    Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<TokenResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
}
