using System.Net;
using System.Text;
using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.Widgets;
using codeislife.Zest.Infrastructure.Widgets;

namespace codeislife.Zest.Infrastructure.Contents;

/// <summary>
/// Live canvas HTML — Row/Cell shell + <see cref="IWidgetStrategyRegistry"/> ile widget içi.
/// Builtin heading/text/image + paket strategies; marketplace yok.
/// Satır stil token’ları Studio board ile hizalı (gap/padding/align/background/visibility).
/// </summary>
public sealed class BuiltinCanvasHtmlRenderer(IWidgetStrategyRegistry strategies) : ICanvasHtmlRenderer
{
    private static readonly IReadOnlyDictionary<string, string> PaddingTokens =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["none"] = "0",
            ["sm"] = "0.75rem",
            ["md"] = "1.5rem",
            ["lg"] = "2.5rem"
        };

    private static readonly IReadOnlyDictionary<string, string> GapTokens =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["none"] = "0",
            ["sm"] = "0.5rem",
            ["md"] = "1rem",
            ["lg"] = "1.75rem"
        };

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

    private void AppendRow(StringBuilder sb, CanvasRow row)
    {
        sb.Append("  <div class=\"zest-row\"");
        AppendAttr(sb, "data-row-id", row.Id);
        AppendRowStructureAttrs(sb, row);
        sb.Append(BuildRowStyleAttr(row));
        sb.Append(">\n");

        foreach (var cell in row.Cells)
            AppendCell(sb, cell, parentWidgetType: null);

        sb.Append("  </div>\n");
    }

    private void AppendNestedRow(StringBuilder sb, CanvasRow row, string? parentWidgetType)
    {
        sb.Append("  <div class=\"zest-row\"");
        AppendAttr(sb, "data-row-id", row.Id);
        AppendRowStructureAttrs(sb, row);
        sb.Append(BuildRowStyleAttr(row));
        sb.Append(">\n");

        foreach (var cell in row.Cells)
            AppendCell(sb, cell, parentWidgetType);

        sb.Append("  </div>\n");
    }

    private void AppendCell(StringBuilder sb, CanvasCell cell, string? parentWidgetType)
    {
        var span = cell.Span <= 0 ? 12 : Math.Clamp(cell.Span, 1, 12);
        sb.Append("    <div class=\"zest-cell\" data-cell-id=\"")
            .Append(WidgetConfigJson.Encode(cell.Id))
            .Append("\" data-span=\"")
            .Append(span)
            .Append("\" style=\"--zest-span:")
            .Append(span);
        AppendCellAlignStyle(sb, cell.Align);
        sb.Append("\"");
        if (!string.IsNullOrWhiteSpace(cell.Align))
        {
            sb.Append(" data-cell-align=\"")
                .Append(WidgetConfigJson.Encode(cell.Align.Trim()))
                .Append('"');
        }

        sb.Append(">\n");

        foreach (var widget in cell.Widgets)
            AppendWidget(sb, widget, parentWidgetType);

        sb.Append("    </div>\n");
    }

    private void AppendWidget(StringBuilder sb, CanvasWidget widget, string? parentWidgetType)
    {
        sb.Append("      <div class=\"zest-widget\" data-widget-id=\"")
            .Append(WidgetConfigJson.Encode(widget.Id))
            .Append("\" data-widget-type=\"")
            .Append(WidgetConfigJson.Encode(widget.Type))
            .Append("\">\n");

        sb.Append(RenderWidgetInner(widget, parentWidgetType));

        if (widget.NestedRows is { Count: > 0 })
        {
            sb.Append("        <div class=\"zest-nested\">\n");
            foreach (var nested in widget.NestedRows)
                AppendNestedRow(sb, nested, parentWidgetType: widget.Type);
            sb.Append("        </div>\n");
        }

        sb.Append("      </div>\n");
    }

    private string RenderWidgetInner(CanvasWidget widget, string? parentWidgetType)
    {
        var type = widget.Type?.Trim() ?? string.Empty;
        var strategy = string.IsNullOrEmpty(type) ? null : strategies.GetStrategy(type);
        if (strategy is null)
        {
            return
                $"        <p class=\"zest-widget-unknown\" data-unknown-type=\"{WidgetConfigJson.Encode(type)}\">Desteklenmeyen widget.</p>\n";
        }

        if (!ZestWidgetPlacement.AllowsArea(strategy.Manifest, ZestWidgetPlacement.AreaContent))
        {
            return
                $"        <p class=\"zest-widget-placement\" data-placement=\"area\">Canvas content area’da yasak: {WidgetConfigJson.Encode(type)}</p>\n";
        }

        if (!ZestWidgetPlacement.AllowsParent(strategy.Manifest, parentWidgetType))
        {
            var parentLabel = string.IsNullOrWhiteSpace(parentWidgetType) ? ZestWidgetPlacement.CellRoot : parentWidgetType;
            return
                $"        <p class=\"zest-widget-placement\" data-placement=\"parent\">Parent kısıtı ({WidgetConfigJson.Encode(parentLabel)}): {WidgetConfigJson.Encode(type)}</p>\n";
        }

        return strategy.RenderHtml(widget.ConfigJson);
    }

    private static void AppendRowStructureAttrs(StringBuilder sb, CanvasRow row)
    {
        if (!string.IsNullOrWhiteSpace(row.Gap))
            AppendAttr(sb, "data-row-gap", row.Gap.Trim());
        if (!string.IsNullOrWhiteSpace(row.Padding))
            AppendAttr(sb, "data-row-padding", row.Padding.Trim());
        if (!string.IsNullOrWhiteSpace(row.Align))
            AppendAttr(sb, "data-row-align", row.Align.Trim());
        if (!string.IsNullOrWhiteSpace(row.Visibility))
            AppendAttr(sb, "data-row-visibility", row.Visibility.Trim());
    }

    private static void AppendAttr(StringBuilder sb, string name, string value)
    {
        sb.Append(' ')
            .Append(name)
            .Append("=\"")
            .Append(WidgetConfigJson.Encode(value))
            .Append('"');
    }

    private static string BuildRowStyleAttr(CanvasRow row)
    {
        var parts = new List<string>(4);
        var bg = SanitizeCssValue(row.Background);
        if (bg is not null)
            parts.Add("background:" + bg);

        if (TryResolveToken(PaddingTokens, row.Padding, out var pad))
            parts.Add("padding-block:" + pad);

        if (TryResolveToken(GapTokens, row.Gap, out var gap))
            parts.Add("gap:" + gap);

        var align = row.Align?.Trim();
        if (string.Equals(align, "center", StringComparison.OrdinalIgnoreCase))
            parts.Add("justify-content:center;text-align:center");
        else if (string.Equals(align, "right", StringComparison.OrdinalIgnoreCase))
            parts.Add("justify-content:flex-end;text-align:right");
        else if (string.Equals(align, "left", StringComparison.OrdinalIgnoreCase))
            parts.Add("justify-content:flex-start;text-align:left");

        if (parts.Count == 0)
            return string.Empty;

        return " style=\"" + WebUtility.HtmlEncode(string.Join(';', parts)) + "\"";
    }

    private static void AppendCellAlignStyle(StringBuilder sb, string? align)
    {
        var a = align?.Trim();
        if (string.Equals(a, "center", StringComparison.OrdinalIgnoreCase))
            sb.Append(";text-align:center");
        else if (string.Equals(a, "right", StringComparison.OrdinalIgnoreCase))
            sb.Append(";text-align:right");
        else if (string.Equals(a, "left", StringComparison.OrdinalIgnoreCase))
            sb.Append(";text-align:left");
    }

    private static bool TryResolveToken(
        IReadOnlyDictionary<string, string> map,
        string? raw,
        out string value)
    {
        value = string.Empty;
        if (string.IsNullOrWhiteSpace(raw))
            return false;
        if (!map.TryGetValue(raw.Trim(), out var resolved))
            return false;
        value = resolved;
        return true;
    }

    private static string? SanitizeCssValue(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return null;
        var t = raw.Trim();
        if (t.Contains(';', StringComparison.Ordinal)
            || t.Contains('{', StringComparison.Ordinal)
            || t.Contains('}', StringComparison.Ordinal)
            || t.Contains('<', StringComparison.Ordinal)
            || t.Contains('"', StringComparison.Ordinal))
            return null;
        return t;
    }
}
