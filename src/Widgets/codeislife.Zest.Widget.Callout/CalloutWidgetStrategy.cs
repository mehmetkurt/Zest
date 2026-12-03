using System.Text.Json;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Widget.Callout;

/// <summary>
/// Örnek widget paketi — <c>callout</c> Public HTML; markup şablon + tema override.
/// </summary>
public sealed class CalloutWidgetStrategy : PackageTemplatedWidgetRenderingStrategyBase
{
    public CalloutWidgetStrategy()
        : this(null)
    {
    }

    public CalloutWidgetStrategy(IWidgetMarkupTemplateResolver? templates)
        : base(templates)
    {
    }

    protected override IReadOnlyDictionary<string, string> BuildTokens(string? configJson)
    {
        var title = ReadString(configJson, "title") ?? string.Empty;
        var text = ReadString(configJson, "text") ?? string.Empty;
        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["title"] = Encode(title),
            ["text"] = Encode(text)
        };
    }

    protected override string RenderFallbackHtml(
        IReadOnlyDictionary<string, string> tokens,
        string? configJson)
    {
        var title = tokens.GetValueOrDefault("title") ?? string.Empty;
        var text = tokens.GetValueOrDefault("text") ?? string.Empty;
        return
            $"""
                    <aside class="zest-widget-callout" role="note">
                      <strong class="zest-widget-callout-title">{title}</strong>
                      <p class="zest-widget-callout-text">{text}</p>
                    </aside>

            """;
    }

    private static string? ReadString(string? configJson, string propertyName)
    {
        if (string.IsNullOrWhiteSpace(configJson))
            return null;

        try
        {
            using var doc = JsonDocument.Parse(configJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return null;
            if (!doc.RootElement.TryGetProperty(propertyName, out var prop))
                return null;
            return prop.ValueKind == JsonValueKind.String ? prop.GetString() : prop.GetRawText();
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
