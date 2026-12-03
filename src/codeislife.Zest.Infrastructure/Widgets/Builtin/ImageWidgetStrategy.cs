using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Infrastructure.Widgets.Builtin;

/// <summary>Builtin <c>image</c> — Public HTML (şablon + tema override).</summary>
public sealed class ImageWidgetStrategy : TemplatedWidgetRenderingStrategyBase
{
    public ImageWidgetStrategy()
        : this(null)
    {
    }

    public ImageWidgetStrategy(IWidgetMarkupTemplateResolver? templates)
        : base(templates)
    {
    }

    public override ZestWidgetManifest Manifest { get; } = new()
    {
        Id = "image",
        Version = "0.1.0",
        Label = "Görsel",
        Description = "Admin medya kütüphanesinden seçilen görsel",
        DefaultConfig = new Dictionary<string, object?>
        {
            ["alt"] = "Görsel",
            ["src"] = "",
            ["mediaId"] = ""
        },
        Fields =
        [
            new ZestWidgetField { Key = "alt", Label = "Alt metin", Kind = ZestWidgetFieldKind.Text },
            new ZestWidgetField { Key = "src", Label = "Kaynak", Kind = ZestWidgetFieldKind.Media }
        ]
    };

    protected override IReadOnlyDictionary<string, string> BuildTokens(string? configJson)
    {
        var src = WidgetConfigJson.ReadString(configJson, "src") ?? string.Empty;
        var alt = WidgetConfigJson.ReadString(configJson, "alt") ?? string.Empty;
        // #if yok — boş src için encode-safe fragment; dolu src için img iskeleti token’ları.
        var html = string.IsNullOrWhiteSpace(src)
            ? "        <p class=\"zest-widget-image-empty\">Görsel yok</p>"
            : $"        <img class=\"zest-widget-image\" src=\"{Encode(src)}\" alt=\"{Encode(alt)}\" width=\"1200\" height=\"800\" loading=\"lazy\" decoding=\"async\" />";

        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["src"] = Encode(src),
            ["alt"] = Encode(alt),
            ["html"] = html
        };
    }

    protected override string RenderFallbackHtml(
        IReadOnlyDictionary<string, string> tokens,
        string? configJson)
    {
        var html = tokens.GetValueOrDefault("html") ?? string.Empty;
        return html.EndsWith('\n') ? html : html + "\n";
    }
}
