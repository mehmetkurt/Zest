using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Infrastructure.Widgets.Builtin;

/// <summary>Builtin <c>image</c> — Public HTML.</summary>
public sealed class ImageWidgetStrategy : IWidgetRenderingStrategy
{
    public ZestWidgetManifest Manifest { get; } = new()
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

    public string WidgetType => Manifest.Id;

    public string RenderHtml(string? configJson)
    {
        var src = WidgetConfigJson.ReadString(configJson, "src") ?? string.Empty;
        var alt = WidgetConfigJson.ReadString(configJson, "alt") ?? string.Empty;
        if (string.IsNullOrWhiteSpace(src))
            return "        <p class=\"zest-widget-image-empty\">Görsel yok</p>\n";

        return
            $"        <img class=\"zest-widget-image\" src=\"{WidgetConfigJson.Encode(src)}\" alt=\"{WidgetConfigJson.Encode(alt)}\" width=\"1200\" height=\"800\" loading=\"lazy\" decoding=\"async\" />\n";
    }
}
