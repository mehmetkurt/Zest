using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace codeislife.Zest.Core.Themes;

/// <summary>Tema keşif / kayıt DI uzantıları.</summary>
public static class ZestThemeServiceCollectionExtensions
{
    /// <summary>Tek bir tema tipini kaydeder (discovery).</summary>
    public static IServiceCollection AddZestTheme<TTheme>(this IServiceCollection services)
        where TTheme : class, IZestTheme, new()
    {
        services.TryAddEnumerable(
            ServiceDescriptor.Singleton<IZestThemeRegistration, ZestThemeRegistration<TTheme>>());
        return services;
    }

    /// <summary>
    /// Verilen assembly’lerde <see cref="IZestTheme"/> uygulamalarını keşfeder ve kaydeder.
    /// </summary>
    public static IServiceCollection AddZestThemesFromAssemblies(
        this IServiceCollection services,
        params Assembly[] assemblies)
    {
        ArgumentNullException.ThrowIfNull(assemblies);
        foreach (var type in ZestThemeDiscovery.DiscoverThemeTypes(assemblies))
        {
            var registrationType = typeof(ZestThemeRegistration<>).MakeGenericType(type);
            services.TryAddEnumerable(
                ServiceDescriptor.Singleton(typeof(IZestThemeRegistration), registrationType));
        }

        return services;
    }
}

/// <summary>Tema registry doğrulama / Use noktası.</summary>
public static class ZestThemeHostApplicationExtensions
{
    /// <summary>
    /// Tema registry’nin DI’da olduğunu doğrular (WebApplication / Generic Host).
    /// </summary>
    public static THost UseZestThemes<THost>(this THost host)
        where THost : IHost
    {
        ArgumentNullException.ThrowIfNull(host);
        _ = host.Services.GetRequiredService<IZestThemeRegistry>();
        _ = host.Services.GetRequiredService<IZestTheme>();
        return host;
    }
}
