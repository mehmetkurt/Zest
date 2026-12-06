using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Domain.Themes;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Infrastructure.Themes;
using codeislife.Zest.Theme.Default;
using codeislife.Zest.Modules.Contents;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Themes;

public sealed class PaneRegionAssignmentTests
{
    [Fact]
    public async Task Assign_sidebar_widget_renders_on_public_live_page()
    {
        await using var provider = BuildProvider();
        var store = provider.GetRequiredService<IPaneRegionAssignmentStore>();
        var drafts = provider.GetRequiredService<IPageDraftEditor>();
        var publisher = provider.GetRequiredService<IPagePublisher>();
        var theme = provider.GetRequiredService<IZestTheme>();
        var renderer = provider.GetRequiredService<IPublicLivePageRenderer>();

        await store.AssignAsync(new PaneAssignmentInput
        {
            ZoneId = "Sidebar",
            WidgetType = "text",
            ConfigJson = "{\"text\":\"Assigned Sidebar\"}",
            SortOrder = 0
        });

        var created = await drafts.CreateAsync("Pane Page", "pane-page");
        await drafts.SaveDraftAsync(
            created.Id,
            "Pane Page",
            "pane-page",
            [
                new CanvasRow
                {
                    Cells =
                    [
                        new CanvasCell
                        {
                            Widgets = [new CanvasWidget { Type = "heading", ConfigJson = "{\"text\":\"Canvas Body\"}" }]
                        }
                    ]
                }
            ]);
        await publisher.PublishAsync(created.Id);

        var live = await publisher.GetLiveBySlugAsync("pane-page");
        Assert.NotNull(live);

        var html = await renderer.RenderAsync(live!, theme);

        Assert.Contains("data-zone-id=\"Sidebar\"", html, StringComparison.Ordinal);
        Assert.Contains("data-pane-id=\"Sidebar\"", html, StringComparison.Ordinal);
        Assert.Contains("data-pane-assigned=\"true\"", html, StringComparison.Ordinal);
        Assert.Contains("Assigned Sidebar", html, StringComparison.Ordinal);
        Assert.Contains(">Canvas Body</h1>", html, StringComparison.Ordinal);
        Assert.Contains("data-zone-id=\"Content\"", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Assign_rejects_content_zone()
    {
        await using var provider = BuildProvider();
        var store = provider.GetRequiredService<IPaneRegionAssignmentStore>();

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            store.AssignAsync(new PaneAssignmentInput
            {
                ZoneId = "Content",
                WidgetType = "heading",
                ConfigJson = "{\"text\":\"Nope\"}"
            }));

        Assert.Contains("Content zone", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Assign_rejects_unknown_widget_type()
    {
        await using var provider = BuildProvider();
        var store = provider.GetRequiredService<IPaneRegionAssignmentStore>();

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            store.AssignAsync(new PaneAssignmentInput
            {
                ZoneId = "Footer",
                WidgetType = "marketplace-widget"
            }));

        Assert.Contains("kayıtlı değil", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Header_assignment_overrides_stub_chrome()
    {
        await using var provider = BuildProvider();
        var store = provider.GetRequiredService<IPaneRegionAssignmentStore>();
        var theme = provider.GetRequiredService<IZestTheme>();

        await store.AssignAsync(new PaneAssignmentInput
        {
            ZoneId = "Header",
            WidgetType = "heading",
            ConfigJson = "{\"text\":\"Assigned Header\"}"
        });

        var assigned = await store.RenderAssignedZonesAsync(theme);
        var zones = DefaultThemeZoneContent.Build(theme, assignedZoneHtml: assigned);

        Assert.Contains("Assigned Header", zones["Header"], StringComparison.Ordinal);
        Assert.DoesNotContain("zest-brand", zones["Header"], StringComparison.Ordinal);
        Assert.Contains("pane stub", zones["Sidebar"], StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Default_theme_includes_sidebar_pane()
    {
        var theme = new DefaultZestTheme();

        Assert.Equal("0.3.0", theme.Manifest.Version);
        Assert.Contains(theme.Manifest.Zones, z =>
            z.Id == "Sidebar" && z.Role == ZestThemeZoneRole.Pane);
        Assert.Equal(["Header", "Content", "Sidebar", "Footer"], theme.Manifest.ZoneIds);
    }

    [Fact]
    public async Task In_memory_repository_roundtrips()
    {
        var repo = new InMemoryPaneAssignmentRepository();
        var created = PaneAssignment.Create("Sidebar", "text", "{\"text\":\"x\"}", sortOrder: 2);
        await repo.AddAsync(created);

        var listed = await repo.ListByZoneAsync("Sidebar");
        Assert.Single(listed);
        Assert.Equal(created.Id, listed[0].Id);

        await repo.DeleteAsync(created.Id);
        Assert.Empty(await repo.ListAsync());
    }

    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddZestThemes();
        new ContentsFeature().ConfigureServices(services);
        return services.BuildServiceProvider();
    }
}
