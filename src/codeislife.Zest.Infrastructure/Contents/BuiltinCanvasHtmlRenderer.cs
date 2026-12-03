using System.Text;
using System.Text.Json;
using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;

namespace codeislife.Zest.Infrastructure.Contents;

/// <summary>
/// Builtin widget HTML — heading / text / image (marketplace yok).
/// </summary>
public sealed class BuiltinCanvasHtmlRenderer : ICanvasHtmlRenderer
{
    public string RenderBody(IReadOnlyList<CanvasRow> liveRows)
    {
        ArgumentNullException.ThrowIfNull(liveRows);

        var sb = new StringBuilder(512);
        sb.Append("<div class=\"zest-canvas\" data-canvas=\"live\">\n");
        foreach (var row in liveRows)
            AppendRow(sb, row);
        sb.Append("</div>\n");
        return sb.ToString();
    }

    private static void AppendRow(StringBuilder sb, CanvasRow row)
    {
        sb.Append("  <div class=\"zest-row\" data-row-id=\"")
            .Append(Encode(row.Id))
            .Append("\">\n");

        foreach (var cell in row.Cells)
        {
            var span = cell.Span <= 0 ? 12 : Math.Clamp(cell.Span, 1, 12);
            sb.Append("    <div class=\"zest-cell\" data-cell-id=\"")
                .Append(Encode(cell.Id))
                .Append("\" data-span=\"")
                .Append(span)
                .Append("\" style=\"--zest-span:")
                .Append(span)
                .Append("\">\n");

            foreach (var widget in cell.Widgets)
                AppendWidget(sb, widget);

            sb.Append("    </div>\n");
        }

        sb.Append("  </div>\n");
    }

    private static void AppendWidget(StringBuilder sb, CanvasWidget widget)
    {
        sb.Append("      <div class=\"zest-widget\" data-widget-id=\"")
            .Append(Encode(widget.Id))
            .Append("\" data-widget-type=\"")
            .Append(Encode(widget.Type))
            .Append("\">\n");

        sb.Append(RenderWidgetInner(widget));

        if (widget.NestedRows is { Count: > 0 })
        {
            sb.Append("        <div class=\"zest-nested\">\n");
            foreach (var nested in widget.NestedRows)
                AppendRow(sb, nested);
            sb.Append("        </div>\n");
        }

        sb.Append("      </div>\n");
    }

    private static string RenderWidgetInner(CanvasWidget widget)
    {
        var type = widget.Type?.Trim() ?? string.Empty;
        return type.ToLowerInvariant() switch
        {
            "heading" => RenderHeading(widget.ConfigJson),
            "text" => RenderText(widget.ConfigJson),
            "image" => RenderImage(widget.ConfigJson),
            _ => $"        <p class=\"zest-widget-unknown\" data-unknown-type=\"{Encode(type)}\">Desteklenmeyen widget.</p>\n"
        };
    }

    private static string RenderHeading(string? configJson)
    {
        var text = ReadString(configJson, "text") ?? string.Empty;
        return $"        <h1 class=\"zest-widget-heading\">{Encode(text)}</h1>\n";
    }

    private static string RenderText(string? configJson)
    {
        var text = ReadString(configJson, "text")
                   ?? ReadString(configJson, "v")
                   ?? string.Empty;
        return $"        <p class=\"zest-widget-text\">{Encode(text)}</p>\n";
    }

    private static string RenderImage(string? configJson)
    {
        var src = ReadString(configJson, "src") ?? string.Empty;
        var alt = ReadString(configJson, "alt") ?? string.Empty;
        if (string.IsNullOrWhiteSpace(src))
        {
            return "        <p class=\"zest-widget-image-empty\">Görsel yok</p>\n";
        }

        return $"        <img class=\"zest-widget-image\" src=\"{Encode(src)}\" alt=\"{Encode(alt)}\" loading=\"lazy\" />\n";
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
            return prop.ValueKind switch
            {
                JsonValueKind.String => prop.GetString(),
                JsonValueKind.Number => prop.GetRawText(),
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                _ => null
            };
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Yalnızca HTML-özel karakterler; Türkçe harfler okunur kalsın.</summary>
    private static string Encode(string value) =>
        value
            .Replace("&", "&amp;", StringComparison.Ordinal)
            .Replace("<", "&lt;", StringComparison.Ordinal)
            .Replace(">", "&gt;", StringComparison.Ordinal)
            .Replace("\"", "&quot;", StringComparison.Ordinal)
            .Replace("'", "&#39;", StringComparison.Ordinal);
}
