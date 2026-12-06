using codeislife.Zest.Core.Studio;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Widgets;
using Xunit;

namespace codeislife.Zest.Core.Tests.Studio;

public sealed class StudioAreaBridgeTests
{
    private static ZestThemeManifest SampleTheme() => new()
    {
        Id = "Zest.Theme.Test",
        Name = "Test",
        Version = "0.1.0",
        Zones =
        [
            new ZestThemeZone { Id = "Header", DisplayName = "Header", Role = ZestThemeZoneRole.Header },
            new ZestThemeZone { Id = "Content", DisplayName = "Content", Role = ZestThemeZoneRole.Content },
            new ZestThemeZone { Id = "Sidebar", DisplayName = "Sidebar", Role = ZestThemeZoneRole.Pane },
            new ZestThemeZone { Id = "Footer", DisplayName = "Footer", Role = ZestThemeZoneRole.Footer }
        ]
    };

    [Fact]
    public void RoleForLayoutArea_maps_placement_strings()
    {
        Assert.Equal(ZestThemeZoneRole.Header, StudioAreaBridge.RoleForLayoutArea("header"));
        Assert.Equal(ZestThemeZoneRole.Pane, StudioAreaBridge.RoleForLayoutArea("pane"));
        Assert.Null(StudioAreaBridge.RoleForLayoutArea("unknown"));
    }

    [Fact]
    public void MapPaneChildren_filters_by_layout_area_zone_role()
    {
        var theme = SampleTheme();
        var assignments = new List<PaneAssignmentDocument>
        {
            new()
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                ZoneId = "Sidebar",
                WidgetType = "text",
                SortOrder = 0,
                CreatedAtUtc = DateTimeOffset.UtcNow,
                UpdatedAtUtc = DateTimeOffset.UtcNow
            },
            new()
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                ZoneId = "Header",
                WidgetType = "heading",
                SortOrder = 0,
                CreatedAtUtc = DateTimeOffset.UtcNow,
                UpdatedAtUtc = DateTimeOffset.UtcNow
            }
        };

        var paneKids = StudioAreaBridge.MapPaneChildren(
            theme,
            ZestWidgetPlacement.AreaPane,
            assignments);
        Assert.Single(paneKids);
        Assert.Equal("text", paneKids[0].Type);
        Assert.Equal(StudioElementKind.Widget, paneKids[0].Kind);

        var headerKids = StudioAreaBridge.MapPaneChildren(
            theme,
            ZestWidgetPlacement.AreaHeader,
            assignments);
        Assert.Single(headerKids);
        Assert.Equal("heading", headerKids[0].Type);

        var contentKids = StudioAreaBridge.MapPaneChildren(
            theme,
            ZestWidgetPlacement.AreaContent,
            assignments);
        Assert.Empty(contentKids);
    }
}
