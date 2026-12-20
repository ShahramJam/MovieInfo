using Microsoft.AspNetCore.Identity;
using MovieInfo.Core.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Data.Identity;

public sealed class IdentityService(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager) : IIdentityService
{
    public async Task<IdentityOperationResult> CreateUserAsync(
        string userName,
        string email,
        string password,
        string role,
        CancellationToken ct = default)
    {
        var user = new ApplicationUser
        {
            UserName = userName,
            Email = email,
            DisplayName = userName
        };

        var createResult = await userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            return new IdentityOperationResult(
                false,
                [.. createResult.Errors.Select(e => e.Description)]);
        }

        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));

        var roleResult = await userManager.AddToRoleAsync(user, role);
        if (!roleResult.Succeeded)
        {
            return new IdentityOperationResult(
                false,
                [.. roleResult.Errors.Select(e => e.Description)]);
        }

        return new IdentityOperationResult(true, []);
    }

    public async Task<IdentityUserInfo?> ValidateCredentialsAsync(
        string userNameOrEmail,
        string password,
        CancellationToken ct = default)
    {
        var user = await userManager.FindByNameAsync(userNameOrEmail)
                   ?? await userManager.FindByEmailAsync(userNameOrEmail);

        if (user is null || !await userManager.CheckPasswordAsync(user, password))
            return null;

        return await BuildUserInfoAsync(user);
    }

    public async Task<IdentityUserInfo?> FindByIdAsync(string userId, CancellationToken ct = default)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return null;

        return await BuildUserInfoAsync(user);
    }

    public async Task AddClaimAsync(
        string userName,
        string claimType,
        string claimValue,
        CancellationToken ct = default)
    {
        var user = await userManager.FindByNameAsync(userName);
        if (user is null) return;

        var existingClaims = await userManager.GetClaimsAsync(user);
        if (!existingClaims.Any(c => c.Type == claimType && c.Value == claimValue))
        {
            await userManager.AddClaimAsync(user, new Claim(claimType, claimValue));
        }
    }

    private async Task<IdentityUserInfo> BuildUserInfoAsync(ApplicationUser user)
    {
        var roles = await userManager.GetRolesAsync(user);
        var claims = await userManager.GetClaimsAsync(user);

        var claimDict = claims
            .GroupBy(c => c.Type)
            .ToDictionary(g => g.Key, g => g.Last().Value);

        return new IdentityUserInfo(
            user.Id,
            user.UserName ?? string.Empty,
            user.Email,
            [.. roles],
            claimDict);
    }
}
