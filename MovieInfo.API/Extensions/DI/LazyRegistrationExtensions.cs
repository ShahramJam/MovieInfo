using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System;

namespace MovieInfo.API.Extensions.DI;

internal static class LazyRegistrationExtensions
{
    public static IServiceCollection AddLazySupport(this IServiceCollection services)
    { // TryAddTransient ensures Lazy<> isn't registered twice if AddSqlServerPersistence already added it
        services.TryAddTransient(typeof(Lazy<>), typeof(LazyService<>));

        return services;
    }

    private sealed class LazyService<T>(IServiceProvider provider)
    : Lazy<T>(provider.GetRequiredService<T>) where T : notnull;
}
