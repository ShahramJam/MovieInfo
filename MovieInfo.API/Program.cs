
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MovieInfo.API.Extensions.DI;
using MovieInfo.API.Infrastructure;
using Scalar.AspNetCore;
using System.Threading.Tasks;

namespace MovieInfo.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddProblemDetails();
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddSqlServerPersistence(builder.Configuration);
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
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            await app.RunAsync();
        }
    }
}
