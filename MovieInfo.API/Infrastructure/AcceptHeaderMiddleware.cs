using Microsoft.AspNetCore.Http;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MovieInfo.API.Infrastructure;

public sealed class AcceptHeaderMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var acceptHeaders = context.Request.Headers.Accept;

        if (acceptHeaders.Count > 0 &&
            !acceptHeaders.Any(h => h is not null &&
                (h.Contains("application/json", StringComparison.OrdinalIgnoreCase) ||
                 h.Contains("*/*", StringComparison.OrdinalIgnoreCase))))
        {
            context.Response.StatusCode = StatusCodes.Status406NotAcceptable;
            return;
        }

        await next(context);
    }
}


