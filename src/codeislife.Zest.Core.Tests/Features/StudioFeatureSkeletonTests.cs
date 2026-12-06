using codeislife.Zest.Core.Admin;
using codeislife.Zest.Core.Admin.Help;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Studio;
using codeislife.Zest.Modules.Contents;
using codeislife.Zest.Modules.Studio;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace codeislife.Zest.Core.Tests.Features;

public sealed class StudioFeatureSkeletonTests
{
    [Fact]
    public void Manifest_loads_studio_menu_and_contents_dependency()
    {
        var feature = new StudioFeature();

        Assert.Equal("Zest.Studio", feature.Manifest.Id);
        Assert.Equal("Page Studio", feature.Manifest.Name);
        Assert.Equal("0.2.0", feature.Manifest.Version);
        Assert.Contains("Zest.Contents", feature.Manifest.Dependencies);
        Assert.Contains(feature.Manifest.AdminMenu, i => i.Id == "studio.workspace");
        var menu = feature.Manifest.AdminMenu.Single(i => i.Id == "studio.workspace");
        Assert.Equal("/admin/studio", menu.Href);
        Assert.Equal("Sayfa stüdyosu", menu.Label);
        Assert.Equal(2, feature.Manifest.Assets.Count);
        Assert.Contains(feature.Manifest.Assets, a => a.Path == "admin/css/studio.css");
        Assert.Contains(feature.Manifest.Assets, a => a.Path == "admin/js/studio-shell.js");
    }

    [Fact]
    public void Host_orders_studio_after_contents()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestFeaturesFromAssemblies(
            typeof(StudioFeature).Assembly,
            typeof(ContentsFeature).Assembly);
        using var provider = services.BuildServiceProvider();
        var registry = provider.GetRequiredService<IZestFeatureRegistry>();

        var ids = registry.Features.Select(f => f.Manifest.Id).ToArray();
        Assert.True(Array.IndexOf(ids, "Zest.Studio") > Array.IndexOf(ids, "Zest.Contents"));
    }

    [Fact]
    public async Task Activate_registers_marker_validator_and_menu()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestFeaturesFromAssemblies(
            typeof(ContentsFeature).Assembly,
            typeof(StudioFeature).Assembly);
        services.AddZestAdminMenu();
        services.AddZestAdminHelp();
        await using var provider = services.BuildServiceProvider();

        var lifecycle = provider.GetServices<IHostedService>()
            .OfType<ZestFeatureLifecycleHostedService>()
            .Single();
        await lifecycle.StartAsync(CancellationToken.None);

        var marker = provider.GetRequiredService<IZestStudioFeatureMarker>();
        Assert.True(marker.IsActive);
        Assert.NotNull(provider.GetRequiredService<IStudioPlacementValidator>());
        // Composer needs IWidgetStrategyRegistry + IPageDraftEditor (host wiring); DI type registered:
        Assert.Contains(
            services,
            d => d.ServiceType == typeof(IZestStudioDocumentComposer));

        var items = provider.GetRequiredService<IZestAdminMenuRegistry>().GetItems();
        Assert.Contains(items, i => i.Id == "studio.workspace");

        var help = provider.GetRequiredService<IZestAdminHelpRegistry>();
        Assert.NotNull(help.Resolve("studio", "tr-TR"));
    }
}
