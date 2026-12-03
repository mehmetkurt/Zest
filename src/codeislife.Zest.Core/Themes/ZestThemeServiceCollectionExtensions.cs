using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace codeislife.Zest.Core.Themes;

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
