using Microsoft.Extensions.Logging;

namespace MovieInfo.Services.Logging;

internal static partial class Log
{
    // --- Actor Events (1000 - 1999) ---
    [LoggerMessage(
        EventId = 1001,
        Level = LogLevel.Information,
        Message = "Created actor '{ActorName}' with ID {ActorId}")]
    public static partial void ActorCreated(this ILogger logger, string actorName, int actorId);

    [LoggerMessage(
        EventId = 1002,
        Level = LogLevel.Information,
        Message = "Updated actor with ID {ActorId}")]
    public static partial void ActorUpdated(this ILogger logger, int actorId);

    // --- Movie Events (2000 - 2999) ---
    [LoggerMessage(
        EventId = 2001,
        Level = LogLevel.Information,
        Message = "Created movie '{MovieTitle}' with ID {MovieId}")]
    public static partial void MovieCreated(this ILogger logger, string movieTitle, int movieId);

    [LoggerMessage(
        EventId = 2002,
        Level = LogLevel.Information,
        Message = "Updated movie '{MovieTitle}' with ID {MovieId}")]
    public static partial void MovieUpdated(this ILogger logger, string movieTitle, int movieId);

    [LoggerMessage(
        EventId = 2003,
        Level = LogLevel.Information,
        Message = "Patched movie '{MovieTitle}' with ID {MovieId}")]
    public static partial void MoviePatched(this ILogger logger, string movieTitle, int movieId);

    [LoggerMessage(
        EventId = 2004,
        Level = LogLevel.Information,
        Message = "Deleted movie with ID {MovieId}")]
    public static partial void MovieDeleted(this ILogger logger, int movieId);

    [LoggerMessage(
        EventId = 2005,
        Level = LogLevel.Information,
        Message = "Associated actor ID {ActorId} with movie ID {MovieId}")]
    public static partial void ActorAddedToMovie(this ILogger logger, int actorId, int movieId);

    // --- Review Events (3000 - 3999) ---
    [LoggerMessage(
        EventId = 3001,
        Level = LogLevel.Information,
        Message = "Created review ID {ReviewId} for movie ID {MovieId} by '{ReviewerName}'")]
    public static partial void ReviewCreated(this ILogger logger, int reviewId, int movieId, string reviewerName);

    [LoggerMessage(
        EventId = 3002,
        Level = LogLevel.Information,
        Message = "Deleted review with ID {ReviewId}")]
    public static partial void ReviewDeleted(this ILogger logger, int reviewId);

    [LoggerMessage(
    EventId = 2006,
    Level = LogLevel.Debug,
    Message = "Fetching movies with query parameters: PageNumber={PageNumber}, PageSize={PageSize}")]
    public static partial void FetchingMovies(this ILogger logger, int pageNumber, int pageSize);

    [LoggerMessage(
        EventId = 2007,
        Level = LogLevel.Debug,
        Message = "Fetching movie with ID {MovieId} (WithActors={WithActors})")]
    public static partial void FetchingMovieById(this ILogger logger, int movieId, bool withActors);

    // --- Auth Events (6000 - 6999) ---
    [LoggerMessage(
        EventId = 6001,
        Level = LogLevel.Warning,
        Message = "Failed login attempt for user '{Username}'")]
    public static partial void LoginFailed(this ILogger logger, string username);

    [LoggerMessage(
        EventId = 6002,
        Level = LogLevel.Information,
        Message = "Issued JWT token for user '{Username}'")]
    public static partial void TokenIssued(this ILogger logger, string username);


}
