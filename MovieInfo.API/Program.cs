using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MovieInfo.API.Extensions.DI;
using MovieInfo.API.Infrastructure;
using MovieInfo.API.Infrastructure.Logging;
using MovieInfo.Presentation.Controllers.v1;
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

            builder.Services.AddCustomApiVersioning();
            builder.Services.AddProblemDetails();
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddSqlServerPersistence(builder.Configuration);
            builder.Services.AddApplicationServices();
            builder.Services.AddHostedService<ReviewCleanupBackgroundService>();
            builder.Services.AddJwtAuthentication(builder.Configuration);

            var app = builder.Build();

            app.UseExceptionHandler();
            app.UseStatusCodePages();

            if (app.Environment.IsDevelopment())
            {
                await app.SeedDataAsync();
                app.UseScalarWithVersioning();
            }

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseAcceptHeaderValidation();
            app.MapControllers();

            app.Logger.ApplicationStarting(app.Environment.EnvironmentName);

            await app.RunAsync();
        }

        private static NewtonsoftJsonPatchInputFormatter GetJsonPatchInputFormatter()
        {
            using var provider = new ServiceCollection()
                .AddLogging()
                .AddMvc()
                .AddNewtonsoftJson()
                .Services.BuildServiceProvider();

            return provider
                .GetRequiredService<IOptions<MvcOptions>>()
                .Value
                .InputFormatters
                .OfType<NewtonsoftJsonPatchInputFormatter>()
                .First();
        }
    }
}
