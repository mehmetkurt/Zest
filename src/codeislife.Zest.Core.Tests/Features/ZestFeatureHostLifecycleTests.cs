using codeislife.Zest.Core.Features;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace codeislife.Zest.Core.Tests.Features;

public sealed class ZestFeatureHostLifecycleTests
{
    [Fact]
    public void Topological_order_respects_dependencies()
    {
        var host = new ZestFeatureHost();
        host.AddFeature(new FakeFeature("Zest.Forms", dependencies: ["Zest.Contents"]));
        host.AddFeature(new FakeFeature("Zest.Contents"));
        host.AddFeature(new FakeFeature("Zest.Media", dependencies: ["Zest.Contents"]));

        var ids = host.Features.Select(f => f.Manifest.Id).ToArray();

        Assert.Equal("Zest.Contents", ids[0]);
        Assert.Contains("Zest.Media", ids[1..]);
        Assert.Contains("Zest.Forms", ids[1..]);
        Assert.Equal(3, ids.Length);
    }

    [Fact]
    public void Circular_dependency_throws()
    {
        var host = new ZestFeatureHost();
        host.AddFeature(new FakeFeature("A", dependencies: ["B"]));
        host.AddFeature(new FakeFeature("B", dependencies: ["A"]));

        Assert.Throws<InvalidOperationException>(() => _ = host.Features);
    }

    [Fact]
    public async Task Install_Activate_Deactivate_updates_state()
    {
        var featureHost = new ZestFeatureHost();
        var feature = new FakeFeature("Zest.Contents");
        featureHost.AddFeature(feature);

        var services = new ServiceCollection();
        services.AddLogging();
        featureHost.ConfigureServices(services);
        await using var provider = services.BuildServiceProvider();

        var lifecycle = provider.GetServices<IHostedService>()
            .OfType<ZestFeatureLifecycleHostedService>()
            .Single();

        await lifecycle.StartAsync(CancellationToken.None);

        Assert.Equal(ZestFeatureState.Activated, featureHost.GetState("Zest.Contents"));
        Assert.Equal(1, feature.ActivateCalls);
        Assert.Equal(1, feature.InstallCalls);

        await lifecycle.StopAsync(CancellationToken.None);

        Assert.Equal(ZestFeatureState.Retired, featureHost.GetState("Zest.Contents"));
        Assert.Equal(1, feature.DeactivateCalls);
        Assert.False(featureHost.IsLive("Zest.Contents"));
    }

    [Fact]
    public async Task BeginDrain_marks_activated_as_draining()
    {
        var featureHost = new ZestFeatureHost();
        featureHost.AddFeature(new FakeFeature("Zest.Contents"));

        var services = new ServiceCollection();
        services.AddLogging();
        featureHost.ConfigureServices(services);
        await using var provider = services.BuildServiceProvider();

        var lifecycle = provider.GetServices<IHostedService>()
            .OfType<ZestFeatureLifecycleHostedService>()
            .Single();

        await lifecycle.StartAsync(CancellationToken.None);
        await featureHost.BeginDrainAllAsync(CancellationToken.None);

        Assert.Equal(ZestFeatureState.Draining, featureHost.GetState("Zest.Contents"));
        Assert.True(featureHost.IsLive("Zest.Contents"));
        Assert.False(featureHost.IsActivated("Zest.Contents"));
    }

    [Fact]
    public void Discovery_finds_concrete_features()
    {
        var types = ZestFeatureDiscovery.DiscoverFeatureTypes(typeof(DiscoverableFeature).Assembly);
        Assert.Contains(types, t => t == typeof(DiscoverableFeature));
    }

    private sealed class DiscoverableFeature : IZestFeature
    {
        public ZestModuleManifest Manifest { get; } = new()
        {
            Id = "Zest.Discoverable",
            Name = "Discoverable",
            Version = "0.0.1"
        };

        public void ConfigureServices(IServiceCollection services) { }

        public Task InstallAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task ActivateAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task DeactivateAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task UninstallAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private sealed class FakeFeature : IZestFeature
    {
        public FakeFeature(string id, IReadOnlyList<string>? dependencies = null)
        {
            Manifest = new ZestModuleManifest
            {
                Id = id,
                Name = id,
                Version = "0.1.0",
                Dependencies = dependencies ?? []
            };
        }

        public ZestModuleManifest Manifest { get; }
        public int InstallCalls { get; private set; }
        public int ActivateCalls { get; private set; }
        public int DeactivateCalls { get; private set; }

        public void ConfigureServices(IServiceCollection services) { }

        public Task InstallAsync(CancellationToken cancellationToken = default)
        {
            InstallCalls++;
            return Task.CompletedTask;
        }

        public Task ActivateAsync(CancellationToken cancellationToken = default)
        {
            ActivateCalls++;
            return Task.CompletedTask;
        }

        public Task DeactivateAsync(CancellationToken cancellationToken = default)
        {
            DeactivateCalls++;
            return Task.CompletedTask;
        }

        public Task UninstallAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    }
}
