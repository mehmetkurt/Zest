using System.Net;
using System.Reflection;

namespace codeislife.Zest.Core.Widgets;

/// <summary>
/// Markup’ı gömülü şablondan (tema override → paket/infra varsayılanı) üreten strategy tabanı.
/// Config parse / token üretimi C#’ta kalır; HTML iskeleti şablonda. Temada iş mantığı yok.
/// Builtin (çoklu strategy / tek assembly) ve tek-widget paketler bu tabanı kullanır.
/// </summary>
public abstract class TemplatedWidgetRenderingStrategyBase : IWidgetRenderingStrategy
{
    private readonly IWidgetMarkupTemplateResolver? _templates;

    protected TemplatedWidgetRenderingStrategyBase(IWidgetMarkupTemplateResolver? templates = null)
    {
        _templates = templates;
    }

    public abstract ZestWidgetManifest Manifest { get; }

    public string WidgetType => Manifest.Id;

    public string RenderHtml(string? configJson)
    {
        var tokens = BuildTokens(configJson);
        var package = TemplatePackageAssembly;
        var template = _templates?.Resolve(WidgetType, package)
                       ?? WidgetMarkupTemplateLoader.TryLoad(package, WidgetType);

        if (!string.IsNullOrEmpty(template))
        {
            var rendered = WidgetMarkupTemplateEngine.Render(template, tokens);
            return rendered.EndsWith('\n') ? rendered : rendered + "\n";
        }

        return RenderFallbackHtml(tokens, configJson);
    }

    /// <summary>
    /// Şablonun arandığı paket/infra assembly (varsayılan: strategy tipi).
    /// </summary>
    protected virtual Assembly TemplatePackageAssembly => GetType().Assembly;

    /// <summary>
    /// Config → HTML-encode edilmiş token sözlüğü (<c>{{key}}</c>).
    /// Liste tekrarları için önceden üretilmiş encode-safe fragment (<c>itemsHtml</c>) kullanılabilir.
    /// </summary>
    protected abstract IReadOnlyDictionary<string, string> BuildTokens(string? configJson);

    /// <summary>
    /// Şablon yoksa güvenli fallback HTML (paket göçü / test).
    /// </summary>
    protected abstract string RenderFallbackHtml(
        IReadOnlyDictionary<string, string> tokens,
        string? configJson);

    /// <summary>HTML-özel karakter encode (Türkçe harfler korunur).</summary>
    protected static string Encode(string value) =>
        value
            .Replace("&", "&amp;", StringComparison.Ordinal)
            .Replace("<", "&lt;", StringComparison.Ordinal)
            .Replace(">", "&gt;", StringComparison.Ordinal)
            .Replace("\"", "&quot;", StringComparison.Ordinal)
            .Replace("'", "&#39;", StringComparison.Ordinal);

    /// <summary><see cref="WebUtility.HtmlEncode"/> ile aynı yüzey (test/kolaylık).</summary>
    protected static string EncodeWeb(string value) => WebUtility.HtmlEncode(value);
}

/// <summary>
/// Tek-widget paketler (<c>codeislife.Zest.Widget.*</c>) — manifest assembly’deki
/// <c>zest.widget.json</c>’dan yüklenir.
/// </summary>
public abstract class PackageTemplatedWidgetRenderingStrategyBase : TemplatedWidgetRenderingStrategyBase
{
    private readonly ZestWidgetManifest _manifest;

    protected PackageTemplatedWidgetRenderingStrategyBase(IWidgetMarkupTemplateResolver? templates = null)
        : base(templates)
    {
        _manifest = ZestWidgetManifestLoader.LoadFromAssembly(GetType().Assembly);
    }

    public sealed override ZestWidgetManifest Manifest => _manifest;
}
