using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Infrastructure.Widgets.Builtin;

/// <summary>Builtin <c>image</c> — şablon + partial + settings defaults.</summary>
public sealed class ImageWidgetStrategy : TemplatedWidgetRenderingStrategyBase
{
    public ImageWidgetStrategy()
        : this(null, null)
    {
    }

    public ImageWidgetStrategy(
        IWidgetMarkupTemplateResolver? templates,
        IZestSettings? settings = null)
        : base(templates, settings)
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
        var src = ConfigOrDefault(configJson, "src");
        var alt = ConfigOrDefault(configJson, "alt");
        var partialTokens = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["src"] = Encode(src),
            ["alt"] = Encode(alt)
        };
        var html = string.IsNullOrWhiteSpace(src)
            ? RenderPartial(WidgetType + ".empty", partialTokens)
            : RenderPartial(WidgetType + ".img", partialTokens);

        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["src"] = Encode(src),
            ["alt"] = Encode(alt),
            ["html"] = html
        };
    }
}
