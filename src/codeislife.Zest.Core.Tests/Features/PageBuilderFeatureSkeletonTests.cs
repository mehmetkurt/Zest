using codeislife.Zest.Core.Admin;
using codeislife.Zest.Core.Admin.Help;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Modules.Contents;
using codeislife.Zest.Modules.Forms;
using codeislife.Zest.Modules.Media;
using codeislife.Zest.Modules.PageBuilder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace codeislife.Zest.Core.Tests.Features;

/// <summary>PageBuilder opsiyonel Feature — menü + Contents bağımlılığı + studio hub sürümü.</summary>
public sealed class PageBuilderFeatureSkeletonTests
{
    [Fact]
    public void Manifest_loads_with_contents_dependency_and_admin_menu()
    {
        var feature = new PageBuilderFeature();

        Assert.Equal("Zest.PageBuilder", feature.Manifest.Id);
        Assert.Equal("0.2.0", feature.Manifest.Version);
        Assert.Contains("Zest.Contents", feature.Manifest.Dependencies);
        Assert.Contains(feature.Manifest.AdminMenu, i => i.Id == "pagebuilder.studio");
        Assert.Equal("/admin/page-builder", feature.Manifest.AdminMenu.Single(i => i.Id == "pagebuilder.studio").Href);
    }

    [Fact]
    public void Host_orders_pagebuilder_after_contents()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestFeaturesFromAssemblies(
            typeof(PageBuilderFeature).Assembly,
            typeof(ContentsFeature).Assembly,
            typeof(MediaFeature).Assembly,
            typeof(FormsFeature).Assembly);
        using var provider = services.BuildServiceProvider();
        var registry = provider.GetRequiredService<IZestFeatureRegistry>();

        var ids = registry.Features.Select(f => f.Manifest.Id).ToArray();
        var contentsIdx = Array.IndexOf(ids, "Zest.Contents");
        var pageBuilderIdx = Array.IndexOf(ids, "Zest.PageBuilder");

        Assert.True(contentsIdx >= 0);
        Assert.True(pageBuilderIdx > contentsIdx);
        Assert.NotNull(registry.GetFeature("Zest.PageBuilder"));
    }

    [Fact]
    public async Task Activate_registers_marker_without_breaking_contents()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestFeaturesFromAssemblies(
            typeof(ContentsFeature).Assembly,
            typeof(PageBuilderFeature).Assembly);
        services.AddZestAdminMenu();
        await using var provider = services.BuildServiceProvider();

        var lifecycle = provider.GetServices<IHostedService>()
            .OfType<ZestFeatureLifecycleHostedService>()
            .Single();
        await lifecycle.StartAsync(CancellationToken.None);

        var registry = provider.GetRequiredService<IZestFeatureRegistry>();
        Assert.NotNull(registry.GetFeature("Zest.Contents"));
        Assert.NotNull(registry.GetFeature("Zest.PageBuilder"));

        var marker = provider.GetRequiredService<IPageBuilderFeatureMarker>();
        Assert.True(marker.IsActive);

        var menu = provider.GetRequiredService<IZestAdminMenuRegistry>();
        Assert.Contains(menu.GetItems(), i => i.Id == "pagebuilder.studio");
    }

    [Fact]
    public void Admin_menu_registry_includes_pagebuilder_with_modules()
    {
        var services = new ServiceCollection();
        services.AddZestFeaturesFromAssemblies(
            typeof(ContentsFeature).Assembly,
            typeof(MediaFeature).Assembly,
            typeof(FormsFeature).Assembly,
            typeof(PageBuilderFeature).Assembly);
        services.AddZestAdminMenu();
        using var provider = services.BuildServiceProvider();
        provider.GetRequiredService<IZestFeatureRegistry>();

        var items = provider.GetRequiredService<IZestAdminMenuRegistry>().GetItems();
        Assert.Contains(items, i => i.Id == "pagebuilder.studio");
        Assert.Contains(items, i => i.Id == "contents.pages");
    }

    [Fact]
    public void Help_contributor_resolves_page_builder_studio()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestFeaturesFromAssemblies(
            typeof(ContentsFeature).Assembly,
            typeof(PageBuilderFeature).Assembly);
        services.AddZestAdminHelp();
        using var provider = services.BuildServiceProvider();

        var help = provider.GetRequiredService<IZestAdminHelpRegistry>();
        var tr = help.Resolve("page-builder", "tr-TR");
        var en = help.Resolve("page-builder", "en-US");

        Assert.NotNull(tr);
        Assert.Equal("page-builder", tr.PageId);
        Assert.Contains(tr.Sections, s => s.Title.Contains("Save", StringComparison.OrdinalIgnoreCase)
            || s.Title.Contains("Publish", StringComparison.OrdinalIgnoreCase));
        Assert.NotNull(en);
        Assert.Equal("en-US", en.Culture);
    }
}
