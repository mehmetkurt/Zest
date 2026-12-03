namespace codeislife.Zest.Core.Widgets;

/// <summary>
/// Widget tipi için Public HTML render stratejisi.
/// <see cref="ZestWidgetManifest.Id"/> = <c>CanvasWidget.Type</c>; marketplace yok.
/// </summary>
public interface IWidgetRenderingStrategy
{
    /// <summary>Gömülü veya koddan yüklenen widget manifest’i.</summary>
    ZestWidgetManifest Manifest { get; }

    /// <summary>
    /// Widget tip kimliği (<see cref="ZestWidgetManifest.Id"/> ile aynı).
    /// </summary>
    string WidgetType { get; }

    /// <summary>
    /// <paramref name="configJson"/> → widget iç HTML fragment (satır girintili; encode edilmiş).
    /// Bilinmeyen/boş config güvenli boş içerik üretir; exception fırlatmaz.
    /// </summary>
    string RenderHtml(string? configJson);
}
