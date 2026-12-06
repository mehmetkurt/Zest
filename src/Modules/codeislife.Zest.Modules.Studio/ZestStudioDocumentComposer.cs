using System.Text.Json;
using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.Studio;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Modules.Studio;

/// <summary>
/// Draft <see cref="DynamicPageDocument"/> → <see cref="StudioPageDocument"/>.
/// B5: Header/Footer/Pane children ← pane assignment store.
/// </summary>
public sealed class ZestStudioDocumentComposer(
    IPageDraftEditor drafts,
    IWidgetStrategyRegistry widgets,
    IZestStudioFeatureMarker studioMarker,
    IPaneRegionAssignmentStore panes,
    IZestTheme theme) : IZestStudioDocumentComposer
{
    public async Task<StudioPageDocument?> ComposeAsync(
        Guid pageId,
        CancellationToken cancellationToken = default)
    {
        var page = await drafts.GetDraftAsync(pageId, cancellationToken).ConfigureAwait(false);
        if (page is null)
            return null;

        var contentChildren = new List<StudioElementDocument>();
        for (var ri = 0; ri < page.DraftRows.Count; ri++)
        {
            contentChildren.Add(MapRow(page.DraftRows[ri], $"content/rows[{ri}]", ri));
        }

        var contentArea = new StudioElementDocument
        {
            Kind = StudioElementKind.Area,
            Id = "area-content",
            Type = ZestWidgetPlacement.AreaContent,
            Path = "content",
            Label = "İçerik",
            Properties = StudioStructureProperties.ForArea(ZestWidgetPlacement.AreaContent),
            Children = contentChildren
        };

        var assignments = await panes.ListAsync(cancellationToken).ConfigureAwait(false);
        var manifest = theme.Manifest;

        var areas = new List<StudioElementDocument>
        {
            BuildShellArea(
                ZestWidgetPlacement.AreaHeader,
                "area-header",
                "Üst bilgi",
                manifest,
                assignments),
            contentArea,
            BuildShellArea(
                ZestWidgetPlacement.AreaFooter,
                "area-footer",
                "Alt bilgi",
                manifest,
                assignments),
            BuildShellArea(
                ZestWidgetPlacement.AreaPane,
                "area-pane",
                "Bölge (pane)",
                manifest,
                assignments)
        };

        return new StudioPageDocument
        {
            PageId = page.Id,
            Title = page.Title,
            Slug = page.Slug,
            StudioActive = studioMarker.IsActive,
            Areas = areas
        };
    }

    private static StudioElementDocument BuildShellArea(
        string layoutArea,
        string id,
        string label,
        ZestThemeManifest themeManifest,
        IReadOnlyList<PaneAssignmentDocument> assignments)
    {
        var children = StudioAreaBridge.MapPaneChildren(themeManifest, layoutArea, assignments);
        var zones = StudioAreaBridge.ZonesForLayoutArea(themeManifest, layoutArea);
        var props = StudioStructureProperties.ForArea(layoutArea).ToList();
        props.Add(new StudioPropertyFieldDocument
        {
            Key = "zoneCount",
            Label = "Tema zone sayısı",
            Kind = ZestWidgetFieldKind.Number,
            Group = "Pane köprüsü",
            Hint = zones.Count.ToString()
        });
        props.Add(new StudioPropertyFieldDocument
        {
            Key = "assignmentCount",
            Label = "Atama sayısı",
            Kind = ZestWidgetFieldKind.Number,
            Group = "Pane köprüsü",
            Hint = children.Count.ToString()
        });

        return new StudioElementDocument
        {
            Kind = StudioElementKind.Area,
            Id = id,
            Type = layoutArea,
            Path = layoutArea,
            Label = label,
            Properties = props,
            Children = children
        };
    }

    private StudioElementDocument MapRow(CanvasRow row, string path, int index)
    {
        var cells = new List<StudioElementDocument>();
        for (var ci = 0; ci < row.Cells.Count; ci++)
        {
            cells.Add(MapCell(row.Cells[ci], $"{path}/cells[{ci}]", ci));
        }

        return new StudioElementDocument
        {
            Kind = StudioElementKind.Row,
            Id = row.Id,
            Path = path,
            Label = $"Satır {index + 1}",
            Properties = StudioStructureProperties.ForRow(),
            Children = cells
        };
    }

    private StudioElementDocument MapCell(CanvasCell cell, string path, int index)
    {
        var widgetDocs = new List<StudioElementDocument>();
        for (var wi = 0; wi < cell.Widgets.Count; wi++)
        {
            widgetDocs.Add(MapWidget(cell.Widgets[wi], $"{path}/widgets[{wi}]"));
        }

        JsonElement? config = null;
        try
        {
            config = JsonSerializer.SerializeToElement(new { span = cell.Span });
        }
        catch
        {
            // ignore
        }

        return new StudioElementDocument
        {
            Kind = StudioElementKind.Cell,
            Id = cell.Id,
            Path = path,
            Label = $"Hücre {index + 1}",
            Config = config,
            Properties = StudioStructureProperties.ForCell(),
            Children = widgetDocs
        };
    }

    private StudioElementDocument MapWidget(CanvasWidget widget, string path)
    {
        var strategy = widgets.GetStrategy(widget.Type);
        var manifest = strategy?.Manifest;
        var label = manifest?.Label ?? widget.Type;

        JsonElement? config = null;
        if (!string.IsNullOrWhiteSpace(widget.ConfigJson))
        {
            try
            {
                using var doc = JsonDocument.Parse(widget.ConfigJson);
                config = doc.RootElement.Clone();
            }
            catch
            {
                config = null;
            }
        }

        var properties = MapProperties(manifest);
        var placement = manifest is null
            ? null
            : new StudioPlacementDocument
            {
                AllowedParents = manifest.AllowedParents,
                AllowInAreas = manifest.AllowInAreas
            };

        List<StudioElementDocument>? nested = null;
        if (widget.NestedRows is { Count: > 0 })
        {
            nested = [];
            for (var ri = 0; ri < widget.NestedRows.Count; ri++)
            {
                nested.Add(MapRow(widget.NestedRows[ri], $"{path}/nestedRows[{ri}]", ri));
            }
        }

        return new StudioElementDocument
        {
            Kind = StudioElementKind.Widget,
            Id = widget.Id,
            Type = widget.Type,
            Path = path,
            Label = label,
            Config = config,
            Properties = properties,
            Placement = placement,
            Children = nested
        };
    }

    private static IReadOnlyList<StudioPropertyFieldDocument> MapProperties(ZestWidgetManifest? manifest)
    {
        if (manifest?.Fields is not { Count: > 0 })
            return [];

        return manifest.Fields.Select(f => new StudioPropertyFieldDocument
        {
            Key = f.Key,
            Label = f.Label,
            Kind = f.Kind,
            Options = f.Options,
            Group = f.Group,
            ResetLabel = f.ResetLabel,
            Hint = f.Hint,
            Relation = f.Relation
        }).ToList();
    }
}
