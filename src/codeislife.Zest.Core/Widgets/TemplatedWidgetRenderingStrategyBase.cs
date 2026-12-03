using System.Net;

namespace codeislife.Zest.Core.Widgets;

/// <summary>
/// Markup’ı gömülü şablondan (tema override → paket varsayılanı) üreten strategy tabanı.
/// Config parse / token üretimi C#’ta kalır; HTML iskeleti şablonda. Temada iş mantığı yok.
/// </summary>
public abstract class TemplatedWidgetRenderingStrategyBase : WidgetRenderingStrategyBase
{
    private readonly IWidgetMarkupTemplateResolver? _templates;

    protected TemplatedWidgetRenderingStrategyBase(IWidgetMarkupTemplateResolver? templates = null)
    {
        _templates = templates;
    }

    public sealed override string RenderHtml(string? configJson)
    {
        var tokens = BuildTokens(configJson);
        var package = GetType().Assembly;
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
    /// Config → HTML-encode edilmiş token sözlüğü (<c>{{key}}</c>).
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
