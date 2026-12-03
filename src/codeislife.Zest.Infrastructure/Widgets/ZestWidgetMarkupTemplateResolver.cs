using System.Reflection;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Infrastructure.Widgets;

/// <summary>
/// Aktif tema assembly → widget paket assembly sırasıyla gömülü şablon çözer.
/// <see cref="IZestThemeRegistry.GetActiveTheme"/> kullanır (<see cref="ActiveZestTheme"/> sarmalayıcısı değil).
/// </summary>
public sealed class ZestWidgetMarkupTemplateResolver(IZestThemeRegistry themes) : IWidgetMarkupTemplateResolver
{
    public string? Resolve(string widgetType, Assembly? packageAssembly = null)
    {
        if (string.IsNullOrWhiteSpace(widgetType))
            return null;

        var active = themes.GetActiveTheme();
        var fromTheme = WidgetMarkupTemplateLoader.TryLoad(active.GetType().Assembly, widgetType);
        if (!string.IsNullOrEmpty(fromTheme))
            return fromTheme;

        if (packageAssembly is not null)
            return WidgetMarkupTemplateLoader.TryLoad(packageAssembly, widgetType);

        return null;
    }
}
