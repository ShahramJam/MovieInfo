using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using MovieInfo.Core.Exceptions;
using MovieInfo.Core.Interfaces;
using MovieInfo.Core.Models;
using MovieInfo.Services;
using MovieInfo.Shared.DTOs.Reviews;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Tests.Services;

public class ReviewServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IMovieRepository> _movieRepoMock = new();
    private readonly Mock<IReviewRepository> _reviewRepoMock = new();
    private readonly ReviewService _sut;

    public ReviewServiceTests()
    {
        _unitOfWorkMock.Setup(u => u.Movies).Returns(_movieRepoMock.Object);
        _unitOfWorkMock.Setup(u => u.Reviews).Returns(_reviewRepoMock.Object);

        _sut = new ReviewService(_unitOfWorkMock.Object, NullLogger<ReviewService>.Instance);
    }

    [Fact]
    public async Task CreateMovieReviewAsync_WhenMovieOlderThan20YearsAndHas5Reviews_ThrowsBadRequestException()
    {
        // Arrange
        var oldMovie = new Movie { Id = 1, Title = "The Matrix", Year = 1999 };
        var request = new CreateReviewRequest("NewReviewer", "Great sci-fi!", 5);

        _movieRepoMock.Setup(r => r.FindByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(oldMovie);
        _reviewRepoMock.Setup(r => r.ReviewerExistsAsync(1, "NewReviewer", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _reviewRepoMock.Setup(r => r.CountByMovieIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(5);

        // Act & Assert
        await Assert.ThrowsAsync<BadRequestException>(() => _sut.CreateMovieReviewAsync(1, request, TestContext.Current.CancellationToken));
        _reviewRepoMock.Verify(r => r.Add(It.IsAny<Review>()), Times.Never);
    }

    [Fact]
    public async Task CreateMovieReviewAsync_WhenValid_AddsReviewAndSavesChanges()
    {
        // Arrange
        var recentMovie = new Movie { Id = 2, Title = "Dune: Part Two", Year = 2024 };
        var request = new CreateReviewRequest("Alex", "Masterpiece!", 5);

        _movieRepoMock.Setup(r => r.FindByIdAsync(2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(recentMovie);
        _reviewRepoMock.Setup(r => r.ReviewerExistsAsync(2, "Alex", It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _reviewRepoMock.Setup(r => r.CountByMovieIdAsync(2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(3);

        // Act
        var result = await _sut.CreateMovieReviewAsync(2, request, TestContext.Current.CancellationToken);

        // Assert
        Assert.Equal("Alex", result.ReviewerName);
        Assert.Equal(5, result.Rating);
        _reviewRepoMock.Verify(r => r.Add(It.IsAny<Review>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
