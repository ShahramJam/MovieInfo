using Microsoft.Extensions.Logging;
using System;

namespace MovieInfo.API.Infrastructure.Logging;

internal static partial class ApiLog
{
    // --- Middleware Events (3500 - 3999) ---
    [LoggerMessage(
        EventId = 3501,
        Level = LogLevel.Warning,
        Message = "Rejected request to {Method} {Path} due to unsupported Accept header: {AcceptHeader}")]
    public static partial void UnsupportedAcceptHeader(this ILogger logger, string method, string path, string acceptHeader);

    // --- Background Worker Events (4000 - 4999) ---
    [LoggerMessage(
        EventId = 4001,
        Level = LogLevel.Information,
        Message = "Removed {RemovedCount} excess reviews from {MovieCount} movies older than 20 years.")]
    public static partial void ExcessReviewsRemoved(this ILogger logger, int removedCount, int movieCount);

    [LoggerMessage(
        EventId = 4002,
        Level = LogLevel.Error,
        Message = "An error occurred while cleaning up reviews for movies older than 20 years.")]
    public static partial void ReviewCleanupFailed(this ILogger logger, Exception exception);

    // --- Exception Handling Events (5000 - 5999) ---
    [LoggerMessage(
        EventId = 5001,
        Level = LogLevel.Warning,
        Message = "Handled API exception: {ExceptionType} - {Message}")]
    public static partial void HandledApiException(this ILogger logger, string exceptionType, string message);

    [LoggerMessage(
        EventId = 5002,
        Level = LogLevel.Error,
        Message = "Unhandled exception occurred: {Message}")]
    public static partial void UnhandledException(this ILogger logger, Exception exception, string message);

    [LoggerMessage(
    EventId = 5003,
    Level = LogLevel.Information,
    Message = "MovieInfo API starting in environment: {EnvironmentName}")]
    public static partial void ApplicationStarting(this ILogger logger, string environmentName);

}
