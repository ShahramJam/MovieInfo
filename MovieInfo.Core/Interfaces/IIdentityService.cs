using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Core.Interfaces;

public sealed record IdentityOperationResult(bool Succeeded, IReadOnlyList<string> Errors);

public sealed record IdentityUserInfo(
    string Id,
    string UserName,
    string? Email,
    IReadOnlyList<string> Roles,
    IReadOnlyDictionary<string, string>? Claims = null);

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

    Task<IdentityUserInfo?> FindByIdAsync(string userId, CancellationToken ct = default);

    Task AddClaimAsync(
        string userName,
        string claimType,
        string claimValue,
        CancellationToken ct = default);
}
