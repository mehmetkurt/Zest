using System.Reflection;

namespace codeislife.Zest.Core.Widgets;

/// <summary>
/// Widget Public markup şablonu çözümleyici — aktif tema override → paket varsayılanı.
/// Razor/MVC zorunlu değil; Public string-HTML hattına uyar. Temada iş mantığı yok.
/// </summary>
public interface IWidgetMarkupTemplateResolver
{
    /// <summary>
    /// <paramref name="widgetType"/> için HTML fragment şablonu döner; yoksa <c>null</c>.
    /// </summary>
    /// <param name="widgetType"><see cref="ZestWidgetManifest.Id"/>.</param>
    /// <param name="packageAssembly">Widget paket assembly’si (varsayılan şablon kaynağı).</param>
    string? Resolve(string widgetType, Assembly? packageAssembly = null);
}
