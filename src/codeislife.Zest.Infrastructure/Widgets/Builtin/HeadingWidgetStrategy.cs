using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Infrastructure.Widgets.Builtin;

/// <summary>Builtin <c>heading</c> — Public HTML (şablon + tema override).</summary>
public sealed class HeadingWidgetStrategy : TemplatedWidgetRenderingStrategyBase
{
    public HeadingWidgetStrategy()
        : this(null)
    {
    }

    public HeadingWidgetStrategy(IWidgetMarkupTemplateResolver? templates)
        : base(templates)
    {
    }

    public override ZestWidgetManifest Manifest { get; } = new()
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

    protected override IReadOnlyDictionary<string, string> BuildTokens(string? configJson)
    {
        var text = WidgetConfigJson.ReadString(configJson, "text") ?? string.Empty;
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
        return $"        <h1 class=\"zest-widget-heading\">{text}</h1>\n";
    }
}
