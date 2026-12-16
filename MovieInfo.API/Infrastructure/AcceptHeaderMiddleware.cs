using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using MovieInfo.API.Infrastructure.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MovieInfo.API.Infrastructure;

public sealed class AcceptHeaderMiddleware(
    RequestDelegate next,
    ILogger<AcceptHeaderMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var acceptHeaders = context.Request.Headers.Accept;

        if (acceptHeaders.Count > 0 &&
            !acceptHeaders.Any(h => h is not null &&
                (h.Contains("application/json", StringComparison.OrdinalIgnoreCase) ||
                 h.Contains("*/*", StringComparison.OrdinalIgnoreCase))))
        {
            if (logger.IsEnabled(LogLevel.Warning))
            {
                logger.UnsupportedAcceptHeader(
                    context.Request.Method,
                    context.Request.Path,
                    acceptHeaders.ToString());
            }

            context.Response.StatusCode = StatusCodes.Status406NotAcceptable;
            return;
        }

        await next(context);
    }
}
