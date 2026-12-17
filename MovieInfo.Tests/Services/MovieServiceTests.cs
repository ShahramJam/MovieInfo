using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using MovieInfo.Core.Exceptions;
using MovieInfo.Core.Interfaces;
using MovieInfo.Core.Models;
using MovieInfo.Services;
using MovieInfo.Shared.DTOs.Movies;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Tests.Services;

public class MovieServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IMovieRepository> _movieRepoMock = new();
    private readonly Mock<IDirectorRepository> _directorRepoMock = new();
    private readonly Mock<ICountryRepository> _countryRepoMock = new();
    private readonly Mock<IGenreRepository> _genreRepoMock = new();
    private readonly Mock<IActorRepository> _actorRepoMock = new();
    private readonly MovieService _sut;

    public MovieServiceTests()
    {
        _unitOfWorkMock.Setup(u => u.Movies).Returns(_movieRepoMock.Object);
        _unitOfWorkMock.Setup(u => u.Directors).Returns(_directorRepoMock.Object);
        _unitOfWorkMock.Setup(u => u.Countries).Returns(_countryRepoMock.Object);
        _unitOfWorkMock.Setup(u => u.Genres).Returns(_genreRepoMock.Object);
        _unitOfWorkMock.Setup(u => u.Actors).Returns(_actorRepoMock.Object);

        _sut = new MovieService(_unitOfWorkMock.Object, NullLogger<MovieService>.Instance);
    }

    [Fact]
    public async Task CreateMovieAsync_WhenTitleAlreadyExists_ThrowsConflictException()
    {
        // Arrange
        var request = new CreateMovieRequest("Inception", 2010, 148, 1, 1, [1]);

        _directorRepoMock.Setup(r => r.FindByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Director { Id = 1, Name = "Christopher Nolan" });
        _countryRepoMock.Setup(r => r.FindByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Country { Id = 1, Name = "United States" });
        _genreRepoMock.Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new Genre { Id = 1, Name = "Sci-Fi" }]);
        _actorRepoMock.Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);

        _movieRepoMock.Setup(r => r.TitleExistsAsync("Inception", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(() => _sut.CreateMovieAsync(request, TestContext.Current.CancellationToken));
        _movieRepoMock.Verify(r => r.Add(It.IsAny<Movie>()), Times.Never);
    }

    [Fact]
    public async Task CreateMovieAsync_WhenDocumentaryBudgetExceedsOneMillion_ThrowsBadRequestException()
    {
        // Arrange
        var request = new CreateMovieRequest(
            "Planet Earth",
            2006,
            550,
            1,
            1,
            [1],
            MovieDetails: new MovieDetailsRequest("Nature doc", "English", Budget: 2_000_000m));

        _directorRepoMock.Setup(r => r.FindByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Director { Id = 1, Name = "Alastair Fothergill" });
        _countryRepoMock.Setup(r => r.FindByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Country { Id = 1, Name = "United Kingdom" });
        _genreRepoMock.Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new Genre { Id = 1, Name = "Documentary" }]);
        _actorRepoMock.Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _movieRepoMock.Setup(r => r.TitleExistsAsync("Planet Earth", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(() => _sut.CreateMovieAsync(request, TestContext.Current.CancellationToken));
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetMovieByIdAsync_WhenMovieDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        _movieRepoMock.Setup(r => r.GetByIdAsync(999, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Movie?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetMovieByIdAsync(999, false, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task CreateMovieAsync_WhenBudgetIsNegative_ThrowsBadRequestException()
    {
        // Arrange
        var request = new CreateMovieRequest(
            "Valid Title", 2020, 120, 1, 1, [1],
            MovieDetails: new MovieDetailsRequest("Synopsis", "English", Budget: -500m));

        SetupValidRelations(); // Hjälpmetod som mockar Director, Country, Genre
        _movieRepoMock.Setup(r => r.TitleExistsAsync("Valid Title", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        // Act & Assert
        var ex = await Assert.ThrowsAsync<BadRequestException>(() => _sut.CreateMovieAsync(request, TestContext.Current.CancellationToken));
        Assert.Contains("negative", ex.Message, StringComparison.OrdinalIgnoreCase);
    }
    private void SetupValidRelations(string genreName = "Sci-Fi")
    {
        _directorRepoMock.Setup(r => r.FindByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Director { Id = 1, Name = "Christopher Nolan" });

        _countryRepoMock.Setup(r => r.FindByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Country { Id = 1, Name = "United States" });

        _genreRepoMock.Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new Genre { Id = 1, Name = genreName }]);

        _actorRepoMock.Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
    }

}
