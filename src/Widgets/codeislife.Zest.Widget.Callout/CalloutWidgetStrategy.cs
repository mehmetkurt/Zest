using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Widget.Callout;

/// <summary>
/// Örnek widget paketi — <c>callout</c> Public HTML; markup şablon + tema override.
/// </summary>
public sealed class CalloutWidgetStrategy : PackageTemplatedWidgetRenderingStrategyBase
{
    public CalloutWidgetStrategy()
        : this(null, null)
    {
    }

    public CalloutWidgetStrategy(
        IWidgetMarkupTemplateResolver? templates,
        IZestSettings? settings = null)
        : base(templates, settings)
    {
    }

    protected override IReadOnlyDictionary<string, string> BuildTokens(string? configJson)
    {
        var title = ConfigOrDefault(configJson, "title");
        var text = ConfigOrDefault(configJson, "text");
        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["title"] = Encode(title),
            ["text"] = Encode(text)
        };
    }
}
