using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using MovieInfo.API.Extensions.DI;
using MovieInfo.API.Infrastructure;
using MovieInfo.Presentation.Controllers;
using Scalar.AspNetCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MovieInfo.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers(options =>
            {
                options.ReturnHttpNotAcceptable = true;
                options.InputFormatters.Insert(0, GetJsonPatchInputFormatter());
            })
                .AddApplicationPart(typeof(MoviesController).Assembly);

            builder.Services.AddProblemDetails();
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddSqlServerPersistence(builder.Configuration);
            builder.Services.AddApplicationServices();
            builder.Services.AddOpenApi();
            builder.Services.AddHostedService<ReviewCleanupBackgroundService>();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                await app.SeedDataAsync();
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseExceptionHandler();
            app.UseStatusCodePages();
            app.Use(async (context, next) =>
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

                await next();
            });
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseAcceptHeaderValidation();
            app.MapControllers();

            await app.RunAsync();
        }
        static NewtonsoftJsonPatchInputFormatter GetJsonPatchInputFormatter()
        {
            var builder = new ServiceCollection()
                .AddLogging()
                .AddMvc()
                .AddNewtonsoftJson()
                .Services.BuildServiceProvider();

            return builder
                .GetRequiredService<IOptions<MvcOptions>>()
                .Value
                .InputFormatters
                .OfType<NewtonsoftJsonPatchInputFormatter>()
                .First();
        }
    }
}
