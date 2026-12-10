namespace MovieInfo.Shared.DTOs.Reports;

/// <summary>
/// Represents a genre along with its top-rated movies.
/// </summary>
/// <param name="GenreId" example="1">The unique identifier of the genre.</param>
/// <param name="Genre" example="Sci-Fi">The name of the genre.</param>
/// <param name="Movies">The list of top-rated movies within this genre.</param>
public sealed record GenreTopMoviesResponse(int GenreId, string Genre, List<MovieRatingResponse> Movies);

/// <summary>
/// Represents a movie's aggregated rating and review count within a report.
/// </summary>
/// <param name="MovieId" example="1">The unique identifier of the movie.</param>
/// <param name="Title" example="Inception">The official release title of the movie.</param>
/// <param name="Year" example="2010">The four-digit release year of the movie.</param>
/// <param name="AverageRating" example="4.8">The average user rating score (from 1.0 to 5.0).</param>
/// <param name="ReviewCount" example="125">The total number of reviews submitted for the movie.</param>
public sealed record MovieRatingResponse(
    int MovieId,
    string Title,
    int Year,
    double AverageRating,
    int ReviewCount);

/// <summary>
/// Represents the average movie rating and total review count for a specific genre.
/// </summary>
/// <param name="GenreId" example="1">The unique identifier of the genre.</param>
/// <param name="Genre" example="Sci-Fi">The name of the genre.</param>
/// <param name="AverageRating" example="4.35">The average rating across all reviewed movies in this genre, or null if no reviews exist.</param>
/// <param name="ReviewCount" example="340">The total number of reviews across all movies in this genre.</param>
public sealed record GenreAverageRatingResponse(
    int GenreId,
    string Genre,
    double? AverageRating,
    int ReviewCount);

/// <summary>
/// Represents an actor ranked by their total number of movie appearances.
/// </summary>
/// <param name="ActorId" example="1">The unique identifier of the actor.</param>
/// <param name="Name" example="Leonardo DiCaprio">The full name of the actor.</param>
/// <param name="MovieCount" example="18">The total number of movies the actor has appeared in.</param>
public sealed record ActorActivityResponse(int ActorId, string Name, int MovieCount);

/// <summary>
/// Represents the longest-running movie produced by a specific country.
/// </summary>
/// <param name="CountryId" example="1">The unique identifier of the country.</param>
/// <param name="Country" example="United States">The name of the country.</param>
/// <param name="MovieId" example="42">The unique identifier of the longest movie.</param>
/// <param name="Title" example="Once Upon a Time in America">The official release title of the movie.</param>
/// <param name="Year" example="1984">The four-digit release year of the movie.</param>
/// <param name="Duration" example="229">The runtime duration of the movie in minutes.</param>
public sealed record CountryLongestMovieResponse(
    int CountryId,
    string Country,
    int MovieId,
    string Title,
    int Year,
    int Duration);

/// <summary>
/// Represents a movie ranked by its total number of user reviews.
/// </summary>
/// <param name="MovieId" example="1">The unique identifier of the movie.</param>
/// <param name="Title" example="Inception">The official release title of the movie.</param>
/// <param name="Year" example="2010">The four-digit release year of the movie.</param>
/// <param name="ReviewCount" example="125">The total number of user reviews submitted for the movie.</param>
public sealed record MovieReviewCountResponse(int MovieId, string Title, int Year, int ReviewCount);

/// <summary>
/// Represents a genre ranked by the total number of movies associated with it.
/// </summary>
/// <param name="GenreId" example="1">The unique identifier of the genre.</param>
/// <param name="Genre" example="Drama">The name of the genre.</param>
/// <param name="MovieCount" example="84">The total number of movies categorized under this genre.</param>
public sealed record GenrePopularityResponse(int GenreId, string Genre, int MovieCount);
