using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MovieInfo.Data.Context;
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
    }
}