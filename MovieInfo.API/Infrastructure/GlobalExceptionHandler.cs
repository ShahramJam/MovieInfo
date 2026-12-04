using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using MovieInfo.Core.Exceptions;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MovieInfo.API.Infrastructure;

public sealed class GlobalExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is ApiException)
        {
            logger.LogWarning("Handled API exception: {ExceptionType} - {Message}", exception.GetType().Name, exception.Message);
        }
        else
        {
            logger.LogError(exception, "Unhandled exception occurred: {Message}", exception.Message);
        }

        var (statusCode, title) = exception switch
        {
            BadRequestException or ArgumentException or BadHttpRequestException
                => (StatusCodes.Status400BadRequest, "Bad Request"),
            NotFoundException or KeyNotFoundException
                => (StatusCodes.Status404NotFound, "Resource Not Found"),
            ConflictException or InvalidOperationException
                => (StatusCodes.Status409Conflict, "Conflict"),
            UnauthorizedAccessException
                => (StatusCodes.Status401Unauthorized, "Unauthorized"),
            _ => (StatusCodes.Status500InternalServerError, "Internal Server Error")
        };

        httpContext.Response.StatusCode = statusCode;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Title = title,
                Status = statusCode,
                Detail = statusCode == StatusCodes.Status500InternalServerError
                    ? "An unexpected error occurred."
                    : exception.Message,
                Instance = $"{httpContext.Request.Method} {httpContext.Request.Path}"
            }
        });
    }
}
