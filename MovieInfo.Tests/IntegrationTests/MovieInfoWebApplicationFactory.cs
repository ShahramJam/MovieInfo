using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using MovieInfo.API;
using MovieInfo.Core.Interfaces;
using MovieInfo.Data.Context;
using MovieInfo.Data.Seed;
using MovieInfo.Shared.Constants;
using System;
using System.Threading.Tasks;

namespace MovieInfo.Tests.IntegrationTests;

public sealed class MovieInfoWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = $"MovieInfoTestDb_{Guid.NewGuid()}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            // EF Core 9/10: Remove IDbContextOptionsConfiguration<TContext> so SQL Server isn't registered
            services.RemoveAll<IDbContextOptionsConfiguration<MovieInfoDbContext>>();
            services.RemoveAll<DbContextOptions<MovieInfoDbContext>>();
            services.RemoveAll<MovieInfoDbContext>();

            // Stop the 10-minute background cleanup timer during tests
            services.RemoveAll<IHostedService>();

            // Register an isolated InMemory database with your real DbSeeder
            services.AddDbContext<MovieInfoDbContext>(options =>
                options
                    .UseInMemoryDatabase(_dbName)
                    .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                    .UseSeeding(DbSeeder.Seed)
                    .UseAsyncSeeding(DbSeeder.SeedAsync));
        });
    }

    public async Task InitializeDatabaseAsync()
    {
        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MovieInfoDbContext>();
        await context.Database.EnsureCreatedAsync();

        var identityService = scope.ServiceProvider.GetRequiredService<IIdentityService>();

        if (await identityService.ValidateCredentialsAsync("admin", "Password123!") is null)
        {
            await identityService.CreateUserAsync(
                userName: "admin",
                email: "admin@movieinfo.local",
                password: "Password123!",
                role: "Admin");
        }

        await identityService.AddClaimAsync(
            userName: "admin",
            claimType: CustomClaimTypes.CanDeleteMovies,
            claimValue: "true");

        if (await identityService.ValidateCredentialsAsync("user", "Password123!") is null)
        {
            await identityService.CreateUserAsync(
                userName: "user",
                email: "user@movieinfo.local",
                password: "Password123!",
                role: "User");
        }
    }
}
