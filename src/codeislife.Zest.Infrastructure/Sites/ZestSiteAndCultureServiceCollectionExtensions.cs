using codeislife.Zest.Core.Localization;
using codeislife.Zest.Core.Sites;
using codeislife.Zest.Infrastructure.Localization;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Infrastructure.Sites;

/// <summary>
/// Site + culture context DI ve middleware — multi-tenant shell / i18n marketplace yok.
/// </summary>
public static class ZestSiteAndCultureServiceCollectionExtensions
{
    public static IServiceCollection AddZestSiteAndCulture(this IServiceCollection services)
    {
        services.AddSingleton<IZestCultureCatalog, StubZestCultureCatalog>();
        services.AddSingleton<IZestCultureResolver, QueryAndAcceptLanguageCultureResolver>();
        services.AddSingleton<IZestContentCultureAssociationStore, StubZestContentCultureAssociationStore>();
        services.AddSingleton<IZestSiteCatalog, StubZestSiteCatalog>();
        services.AddSingleton<IZestSiteResolver, HostHeaderSiteResolver>();
        services.AddScoped<ZestRequestAmbient>();
        services.AddScoped<IZestSiteContext>(sp => sp.GetRequiredService<ZestRequestAmbient>());
        services.AddScoped<IZestCultureContext>(sp => sp.GetRequiredService<ZestRequestAmbient>());
        return services;
    }

    /// <summary>Request ambient çözümleme — routing öncesi çağrılmalı.</summary>
    public static IApplicationBuilder UseZestSiteAndCulture(this IApplicationBuilder app) =>
        app.UseMiddleware<ZestSiteAndCultureMiddleware>();
}
