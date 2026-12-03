using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Infrastructure.Widgets.Builtin;

/// <summary>Builtin <c>heading</c> — Public HTML.</summary>
public sealed class HeadingWidgetStrategy : IWidgetRenderingStrategy
{
    public ZestWidgetManifest Manifest { get; } = new()
    {
        Id = "heading",
        Version = "0.1.0",
        Label = "Başlık",
        Description = "Sayfa veya bölüm başlığı",
        DefaultConfig = new Dictionary<string, object?> { ["text"] = "Yeni başlık" },
        Fields =
        [
            new ZestWidgetField { Key = "text", Label = "İçerik", Kind = ZestWidgetFieldKind.Textarea }
        ]
    };

    public string WidgetType => Manifest.Id;

    public string RenderHtml(string? configJson)
    {
        var text = WidgetConfigJson.ReadString(configJson, "text") ?? string.Empty;
        return $"        <h1 class=\"zest-widget-heading\">{WidgetConfigJson.Encode(text)}</h1>\n";
    }
}
