using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MovieInfo.Core.Interfaces;
using MovieInfo.Data.Context;
using MovieInfo.Data.Identity;
using MovieInfo.Data.Repositories;
using MovieInfo.Data.Seed;
using System;
using System.Linq;
using System.Reflection;

namespace MovieInfo.API.Extensions.DI;

public static class PersistenceExtensions
{
    public static IServiceCollection AddSqlServerPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MovieInfoDb")
            ?? throw new InvalidOperationException("Connection string 'MovieInfoDb' not found.");

        services.AddDbContext<MovieInfoDbContext>(options =>
            options
                .UseSqlServer(connectionString)
                .UseSeeding(DbSeeder.Seed)
                .UseAsyncSeeding(DbSeeder.SeedAsync));

        services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<MovieInfoDbContext>();

        services.AddScoped<IIdentityService, IdentityService>();

        services.AddRepositoriesFromAssembly(typeof(MovieInfoDbContext).Assembly);

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }

    private static IServiceCollection AddRepositoriesFromAssembly(this IServiceCollection services, Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);

        services.AddLazySupport();

        var repositoryTypes = assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false }
                     && t.Name.EndsWith("Repository", StringComparison.Ordinal));

        foreach (var implementationType in repositoryTypes)
        {
            var interfaceType = implementationType.GetInterfaces().FirstOrDefault(i => i.Name == $"I{implementationType.Name}");

            if (interfaceType is not null)
            {
                services.AddScoped(interfaceType, implementationType);
            }
        }

        return services;
    }
}
