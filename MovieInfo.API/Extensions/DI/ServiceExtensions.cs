using Microsoft.Extensions.DependencyInjection;
using MovieInfo.Service.Contracts;
using MovieInfo.Services;
using System;
using System.Linq;
using System.Reflection;

namespace MovieInfo.API.Extensions.DI;

public static class ServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddLazySupport();

        services.AddServicesFromAssembly(typeof(ServiceManager).Assembly);

        services.AddScoped<IServiceManager, ServiceManager>();

        return services;
    }

    private static void AddServicesFromAssembly(this IServiceCollection services, Assembly assembly)
    {
        var serviceTypes = assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false }
                     && t.Name.EndsWith("Service", StringComparison.Ordinal));

        foreach (var implementationType in serviceTypes)
        {
            var interfaceType = implementationType.GetInterfaces().FirstOrDefault(i => i.Name == $"I{implementationType.Name}");

            if (interfaceType is not null)
            {
                services.AddScoped(interfaceType, implementationType);
            }
        }
    }


}
