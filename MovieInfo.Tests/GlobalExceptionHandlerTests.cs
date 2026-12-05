using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using MovieInfo.API.Infrastructure;
using MovieInfo.Core.Exceptions;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.Tests;

public class GlobalExceptionHandlerTests
{
    private readonly Mock<IProblemDetailsService> _problemDetailsServiceMock = new();
    private readonly GlobalExceptionHandler _sut;

    public GlobalExceptionHandlerTests()
    {
        _problemDetailsServiceMock
            .Setup(s => s.TryWriteAsync(It.IsAny<ProblemDetailsContext>()))
            .ReturnsAsync(true);

        _sut = new GlobalExceptionHandler(
            _problemDetailsServiceMock.Object,
            NullLogger<GlobalExceptionHandler>.Instance);
    }

    [Theory]
    [InlineData(typeof(NotFoundException), StatusCodes.Status404NotFound, "Resource Not Found")]
    [InlineData(typeof(BadRequestException), StatusCodes.Status400BadRequest, "Bad Request")]
    [InlineData(typeof(ConflictException), StatusCodes.Status409Conflict, "Conflict")]
    [InlineData(typeof(UnauthorizedAccessException), StatusCodes.Status401Unauthorized, "Unauthorized")]
    [InlineData(typeof(Exception), StatusCodes.Status500InternalServerError, "Internal Server Error")]
    public async Task TryHandleAsync_MapsExceptionToExpectedStatusCodeAndProblemDetails(
        Type exceptionType,
        int expectedStatusCode,
        string expectedTitle)
    {
        // Arrange
        var exception = (Exception)Activator.CreateInstance(exceptionType, "Sensitive internal details")!;
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Method = "GET";
        httpContext.Request.Path = "/api/movies/999";

        ProblemDetailsContext? capturedContext = null;
        _problemDetailsServiceMock
            .Setup(s => s.TryWriteAsync(It.IsAny<ProblemDetailsContext>()))
            .Callback<ProblemDetailsContext>(ctx => capturedContext = ctx)
            .ReturnsAsync(true);

        // Act
        var handled = await _sut.TryHandleAsync(httpContext, exception, CancellationToken.None);

        // Assert
        Assert.True(handled);
        Assert.Equal(expectedStatusCode, httpContext.Response.StatusCode);
        Assert.NotNull(capturedContext);
        Assert.Equal(expectedTitle, capturedContext.ProblemDetails.Title);
        Assert.Equal(expectedStatusCode, capturedContext.ProblemDetails.Status);
        Assert.Equal("GET /api/movies/999", capturedContext.ProblemDetails.Instance);

        if (expectedStatusCode == StatusCodes.Status500InternalServerError)
        {
            Assert.Equal("An unexpected error occurred.", capturedContext.ProblemDetails.Detail);
        }
        else
        {
            Assert.Equal("Sensitive internal details", capturedContext.ProblemDetails.Detail);
        }
    }
}
