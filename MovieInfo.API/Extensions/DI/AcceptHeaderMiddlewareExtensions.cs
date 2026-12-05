using Microsoft.AspNetCore.Builder;
using MovieInfo.API.Infrastructure;

public static class AcceptHeaderMiddlewareExtensions
{
    public static IApplicationBuilder UseAcceptHeaderValidation(this IApplicationBuilder app) =>
        app.UseMiddleware<AcceptHeaderMiddleware>();
}