using Microsoft.EntityFrameworkCore;
using MovieInfo.Core.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Data.Seed;

public static class DbSeeder
{
    private static readonly string[] GenreNames =
    [
        "Action",
        "Adventure",
        "Animation",
        "Biography",
        "Comedy",
        "Crime",
        "Documentary",
        "Drama",
        "Fantasy",
        "History",
        "Mystery",
        "Science Fiction",
        "Thriller"
    ];

    private static readonly string[] DirectorNames =
    [
        "Frank Darabont",
        "Lana Wachowski",
        "Christopher Nolan",
        "Steven Spielberg",
        "Quentin Tarantino",
        "Martin Scorsese",
        "Denis Villeneuve",
        "Ridley Scott",
        "Peter Jackson",
        "David Fincher",
        "Bong Joon-ho",
        "Hayao Miyazaki",
        "Asif Kapadia",
        "Werner Herzog"
    ];

    private static readonly string[] CountryNames =
    [
        "United States",
        "United Kingdom",
        "New Zealand",
        "South Korea",
        "Japan",
        "Canada",
        "Germany"
    ];

    private static readonly (string Name, int BirthYear)[] ActorSpecs =
    [
        ("Tim Robbins", 1958),
        ("Morgan Freeman", 1937),
        ("Keanu Reeves", 1964),
        ("Laurence Fishburne", 1961),
        ("Carrie-Anne Moss", 1967),
        ("Christian Bale", 1974),
        ("Heath Ledger", 1979),
        ("Gary Oldman", 1958),
        ("Leonardo DiCaprio", 1974),
        ("Joseph Gordon-Levitt", 1981),
        ("Cillian Murphy", 1976),
        ("Tom Hardy", 1977),
        ("Matthew McConaughey", 1969),
        ("Anne Hathaway", 1982),
        ("Tom Hanks", 1956),
        ("Matt Damon", 1970),
        ("Sam Neill", 1947),
        ("Laura Dern", 1967),
        ("John Travolta", 1954),
        ("Samuel L. Jackson", 1948),
        ("Uma Thurman", 1970),
        ("Robert De Niro", 1943),
        ("Ray Liotta", 1954),
        ("Joe Pesci", 1943),
        ("Timothée Chalamet", 1995),
        ("Rebecca Ferguson", 1983),
        ("Amy Adams", 1974),
        ("Jeremy Renner", 1971),
        ("Russell Crowe", 1964),
        ("Joaquin Phoenix", 1974),
        ("Elijah Wood", 1981),
        ("Ian McKellen", 1939),
        ("Viggo Mortensen", 1958),
        ("Brad Pitt", 1963),
        ("Edward Norton", 1969),
        ("Song Kang-ho", 1967)
    ];

    public static void Seed(DbContext dbContext, bool _)
    {
        if (dbContext.Set<Movie>().Any())
        {
            return;
        }

        var genres = GetOrAddGenres(dbContext);
        var directors = GetOrAddDirectors(dbContext);
        var countries = GetOrAddCountries(dbContext);
        var actors = GetOrAddActors(dbContext);

        var movies = CreateMovies(genres, directors, countries, actors);

        dbContext.Set<Movie>().AddRange(movies);
        dbContext.SaveChanges();
    }

    public static async Task SeedAsync(
        DbContext dbContext,
        bool _,
        CancellationToken cancellationToken)
    {
        if (await dbContext.Set<Movie>().AnyAsync(cancellationToken))
        {
            return;
        }

        var genres = await GetOrAddGenresAsync(dbContext, cancellationToken);
        var directors = await GetOrAddDirectorsAsync(dbContext, cancellationToken);
        var countries = await GetOrAddCountriesAsync(dbContext, cancellationToken);
        var actors = await GetOrAddActorsAsync(dbContext, cancellationToken);

        var movies = CreateMovies(genres, directors, countries, actors);

        dbContext.Set<Movie>().AddRange(movies);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private static List<Movie> CreateMovies(
        Dictionary<string, Genre> genres,
        Dictionary<string, Director> directors,
        Dictionary<string, Country> countries,
        Dictionary<string, Actor> actors)
    {
        return
        [
            new Movie
            {
                Title = "The Shawshank Redemption",
                Year = 1994,
                Duration = 142,
                Director = directors["Frank Darabont"],
                Country = countries["United States"],
                Genres = [genres["Crime"], genres["Drama"]],
                MovieActors =
                [
                    new MovieActor { Actor = actors["Tim Robbins"], Role = "Andy Dufresne" },
                    new MovieActor { Actor = actors["Morgan Freeman"], Role = "Ellis Boyd \"Red\" Redding" }
                ],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A long sentence tests the resilience and friendship of two inmates.",
                    Language = "English",
                    Budget = 25_000_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Alex", Comment = "A moving drama with memorable performances.", Rating = 5 },
                    new Review { ReviewerName = "Sam", Comment = "Thoughtful, patient, and rewarding.", Rating = 4 }
                ]
            },
            new Movie
            {
                Title = "The Green Mile",
                Year = 1999,
                Duration = 189,
                Director = directors["Frank Darabont"],
                Country = countries["United States"],
                Genres = [genres["Crime"], genres["Drama"], genres["Fantasy"]],
                MovieActors =
                [
                    new MovieActor { Actor = actors["Tom Hanks"], Role = "Paul Edgecomb" },
                    new MovieActor { Actor = actors["Gary Oldman"], Role = "Warden Hal Moores" }
                ],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "Death row guards witness extraordinary events surrounding a gentle inmate.",
                    Language = "English",
                    Budget = 60_000_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Maja", Comment = "Deeply emotional storytelling.", Rating = 5 }
                ]
            },
            new Movie
            {
                Title = "The Matrix",
                Year = 1999,
                Duration = 136,
                Director = directors["Lana Wachowski"],
                Country = countries["United States"],
                Genres = [genres["Action"], genres["Science Fiction"]],
                MovieActors =
                [
                    new MovieActor { Actor = actors["Keanu Reeves"], Role = "Neo" },
                    new MovieActor { Actor = actors["Laurence Fishburne"], Role = "Morpheus" },
                    new MovieActor { Actor = actors["Carrie-Anne Moss"], Role = "Trinity" }
                ],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A programmer questions reality and joins a struggle for human freedom.",
                    Language = "English",
                    Budget = 63_000_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Jamie", Comment = "Inventive science fiction with striking action.", Rating = 5 },
                    new Review { ReviewerName = "Lukas", Comment = "Changed action cinema forever.", Rating = 5 }
                ]
            },
            new Movie
            {
                Title = "The Dark Knight",
                Year = 2008,
                Duration = 152,
                Director = directors["Christopher Nolan"],
                Country = countries["United States"],
                Genres = [genres["Action"], genres["Crime"], genres["Drama"]],
                MovieActors =
                [
                    new MovieActor { Actor = actors["Christian Bale"], Role = "Bruce Wayne / Batman" },
                    new MovieActor { Actor = actors["Heath Ledger"], Role = "Joker" },
                    new MovieActor { Actor = actors["Gary Oldman"], Role = "Jim Gordon" },
                    new MovieActor { Actor = actors["Morgan Freeman"], Role = "Lucius Fox" }
                ],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A masked hero faces a criminal threat that challenges the city's trust.",
                    Language = "English",
                    Budget = 185_000_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Taylor", Comment = "A tense crime drama supported by a strong ensemble.", Rating = 5 },
                    new Review { ReviewerName = "Jordan", Comment = "Visually impressive and consistently engaging.", Rating = 4 }
                ]
            },
            new Movie
            {
                Title = "Inception",
                Year = 2010,
                Duration = 148,
                Director = directors["Christopher Nolan"],
                Country = countries["United Kingdom"],
                Genres = [genres["Action"], genres["Science Fiction"], genres["Thriller"]],
                MovieActors =
                [
                    new MovieActor { Actor = actors["Leonardo DiCaprio"], Role = "Dom Cobb" },
                    new MovieActor { Actor = actors["Joseph Gordon-Levitt"], Role = "Arthur" },
                    new MovieActor { Actor = actors["Tom Hardy"], Role = "Eames" },
                    new MovieActor { Actor = actors["Cillian Murphy"], Role = "Robert Fischer" }
                ],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A thief who steals corporate secrets through dream-sharing technology is given an inverse task.",
                    Language = "English",
                    Budget = 160_000_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Erik", Comment = "Mind-bending concept executed with precision.", Rating = 5 },
                    new Review { ReviewerName = "Sara", Comment = "Requires full attention, worth every minute.", Rating = 4 }
                ]
            },
            new Movie
            {
                Title = "Interstellar",
                Year = 2014,
                Duration = 169,
                Director = directors["Christopher Nolan"],
                Country = countries["United States"],
                Genres = [genres["Adventure"], genres["Drama"], genres["Science Fiction"]],
                MovieActors =
                [
                    new MovieActor { Actor = actors["Matthew McConaughey"], Role = "Cooper" },
                    new MovieActor { Actor = actors["Anne Hathaway"], Role = "Brand" },
                    new MovieActor { Actor = actors["Matt Damon"], Role = "Dr. Mann" }
                ],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A team of explorers travel through a wormhole in space in an attempt to ensure humanity's survival.",
                    Language = "English",
                    Budget = 165_000_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Nora", Comment = "Breathtaking visuals and an unforgettable score.", Rating = 5 }
                ]
            },
            new Movie
            {
                Title = "Oppenheimer",
                Year = 2023,
                Duration = 180,
                Director = directors["Christopher Nolan"],
                Country = countries["United States"],
                Genres = [genres["Biography"], genres["Drama"], genres["History"]],
                MovieActors =
                [
                    new MovieActor { Actor = actors["Cillian Murphy"], Role = "J. Robert Oppenheimer" },
                    new MovieActor { Actor = actors["Matt Damon"], Role = "Leslie Groves" },
                    new MovieActor { Actor = actors["Gary Oldman"], Role = "Harry S. Truman" }
                ],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "The story of American scientist J. Robert Oppenheimer and his role in the development of the atomic bomb.",
                    Language = "English",
                    Budget = 100_000_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Oscar", Comment = "A gripping historical portrait.", Rating = 5 }
                ]
            },
            new Movie
            {
                Title = "Saving Private Ryan",
                Year = 1998,
                Duration = 169,
                Director = directors["Steven Spielberg"],
                Country = countries["United States"],
                Genres = [genres["Drama"], genres["History"]],
                MovieActors =
                [
                    new MovieActor { Actor = actors["Tom Hanks"], Role = "Captain Miller" },
                    new MovieActor { Actor = actors["Matt Damon"], Role = "Private Ryan" }
                ],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "Following the Normandy landings, a group of U.S. soldiers go behind enemy lines to retrieve a paratrooper.",
                    Language = "English",
                    Budget = 70_000_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Liam", Comment = "Unflinching and powerful.", Rating = 5 }
                ]
            },
            new Movie
            {
                Title = "Jurassic Park",
                Year = 1993,
                Duration = 127,
                Director = directors["Steven Spielberg"],
                Country = countries["United States"],
                Genres = [genres["Action"], genres["Adventure"], genres["Science Fiction"]],
                MovieActors =
                [
                    new MovieActor { Actor = actors["Sam Neill"], Role = "Dr. Alan Grant" },
                    new MovieActor { Actor = actors["Laura Dern"], Role = "Dr. Ellie Sattler" },
                    new MovieActor { Actor = actors["Samuel L. Jackson"], Role = "Ray Arnold" }
                ],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A pragmatic paleontologist touring an almost complete theme park is tasked with protecting a couple of kids.",
                    Language = "English",
                    Budget = 63_000_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Emma", Comment = "Timeless adventure magic.", Rating = 5 }
                ]
            },
            new Movie
            {
                Title = "Pulp Fiction",
                Year = 1994,
                Duration = 154,
                Director = directors["Quentin Tarantino"],
                Country = countries["United States"],
                Genres = [genres["Crime"], genres["Drama"]],
                MovieActors =
                [
                    new MovieActor { Actor = actors["John Travolta"], Role = "Vincent Vega" },
                    new MovieActor { Actor = actors["Samuel L. Jackson"], Role = "Jules Winnfield" },
                    new MovieActor { Actor = actors["Uma Thurman"], Role = "Mia Wallace" }
                ],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "The lives of two mob hitmen, a boxer, a gangster and his wife intertwine in four tales of violence and redemption.",
                    Language = "English",
                    Budget = 8_500_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Viktor", Comment = "Sharp dialogue and nonlinear brilliance.", Rating = 5 }
                ]
            },
            new Movie
            {
                Title = "Django Unchained",
                Year = 2012,
                Duration = 165,
                Director = directors["Quentin Tarantino"],
                Country = countries["United States"],
                Genres = [genres["Drama"], genres["Action"]],
                MovieActors =
                [
                    new MovieActor { Actor = actors["Leonardo DiCaprio"], Role = "Calvin Candie" },
                    new MovieActor { Actor = actors["Samuel L. Jackson"], Role = "Stephen" }
                ],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "With the help of a German bounty-hunter, a freed slave sets out to rescue his wife.",
                    Language = "English",
                    Budget = 100_000_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Hanna", Comment = "Bold, stylish, and entertaining.", Rating = 4 }
                ]
            },
            new Movie
            {
                Title = "Goodfellas",
                Year = 1990,
                Duration = 145,
                Director = directors["Martin Scorsese"],
                Country = countries["United States"],
                Genres = [genres["Biography"], genres["Crime"], genres["Drama"]],
                MovieActors =
                [
                    new MovieActor { Actor = actors["Robert De Niro"], Role = "James Conway" },
                    new MovieActor { Actor = actors["Ray Liotta"], Role = "Henry Hill" },
                    new MovieActor { Actor = actors["Joe Pesci"], Role = "Tommy DeVito" }
                ],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "The story of Henry Hill and his life in the mob, covering his relationship with his wife and his mob partners.",
                    Language = "English",
                    Budget = 25_000_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Johan", Comment = "Relentless pacing and iconic performances.", Rating = 5 }
                ]
            },
            new Movie
            {
                Title = "The Departed",
                Year = 2006,
                Duration = 151,
                Director = directors["Martin Scorsese"],
                Country = countries["United States"],
                Genres = [genres["Crime"], genres["Drama"], genres["Thriller"]],
                MovieActors =
                [
                    new MovieActor { Actor = actors["Leonardo DiCaprio"], Role = "Billy Costigan" },
                    new MovieActor { Actor = actors["Matt Damon"], Role = "Colin Sullivan" }
                ],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "An undercover cop and a mole in the police attempt to identify each other while infiltrating an Irish gang.",
                    Language = "English",
                    Budget = 90_000_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Klara", Comment = "High tension from start to finish.", Rating = 4 }
                ]
            },
            new Movie
            {
                Title = "Dune: Part One",
                Year = 2021,
                Duration = 155,
                Director = directors["Denis Villeneuve"],
                Country = countries["Canada"],
                Genres = [genres["Action"], genres["Adventure"], genres["Science Fiction"]],
                MovieActors =
                [
                    new MovieActor { Actor = actors["Timothée Chalamet"], Role = "Paul Atreides" },
                    new MovieActor { Actor = actors["Rebecca Ferguson"], Role = "Lady Jessica" },
                    new MovieActor { Actor = actors["Tom Hardy"], Role = "Gurney Halleck" }
                ],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A noble family becomes embroiled in a war for control over the galaxy's most valuable asset.",
                    Language = "English",
                    Budget = 165_000_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Filip", Comment = "Monumental world-building and sound design.", Rating = 5 }
                ]
            },
            new Movie
            {
                Title = "Arrival",
                Year = 2016,
                Duration = 116,
                Director = directors["Denis Villeneuve"],
                Country = countries["Canada"],
                Genres = [genres["Drama"], genres["Mystery"], genres["Science Fiction"]],
                MovieActors =
                [
                    new MovieActor { Actor = actors["Amy Adams"], Role = "Louise Banks" },
                    new MovieActor { Actor = actors["Jeremy Renner"], Role = "Ian Donnelly" }
                ],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A linguist works with the military to communicate with alien lifeforms after twelve mysterious spacecraft appear.",
                    Language = "English",
                    Budget = 47_000_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Sofia", Comment = "Smart, emotional sci-fi.", Rating = 5 }
                ]
            },
            new Movie
            {
                Title = "Gladiator",
                Year = 2000,
                Duration = 155,
                Director = directors["Ridley Scott"],
                Country = countries["United Kingdom"],
                Genres = [genres["Action"], genres["Adventure"], genres["Drama"]],
                MovieActors =
                [
                    new MovieActor { Actor = actors["Russell Crowe"], Role = "Maximus" },
                    new MovieActor { Actor = actors["Joaquin Phoenix"], Role = "Commodus" }
                ],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A former Roman General sets out to exact vengeance against the corrupt emperor who murdered his family.",
                    Language = "English",
                    Budget = 103_000_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Anton", Comment = "Epic scale and unforgettable lead performance.", Rating = 5 }
                ]
            },
            new Movie
            {
                Title = "The Lord of the Rings: The Fellowship of the Ring",
                Year = 2001,
                Duration = 178,
                Director = directors["Peter Jackson"],
                Country = countries["New Zealand"],
                Genres = [genres["Action"], genres["Adventure"], genres["Fantasy"]],
                MovieActors =
                [
                    new MovieActor { Actor = actors["Elijah Wood"], Role = "Frodo Baggins" },
                    new MovieActor { Actor = actors["Ian McKellen"], Role = "Gandalf" },
                    new MovieActor { Actor = actors["Viggo Mortensen"], Role = "Aragorn" }
                ],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A meek Hobbit and eight companions set out on a journey to destroy the powerful One Ring.",
                    Language = "English",
                    Budget = 93_000_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Elin", Comment = "A landmark in fantasy filmmaking.", Rating = 5 }
                ]
            },
            new Movie
            {
                Title = "The Lord of the Rings: The Return of the King",
                Year = 2003,
                Duration = 201,
                Director = directors["Peter Jackson"],
                Country = countries["New Zealand"],
                Genres = [genres["Action"], genres["Adventure"], genres["Fantasy"]],
                MovieActors =
                [
                    new MovieActor { Actor = actors["Elijah Wood"], Role = "Frodo Baggins" },
                    new MovieActor { Actor = actors["Ian McKellen"], Role = "Gandalf" },
                    new MovieActor { Actor = actors["Viggo Mortensen"], Role = "Aragorn" }
                ],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "Gandalf and Aragorn lead the World of Men against Sauron's army to draw his gaze from Frodo and Sam.",
                    Language = "English",
                    Budget = 94_000_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Gustav", Comment = "A triumphant conclusion to the trilogy.", Rating = 5 }
                ]
            },
            new Movie
            {
                Title = "Fight Club",
                Year = 1999,
                Duration = 139,
                Director = directors["David Fincher"],
                Country = countries["Germany"],
                Genres = [genres["Drama"], genres["Thriller"]],
                MovieActors =
                [
                    new MovieActor { Actor = actors["Brad Pitt"], Role = "Tyler Durden" },
                    new MovieActor { Actor = actors["Edward Norton"], Role = "The Narrator" }
                ],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "An insomniac office worker and a devil-may-care soap maker form an underground fight club.",
                    Language = "English",
                    Budget = 63_000_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Linnea", Comment = "Darkly funny and sharp.", Rating = 4 }
                ]
            },
            new Movie
            {
                Title = "Se7en",
                Year = 1995,
                Duration = 127,
                Director = directors["David Fincher"],
                Country = countries["United States"],
                Genres = [genres["Crime"], genres["Mystery"], genres["Thriller"]],
                MovieActors =
                [
                    new MovieActor { Actor = actors["Brad Pitt"], Role = "David Mills" },
                    new MovieActor { Actor = actors["Morgan Freeman"], Role = "William Somerset" }
                ],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "Two detectives, a rookie and a veteran, hunt a serial killer who uses the seven deadly sins as his motives.",
                    Language = "English",
                    Budget = 33_000_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Simon", Comment = "Atmospheric and chilling.", Rating = 5 }
                ]
            },
            new Movie
            {
                Title = "Parasite",
                Year = 2019,
                Duration = 132,
                Director = directors["Bong Joon-ho"],
                Country = countries["South Korea"],
                Genres = [genres["Comedy"], genres["Drama"], genres["Thriller"]],
                MovieActors =
                [
                    new MovieActor { Actor = actors["Song Kang-ho"], Role = "Ki-taek" }
                ],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "Greed and class discrimination threaten the newly formed symbiotic relationship between two families.",
                    Language = "Korean",
                    Budget = 11_400_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Min", Comment = "Masterful social satire with unforgettable twists.", Rating = 5 }
                ]
            },
            new Movie
            {
                Title = "Spirited Away",
                Year = 2001,
                Duration = 125,
                Director = directors["Hayao Miyazaki"],
                Country = countries["Japan"],
                Genres = [genres["Animation"], genres["Adventure"], genres["Fantasy"]],
                MovieActors = [],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "During her family's move to the suburbs, a sullen 10-year-old girl wanders into a world ruled by gods and spirits.",
                    Language = "Japanese",
                    Budget = 19_000_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Yuki", Comment = "Pure visual poetry and imagination.", Rating = 5 }
                ]
            },
            new Movie
            {
                Title = "Senna",
                Year = 2010,
                Duration = 106,
                Director = directors["Asif Kapadia"],
                Country = countries["United Kingdom"],
                Genres = [genres["Documentary"], genres["Biography"]],
                MovieActors = [],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A documentary on Brazilian Formula One racing driver Ayrton Senna, who won the F1 world championship three times.",
                    Language = "English",
                    Budget = 850_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Hugo", Comment = "Thrilling even if you do not follow racing.", Rating = 5 }
                ]
            },
            new Movie
            {
                Title = "Grizzly Man",
                Year = 2005,
                Duration = 103,
                Director = directors["Werner Herzog"],
                Country = countries["Germany"],
                Genres = [genres["Documentary"], genres["Biography"]],
                MovieActors = [],
                MovieDetails = new MovieDetails
                {
                    Synopsis = "A devastating and heart-rending take on grizzly bear activists Timothy Treadwell and Amie Huguenard.",
                    Language = "English",
                    Budget = 500_000m
                },
                Reviews =
                [
                    new Review { ReviewerName = "Astrid", Comment = "Haunting and unforgettable documentary filmmaking.", Rating = 4 }
                ]
            }
        ];
    }

    private static Dictionary<string, Genre> GetOrAddGenres(DbContext dbContext)
    {
        var existing = dbContext.Set<Genre>().ToDictionary(g => g.Name);
        foreach (var name in GenreNames)
        {
            if (!existing.ContainsKey(name))
            {
                var genre = new Genre { Name = name };
                dbContext.Set<Genre>().Add(genre);
                existing[name] = genre;
            }
        }
        return existing;
    }

    private static async Task<Dictionary<string, Genre>> GetOrAddGenresAsync(
        DbContext dbContext,
        CancellationToken cancellationToken)
    {
        var existing = await dbContext.Set<Genre>().ToDictionaryAsync(g => g.Name, cancellationToken);
        foreach (var name in GenreNames)
        {
            if (!existing.ContainsKey(name))
            {
                var genre = new Genre { Name = name };
                dbContext.Set<Genre>().Add(genre);
                existing[name] = genre;
            }
        }
        return existing;
    }

    private static Dictionary<string, Director> GetOrAddDirectors(DbContext dbContext)
    {
        var existing = dbContext.Set<Director>().ToDictionary(d => d.Name);
        foreach (var name in DirectorNames)
        {
            if (!existing.ContainsKey(name))
            {
                var director = new Director { Name = name };
                dbContext.Set<Director>().Add(director);
                existing[name] = director;
            }
        }
        return existing;
    }

    private static async Task<Dictionary<string, Director>> GetOrAddDirectorsAsync(
        DbContext dbContext,
        CancellationToken cancellationToken)
    {
        var existing = await dbContext.Set<Director>().ToDictionaryAsync(d => d.Name, cancellationToken);
        foreach (var name in DirectorNames)
        {
            if (!existing.ContainsKey(name))
            {
                var director = new Director { Name = name };
                dbContext.Set<Director>().Add(director);
                existing[name] = director;
            }
        }
        return existing;
    }

    private static Dictionary<string, Country> GetOrAddCountries(DbContext dbContext)
    {
        var existing = dbContext.Set<Country>().ToDictionary(c => c.Name);
        foreach (var name in CountryNames)
        {
            if (!existing.ContainsKey(name))
            {
                var country = new Country { Name = name };
                dbContext.Set<Country>().Add(country);
                existing[name] = country;
            }
        }
        return existing;
    }

    private static async Task<Dictionary<string, Country>> GetOrAddCountriesAsync(
        DbContext dbContext,
        CancellationToken cancellationToken)
    {
        var existing = await dbContext.Set<Country>().ToDictionaryAsync(c => c.Name, cancellationToken);
        foreach (var name in CountryNames)
        {
            if (!existing.ContainsKey(name))
            {
                var country = new Country { Name = name };
                dbContext.Set<Country>().Add(country);
                existing[name] = country;
            }
        }
        return existing;
    }

    private static Dictionary<string, Actor> GetOrAddActors(DbContext dbContext)
    {
        var existing = dbContext.Set<Actor>().ToDictionary(a => a.Name);
        foreach (var (name, birthYear) in ActorSpecs)
        {
            if (!existing.ContainsKey(name))
            {
                var actor = new Actor { Name = name, BirthYear = birthYear };
                dbContext.Set<Actor>().Add(actor);
                existing[name] = actor;
            }
        }
        return existing;
    }

    private static async Task<Dictionary<string, Actor>> GetOrAddActorsAsync(
        DbContext dbContext,
        CancellationToken cancellationToken)
    {
        var existing = await dbContext.Set<Actor>().ToDictionaryAsync(a => a.Name, cancellationToken);
        foreach (var (name, birthYear) in ActorSpecs)
        {
            if (!existing.ContainsKey(name))
            {
                var actor = new Actor { Name = name, BirthYear = birthYear };
                dbContext.Set<Actor>().Add(actor);
                existing[name] = actor;
            }
        }
        return existing;
    }
}
