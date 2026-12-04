using MovieInfo.Core.Models;
using MovieInfo.Shared.DTOs.Movies;
using System.Collections.Generic;
using System.Linq;

namespace MovieInfo.Services.Mappings;

public static class MovieMappings
{
    public static MovieResponse ToResponse(this Movie movie, bool includeActors = false)
    {
        return new MovieResponse(
            movie.Id,
            movie.Title,
            movie.Year,
            movie.Duration,
            movie.DirectorId,
            movie.Director.Name,
            movie.CountryId,
            movie.Country.Name,
            [.. movie.Genres.Select(genre => genre.Name).OrderBy(name => name)],
            includeActors
                ? [.. movie.MovieActors
                    .OrderBy(movieActor => movieActor.Actor.Name)
                    .Select(movieActor => movieActor.ToResponse())]
                : []);
    }



    public static Movie ToEntity(
        this CreateMovieRequest request,
        Director director,
        Country country,
        IEnumerable<Genre> genres,
        IEnumerable<Actor> actors)
    {
        return new Movie
        {
            Title = request.Title,
            Year = request.Year,
            Duration = request.Duration,
            DirectorId = director.Id,
            Director = director,
            CountryId = country.Id,
            Country = country,
            Genres = [.. genres],
            MovieDetails = request.MovieDetails is null
    ? null
    : new MovieDetails
    {
        Synopsis = request.MovieDetails.Synopsis ?? string.Empty,
        Language = request.MovieDetails.Language ?? string.Empty,
        Budget = request.MovieDetails.Budget ?? 0m
    },

            MovieActors = [.. actors.Select(actor => actor.ToMovieActor())]
        };
    }

    public static void UpdateEntity(
        this UpdateMovieRequest request,
        Movie movie,
        Director director,
        Country country,
        IEnumerable<Genre> genres,
        IEnumerable<Actor> actors)
    {
        movie.Title = request.Title;
        movie.Year = request.Year;
        movie.Duration = request.Duration;
        movie.DirectorId = director.Id;
        movie.Director = director;
        movie.CountryId = country.Id;
        movie.Country = country;
        movie.Genres.Clear();

        foreach (var genre in genres)
        {
            movie.Genres.Add(genre);
        }
        if (request.MovieDetails is not null)
        {
            movie.MovieDetails ??= new MovieDetails();
            movie.MovieDetails.Synopsis = request.MovieDetails.Synopsis ?? string.Empty;
            movie.MovieDetails.Language = request.MovieDetails.Language ?? string.Empty;
            movie.MovieDetails.Budget = request.MovieDetails.Budget ?? 0m;
        }
        movie.SyncActors(actors);
    }
}
