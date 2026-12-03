using System.Text.Json;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Widget.Callout;

/// <summary>
/// Örnek widget paketi — <c>callout</c> Public HTML render strategy.
/// </summary>
public sealed class CalloutWidgetStrategy : WidgetRenderingStrategyBase
{
    public override string RenderHtml(string? configJson)
    {
        var title = ReadString(configJson, "title") ?? string.Empty;
        var text = ReadString(configJson, "text") ?? string.Empty;

        return
            $"""
                    <aside class="zest-widget-callout" role="note">
                      <strong class="zest-widget-callout-title">{Encode(title)}</strong>
                      <p class="zest-widget-callout-text">{Encode(text)}</p>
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

    private static string Encode(string value) =>
        value
            .Replace("&", "&amp;", StringComparison.Ordinal)
            .Replace("<", "&lt;", StringComparison.Ordinal)
            .Replace(">", "&gt;", StringComparison.Ordinal)
            .Replace("\"", "&quot;", StringComparison.Ordinal)
            .Replace("'", "&#39;", StringComparison.Ordinal);
}
