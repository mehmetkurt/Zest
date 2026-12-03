using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Infrastructure.Widgets.Builtin;

/// <summary>Builtin <c>text</c> — Public HTML (şablon + tema override).</summary>
public sealed class TextWidgetStrategy : TemplatedWidgetRenderingStrategyBase
{
    public TextWidgetStrategy()
        : this(null)
    {
    }

    public TextWidgetStrategy(IWidgetMarkupTemplateResolver? templates)
        : base(templates)
    {
    }

    public override ZestWidgetManifest Manifest { get; } = new()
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

    protected override IReadOnlyDictionary<string, string> BuildTokens(string? configJson)
    {
        var text = WidgetConfigJson.ReadString(configJson, "text")
                   ?? WidgetConfigJson.ReadString(configJson, "v")
                   ?? string.Empty;
        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["text"] = Encode(text)
        };
    }

    protected override string RenderFallbackHtml(
        IReadOnlyDictionary<string, string> tokens,
        string? configJson)
    {
        var text = tokens.GetValueOrDefault("text") ?? string.Empty;
        return $"        <p class=\"zest-widget-text\">{text}</p>\n";
    }
}
