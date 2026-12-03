using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Widgets;
using codeislife.Zest.Widget.Callout;
using codeislife.Zest.Widget.Hero;
using Xunit;

namespace codeislife.Zest.Core.Tests.Widgets;

public sealed class WidgetPlacementTests
{
    [Fact]
    public void Null_constraints_are_unrestricted()
    {
        var manifest = new ZestWidgetManifest
        {
            Id = "x",
            Version = "0.1.0",
            Label = "X"
        };

        Assert.True(ZestWidgetPlacement.AllowsArea(manifest, ZestWidgetPlacement.AreaHeader));
        Assert.True(ZestWidgetPlacement.AllowsParent(manifest, "callout"));
        Assert.True(ZestWidgetPlacement.AllowsParent(manifest, null));
    }

    [Fact]
    public void Empty_allowed_parents_means_cell_root_only()
    {
        var manifest = new ZestWidgetManifest
        {
            Id = "hero",
            Version = "0.1.0",
            Label = "Hero",
            AllowedParents = []
        };

        Assert.True(ZestWidgetPlacement.AllowsParent(manifest, null));
        Assert.False(ZestWidgetPlacement.AllowsParent(manifest, "callout"));
    }

    [Fact]
    public void Allow_in_areas_filters_roles()
    {
        var manifest = new ZestWidgetManifest
        {
            Id = "hero",
            Version = "0.1.0",
            Label = "Hero",
            AllowInAreas = [ZestWidgetPlacement.AreaContent]
        };

        Assert.True(ZestWidgetPlacement.AllowsArea(manifest, ZestThemeZoneRole.Content));
        Assert.False(ZestWidgetPlacement.AllowsArea(manifest, ZestThemeZoneRole.Header));
        Assert.False(ZestWidgetPlacement.AllowsArea(manifest, ZestThemeZoneRole.Footer));
    }

    [Fact]
    public void Hero_manifest_is_content_cell_only()
    {
        var hero = ZestWidgetManifestLoader.LoadFromAssembly(typeof(HeroSlideshowWidgetStrategy).Assembly);
        Assert.NotNull(hero.AllowedParents);
        Assert.Empty(hero.AllowedParents!);
        Assert.Equal(["content"], hero.AllowInAreas);
        Assert.True(ZestWidgetPlacement.AllowsParent(hero, null));
        Assert.False(ZestWidgetPlacement.AllowsParent(hero, "callout"));
        Assert.True(ZestWidgetPlacement.AllowsArea(hero, "content"));
        Assert.False(ZestWidgetPlacement.AllowsArea(hero, "header"));
    }

    [Fact]
    public void Callout_allows_nested_and_footer()
    {
        var callout = ZestWidgetManifestLoader.LoadFromAssembly(typeof(CalloutWidgetStrategy).Assembly);
        Assert.Contains("*", callout.AllowedParents!);
        Assert.True(ZestWidgetPlacement.AllowsParent(callout, "heading"));
        Assert.True(ZestWidgetPlacement.AllowsArea(callout, ZestThemeZoneRole.Footer));
        Assert.True(ZestWidgetPlacement.AllowsArea(callout, ZestThemeZoneRole.Pane));
    }
}
