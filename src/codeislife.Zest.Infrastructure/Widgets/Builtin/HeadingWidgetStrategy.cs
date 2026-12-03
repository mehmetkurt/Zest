using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Infrastructure.Widgets.Builtin;

/// <summary>Builtin <c>heading</c> — şablon + <c>zest.settings.json</c> defaults.</summary>
public sealed class HeadingWidgetStrategy : TemplatedWidgetRenderingStrategyBase
{
    public HeadingWidgetStrategy()
        : this(null, null)
    {
    }

    public HeadingWidgetStrategy(
        IWidgetMarkupTemplateResolver? templates,
        IZestSettings? settings = null)
        : base(templates, settings)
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
        ],
        AllowedParents = ["*"],
        AllowInAreas =
        [
            ZestWidgetPlacement.AreaContent,
            ZestWidgetPlacement.AreaHeader,
            ZestWidgetPlacement.AreaFooter,
            ZestWidgetPlacement.AreaPane
        ]
    };

    protected override IReadOnlyDictionary<string, string> BuildTokens(string? configJson)
    {
        var text = ConfigOrDefault(configJson, "text");
        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["text"] = Encode(text)
        };
    }
}
