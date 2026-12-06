using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Studio;
using codeislife.Zest.Modules.Contents;
using codeislife.Zest.Modules.Studio;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace codeislife.Zest.Core.Tests.Studio;

/// <summary>B1 — Feature’siz / deaktif → fallback; aktif → Studio mount.</summary>
public sealed class ZestStudioAvailabilityTests
{
    [Fact]
    public void Feature_absent_host_returns_fallback_mount()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestFeaturesFromAssemblies(typeof(ContentsFeature).Assembly);
        using var provider = services.BuildServiceProvider();
        var registry = provider.GetRequiredService<IZestFeatureRegistry>();

        Assert.Null(registry.GetFeature(ZestStudioAvailability.FeatureId));
        Assert.False(ZestStudioAvailability.IsMountEnabled(registry));
        Assert.Throws<KeyNotFoundException>(() =>
            registry.IsActivated(ZestStudioAvailability.FeatureId));
    }

    [Fact]
    public async Task Feature_present_and_activated_enables_studio_mount()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestFeaturesFromAssemblies(
            typeof(ContentsFeature).Assembly,
            typeof(StudioFeature).Assembly);
        await using var provider = services.BuildServiceProvider();

        var lifecycle = provider.GetServices<IHostedService>()
            .OfType<ZestFeatureLifecycleHostedService>()
            .Single();
        await lifecycle.StartAsync(CancellationToken.None);

        var registry = provider.GetRequiredService<IZestFeatureRegistry>();
        Assert.True(ZestStudioAvailability.IsMountEnabled(registry));
        Assert.True(provider.GetRequiredService<IZestStudioFeatureMarker>().IsActive);
    }

    [Fact]
    public async Task Feature_deactivated_forces_fallback_mount()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestFeaturesFromAssemblies(
            typeof(ContentsFeature).Assembly,
            typeof(StudioFeature).Assembly);
        await using var provider = services.BuildServiceProvider();

        var lifecycle = provider.GetServices<IHostedService>()
            .OfType<ZestFeatureLifecycleHostedService>()
            .Single();
        await lifecycle.StartAsync(CancellationToken.None);

        var registry = provider.GetRequiredService<IZestFeatureRegistry>();
        Assert.True(ZestStudioAvailability.IsMountEnabled(registry));

        await lifecycle.StopAsync(CancellationToken.None);

        Assert.False(ZestStudioAvailability.IsMountEnabled(registry));
        // CP5: StopAsync = Drain → Deactivate → Retire
        Assert.Equal(ZestFeatureState.Retired, registry.GetState(ZestStudioAvailability.FeatureId));
    }

    [Fact]
    public void Data_studio_attribute_values_match_contract()
    {
        // Razor: data-studio="@(studioActive ? "1" : "0")" — FE dataset.studio === "1"
        Assert.Equal("1", StudioMountAttribute(true));
        Assert.Equal("0", StudioMountAttribute(false));
    }

    private static string StudioMountAttribute(bool studioActive) =>
        studioActive ? "1" : "0";
}
