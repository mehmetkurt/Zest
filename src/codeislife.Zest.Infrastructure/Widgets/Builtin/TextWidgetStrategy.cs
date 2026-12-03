using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Infrastructure.Widgets.Builtin;

/// <summary>Builtin <c>text</c> — Public HTML.</summary>
public sealed class TextWidgetStrategy : IWidgetRenderingStrategy
{
    public ZestWidgetManifest Manifest { get; } = new()
    {
        Id = "text",
        Version = "0.1.0",
        Label = "Metin",
        Description = "Serbest metin gövdesi",
        DefaultConfig = new Dictionary<string, object?> { ["text"] = "Yeni metin" },
        Fields =
        [
            new ZestWidgetField { Key = "text", Label = "İçerik", Kind = ZestWidgetFieldKind.Textarea }
        ]
    };

    public string WidgetType => Manifest.Id;

    public string RenderHtml(string? configJson)
    {
        var text = WidgetConfigJson.ReadString(configJson, "text")
                   ?? WidgetConfigJson.ReadString(configJson, "v")
                   ?? string.Empty;
        return $"        <p class=\"zest-widget-text\">{WidgetConfigJson.Encode(text)}</p>\n";
    }
}
