using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Core.Interfaces;

public sealed record IdentityUserInfo(
    string Id,
    string UserName,
    string? Email,
    string[] Roles);

public sealed record IdentityOperationResult(
    bool Succeeded,
    string[] Errors);

public interface IIdentityService
{
    Task<IdentityOperationResult> CreateUserAsync(
        string userName,
        string email,
        string password,
        string role,
        CancellationToken ct = default);

    Task<IdentityUserInfo?> ValidateCredentialsAsync(
        string userNameOrEmail,
        string password,
        CancellationToken ct = default);

    Task<IdentityUserInfo?> FindByIdAsync(
        string userId,
        CancellationToken ct = default);
}