using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Widgets;
using codeislife.Zest.Infrastructure.Contents;
using codeislife.Zest.Infrastructure.Settings;
using codeislife.Zest.Infrastructure.Widgets.Builtin;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace codeislife.Zest.Infrastructure.Widgets;

/// <summary>Builtin widget strategies + registry + canvas HTML renderer.</summary>
public static class ZestWidgetInfrastructureExtensions
{
    /// <summary>
    /// heading/text/image builtin strategies + <see cref="IWidgetStrategyRegistry"/> +
    /// strategy-backed <see cref="ICanvasHtmlRenderer"/>. Marketplace yok.
    /// </summary>
    public static IServiceCollection AddZestWidgets(this IServiceCollection services)
    {
        services.TryAddSingleton<IZestSiteSettingsStore, InMemoryZestSiteSettingsStore>();
        services.TryAddSingleton<IZestSettings>(sp =>
            new OverlayZestSettings(
                ZestSettingsLoader.LoadEmbedded(),
                sp.GetRequiredService<IZestSiteSettingsStore>()));
        services.TryAddSingleton<IWidgetMarkupTemplateResolver, ZestWidgetMarkupTemplateResolver>();

        services.TryAddEnumerable(ServiceDescriptor.Singleton<IWidgetRenderingStrategy, HeadingWidgetStrategy>());
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IWidgetRenderingStrategy, TextWidgetStrategy>());
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IWidgetRenderingStrategy, ImageWidgetStrategy>());

        services.TryAddSingleton<IWidgetStrategyRegistry>(sp =>
            new ZestWidgetStrategyRegistry(sp.GetServices<IWidgetRenderingStrategy>()));

        services.TryAddSingleton<IWidgetEnablementStore, InMemoryWidgetEnablementStore>();

        services.TryAddSingleton<ICanvasHtmlRenderer, BuiltinCanvasHtmlRenderer>();
        return services;
    }
}
