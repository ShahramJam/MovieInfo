using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MovieInfo.Core.Interfaces;
using MovieInfo.Data.Context;
using MovieInfo.Shared.Constants;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.API.Extensions.DI;

public static class SeedDataExtensions
{
    public static async Task SeedDataAsync(this WebApplication app, CancellationToken cancellationToken = default)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<MovieInfoDbContext>();

        await dbContext.Database.MigrateAsync(cancellationToken);

        var identityService = scope.ServiceProvider.GetRequiredService<IIdentityService>();

        if (await identityService.ValidateCredentialsAsync("admin", "Password123!", cancellationToken) is null)
        {
            await identityService.CreateUserAsync(
                userName: "admin",
                email: "admin@movieinfo.local",
                password: "Password123!",
                role: "Admin",
                ct: cancellationToken);
        }

        await identityService.AddClaimAsync(
            userName: "admin",
            claimType: CustomClaimTypes.CanDeleteMovies,
            claimValue: "true",
            ct: cancellationToken);

        if (await identityService.ValidateCredentialsAsync("user", "Password123!", cancellationToken) is null)
        {
            await identityService.CreateUserAsync(
                userName: "user",
                email: "user@movieinfo.local",
                password: "Password123!",
                role: "User",
                ct: cancellationToken);
        }
    }
}
