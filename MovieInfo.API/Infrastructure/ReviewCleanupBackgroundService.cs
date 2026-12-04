using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MovieInfo.Data.Context;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.API.Infrastructure;

public sealed class ReviewCleanupBackgroundService(IServiceScopeFactory scopeFactory, ILogger<ReviewCleanupBackgroundService> logger) : BackgroundService
{
    private static readonly TimeSpan Interval = TimeSpan.FromMinutes(10);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(Interval);

        // Kör en första kontroll direkt vid uppstart och därefter var 10:e minut
        do
        {
            try
            {
                await CleanupOldMovieReviewsAsync(stoppingToken);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "An error occurred while cleaning up reviews for movies older than 20 years.");
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task CleanupOldMovieReviewsAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<MovieInfoDbContext>();

        var cutoffYear = DateTime.UtcNow.Year - 20;

        // Hämta filmer äldre än 20 år som har fler än 5 recensioner
        var moviesWithExcessReviews = await context.Movies
            .Include(m => m.Reviews)
            .Where(m => m.Year < cutoffYear && m.Reviews.Count > 5)
            .ToListAsync(ct);

        if (moviesWithExcessReviews.Count == 0)
        {
            return;
        }

        var removedCount = 0;

        foreach (var movie in moviesWithExcessReviews)
        {
            // Behåll de 5 nyaste (högst Id), ta bort de äldsta
            var reviewsToRemove = movie.Reviews
                .OrderBy(r => r.Id)
                .Take(movie.Reviews.Count - 5)
                .ToList();

            context.Reviews.RemoveRange(reviewsToRemove);
            removedCount += reviewsToRemove.Count;
        }

        await context.SaveChangesAsync(ct);
        logger.LogInformation(
            "Removed {RemovedCount} excess reviews from {MovieCount} movies older than 20 years.",
            removedCount,
            moviesWithExcessReviews.Count);
    }
}
