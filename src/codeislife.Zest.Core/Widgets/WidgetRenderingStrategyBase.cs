namespace codeislife.Zest.Core.Widgets;

/// <summary>
/// Manifest’i assembly yanındaki <c>zest.widget.json</c>’dan yükleyen strategy tabanı
/// (tek-widget paketler: <c>codeislife.Zest.Widget.*</c>).
/// </summary>
public abstract class WidgetRenderingStrategyBase : IWidgetRenderingStrategy
{
    protected WidgetRenderingStrategyBase()
    {
        Manifest = ZestWidgetManifestLoader.LoadFromAssembly(GetType().Assembly);
    }

    public ZestWidgetManifest Manifest { get; }

    public string WidgetType => Manifest.Id;

    public abstract string RenderHtml(string? configJson);
}
