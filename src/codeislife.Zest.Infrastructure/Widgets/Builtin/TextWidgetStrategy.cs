using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Infrastructure.Widgets.Builtin;

/// <summary>Builtin <c>text</c> — şablon + <c>zest.settings.json</c> defaults.</summary>
public sealed class TextWidgetStrategy : TemplatedWidgetRenderingStrategyBase
{
    public TextWidgetStrategy()
        : this(null, null)
    {
    }

    public TextWidgetStrategy(
        IWidgetMarkupTemplateResolver? templates,
        IZestSettings? settings = null)
        : base(templates, settings)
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
        var text = WidgetConfigReader.ReadString(configJson, "text")
                   ?? WidgetConfigReader.ReadString(configJson, "v")
                   ?? Settings.GetWidgetString(WidgetType, "text")
                   ?? string.Empty;
        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["text"] = Encode(text)
        };
    }
}
