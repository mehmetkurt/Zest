using System.Text;
using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.Widgets;
using codeislife.Zest.Infrastructure.Widgets;

namespace codeislife.Zest.Infrastructure.Contents;

/// <summary>
/// Live canvas HTML — Row/Cell shell + <see cref="IWidgetStrategyRegistry"/> ile widget içi.
/// Builtin heading/text/image + paket strategies; marketplace yok.
/// </summary>
public sealed class BuiltinCanvasHtmlRenderer(IWidgetStrategyRegistry strategies) : ICanvasHtmlRenderer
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

    private void AppendRow(StringBuilder sb, CanvasRow row)
    {
        sb.Append("  <div class=\"zest-row\" data-row-id=\"")
            .Append(WidgetConfigJson.Encode(row.Id))
            .Append("\">\n");

        foreach (var cell in row.Cells)
        {
            var span = cell.Span <= 0 ? 12 : Math.Clamp(cell.Span, 1, 12);
            sb.Append("    <div class=\"zest-cell\" data-cell-id=\"")
                .Append(WidgetConfigJson.Encode(cell.Id))
                .Append("\" data-span=\"")
                .Append(span)
                .Append("\" style=\"--zest-span:")
                .Append(span)
                .Append("\">\n");

            foreach (var widget in cell.Widgets)
                AppendWidget(sb, widget, parentWidgetType: null);

            sb.Append("    </div>\n");
        }

        sb.Append("  </div>\n");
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

    private void AppendNestedRow(StringBuilder sb, CanvasRow row, string? parentWidgetType)
    {
        sb.Append("  <div class=\"zest-row\" data-row-id=\"")
            .Append(WidgetConfigJson.Encode(row.Id))
            .Append("\">\n");

        foreach (var cell in row.Cells)
        {
            var span = cell.Span <= 0 ? 12 : Math.Clamp(cell.Span, 1, 12);
            sb.Append("    <div class=\"zest-cell\" data-cell-id=\"")
                .Append(WidgetConfigJson.Encode(cell.Id))
                .Append("\" data-span=\"")
                .Append(span)
                .Append("\" style=\"--zest-span:")
                .Append(span)
                .Append("\">\n");

            foreach (var widget in cell.Widgets)
                AppendWidget(sb, widget, parentWidgetType);

            sb.Append("    </div>\n");
        }

        sb.Append("  </div>\n");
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
}
