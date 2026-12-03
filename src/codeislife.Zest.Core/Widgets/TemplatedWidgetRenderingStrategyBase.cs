using System.Net;
using System.Reflection;
using System.Text;
using codeislife.Zest.Core.Settings;

namespace codeislife.Zest.Core.Widgets;

/// <summary>
/// Markup’ı gömülü şablondan (tema override → paket/infra varsayılanı) üreten strategy tabanı.
/// Config parse C#’ta; HTML iskeleti / item / partial / fallback → <c>templates/widgets/</c>.
/// Varsayılan veri → global <c>zest.settings.json</c> (<see cref="IZestSettings"/>).
/// </summary>
public abstract class TemplatedWidgetRenderingStrategyBase : IWidgetRenderingStrategy
{
    private readonly IWidgetMarkupTemplateResolver? _templates;
    private readonly IZestSettings? _settings;

    protected TemplatedWidgetRenderingStrategyBase(
        IWidgetMarkupTemplateResolver? templates = null,
        IZestSettings? settings = null)
    {
        _templates = templates;
        _settings = settings;
    }

    public abstract ZestWidgetManifest Manifest { get; }

    public string WidgetType => Manifest.Id;

    /// <summary>Global ayarlar (yoksa gömülü Core fallback lazy yüklenir).</summary>
    protected IZestSettings Settings =>
        _settings ?? EmbeddedSettings.Value;

    private static readonly Lazy<IZestSettings> EmbeddedSettings =
        new(() => ZestSettingsLoader.LoadEmbedded());

    public string RenderHtml(string? configJson)
    {
        var tokens = BuildTokens(configJson);
        var template = ResolveTemplate(WidgetType)
                       ?? ResolveTemplate(WidgetType + ".fallback");

        if (!string.IsNullOrEmpty(template))
        {
            var rendered = WidgetMarkupTemplateEngine.Render(template, tokens);
            return rendered.EndsWith('\n') ? rendered : rendered + "\n";
        }

        // Son çare — şablon yoksa boş (paket göçü / test).
        return string.Empty;
    }

    /// <summary>Şablonun arandığı paket/infra assembly (varsayılan: strategy tipi).</summary>
    protected virtual Assembly TemplatePackageAssembly => GetType().Assembly;

    /// <summary>
    /// Config → HTML-encode edilmiş token sözlüğü.
    /// Liste satırları / opsiyonel bloklar <see cref="RenderPartial"/> / <see cref="RenderItems"/> ile üretilir.
    /// </summary>
    protected abstract IReadOnlyDictionary<string, string> BuildTokens(string? configJson);

    /// <summary>
    /// Tema → paket sırasıyla şablon çözer.
    /// <paramref name="templateId"/> örn. <c>faq</c>, <c>faq.item</c>, <c>hero-slideshow.media</c>.
    /// </summary>
    protected string? ResolveTemplate(string templateId)
    {
        if (string.IsNullOrWhiteSpace(templateId))
            return null;

        var package = TemplatePackageAssembly;
        return _templates?.Resolve(templateId, package)
               ?? WidgetMarkupTemplateLoader.TryLoad(package, templateId);
    }

    /// <summary>Tek partial şablon render (yoksa boş).</summary>
    protected string RenderPartial(string templateId, IReadOnlyDictionary<string, string> tokens)
    {
        var template = ResolveTemplate(templateId);
        if (string.IsNullOrEmpty(template))
            return string.Empty;

        return WidgetMarkupTemplateEngine.Render(template, tokens).TrimEnd('\r', '\n');
    }

    /// <summary>
    /// Liste satırları: her öğe için <c>{widgetType}.item</c> (veya özel id) şablonu.
    /// C# yalnızca döngü + token; HTML iskeleti şablonda.
    /// </summary>
    protected string RenderItems(
        string itemTemplateId,
        IEnumerable<IReadOnlyDictionary<string, string>> itemTokenSets)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(itemTemplateId);
        ArgumentNullException.ThrowIfNull(itemTokenSets);

        var template = ResolveTemplate(itemTemplateId);
        if (string.IsNullOrEmpty(template))
            return string.Empty;

        var sb = new StringBuilder();
        foreach (var itemTokens in itemTokenSets)
        {
            var rendered = WidgetMarkupTemplateEngine.Render(template, itemTokens).TrimEnd('\r', '\n');
            if (rendered.Length == 0)
                continue;
            sb.AppendLine(rendered);
        }

        return sb.ToString().TrimEnd('\r', '\n');
    }

    /// <summary>Config string yoksa <c>zest.settings.json</c> widget default.</summary>
    protected string ConfigOrDefault(string? configJson, string propertyName, string? fallback = null)
    {
        var fromConfig = WidgetConfigReader.ReadString(configJson, propertyName);
        if (!string.IsNullOrWhiteSpace(fromConfig))
            return fromConfig;

        var fromSettings = Settings.GetWidgetString(WidgetType, propertyName);
        if (!string.IsNullOrWhiteSpace(fromSettings))
            return fromSettings!;

        return fallback ?? string.Empty;
    }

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

    protected PackageTemplatedWidgetRenderingStrategyBase(
        IWidgetMarkupTemplateResolver? templates = null,
        IZestSettings? settings = null)
        : base(templates, settings)
    {
        _manifest = ZestWidgetManifestLoader.LoadFromAssembly(GetType().Assembly);
    }

    public sealed override ZestWidgetManifest Manifest => _manifest;
}
