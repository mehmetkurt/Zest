using codeislife.Zest.Core.ControlPlane;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Updates;
using codeislife.Zest.Core.Widgets;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.ControlPlane;

public sealed class ZestReleaseManifestTests
{
    [Fact]
    public void Parser_reads_modules_widgets_and_checksum()
    {
        var json = """
            {
              "releaseId": "1.5.0",
              "hostVersion": "1.0.0",
              "contractsVersion": "1.1.0",
              "requiredSchemaVersion": "20261206-expand",
              "modules": [
                {
                  "id": "Zest.Contents",
                  "version": "0.5.0",
                  "entryAssembly": "codeislife.Zest.Modules.Contents.dll",
                  "dependencies": ["Zest.Media"]
                },
                {
                  "id": "Zest.Media",
                  "version": "0.6.0",
                  "dependencies": []
                }
              ],
              "widgets": [
                { "id": "callout", "version": "0.2.0" }
              ]
            }
            """;

        var manifest = ZestReleaseManifestParser.Parse(json);
        Assert.Equal("1.5.0", manifest.ReleaseId);
        Assert.Equal("1.0.0", manifest.HostVersion);
        Assert.Equal(2, manifest.Modules.Count);
        Assert.Single(manifest.Widgets);
        Assert.Contains("Zest.Media", manifest.Modules[0].Dependencies);

        var checksum = ZestReleaseManifestParser.ComputeContentChecksum(manifest);
        Assert.False(string.IsNullOrWhiteSpace(checksum));
        Assert.True(ZestReleaseManifestParser.ChecksumMatches(manifest));

        var withChecksum = ZestReleaseManifestParser.Parse(
            json.Replace(
                "\"widgets\":",
                $"\"checksum\": \"{checksum}\",\n              \"widgets\":",
                StringComparison.Ordinal));
        Assert.True(ZestReleaseManifestParser.ChecksumMatches(withChecksum));
    }

    [Fact]
    public async Task Preflight_passes_when_pins_match_catalog()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IZestFeatureRegistry>(new FakeFeatureRegistry(
        [
            new FakeFeature("Zest.Contents", "0.5.0"),
            new FakeFeature("Zest.Media", "0.6.0")
        ]));
        services.AddSingleton<IWidgetStrategyRegistry>(new FakeWidgetRegistry(
        [
            new FakeWidgetStrategy("callout", "0.2.0")
        ]));
        services.AddZestPackageControlPlane();
        await using var sp = services.BuildServiceProvider();

        var manifest = new ZestReleaseManifest
        {
            ReleaseId = "1.5.0",
            HostVersion = "1.0.0",
            Modules =
            [
                new ZestReleasePackagePin
                {
                    Id = "Zest.Contents",
                    Version = "0.5.0",
                    Dependencies = ["Zest.Media"]
                },
                new ZestReleasePackagePin { Id = "Zest.Media", Version = "0.6.0" }
            ],
            Widgets =
            [
                new ZestReleasePackagePin { Id = "callout", Version = "0.2.0" }
            ]
        };
        manifest = new ZestReleaseManifest
        {
            ReleaseId = manifest.ReleaseId,
            HostVersion = manifest.HostVersion,
            ContractsVersion = manifest.ContractsVersion,
            Modules = manifest.Modules,
            Widgets = manifest.Widgets,
            Checksum = ZestReleaseManifestParser.ComputeContentChecksum(manifest)
        };

        var preflight = sp.GetRequiredService<IZestReleasePreflight>();
        var result = await preflight.RunAsync(manifest);

        Assert.True(result.Passed, string.Join("; ", result.Messages));
        Assert.Contains(result.Messages, m => m.Contains("Pin OK", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Preflight_fails_on_version_mismatch_and_cycle()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IZestFeatureRegistry>(new FakeFeatureRegistry(
        [
            new FakeFeature("A", "1.0.0"),
            new FakeFeature("B", "1.0.0")
        ]));
        services.AddZestPackageControlPlane();
        await using var sp = services.BuildServiceProvider();

        var mismatch = new ZestReleaseManifest
        {
            ReleaseId = "x",
            HostVersion = "1.0.0",
            Modules =
            [
                new ZestReleasePackagePin { Id = "A", Version = "9.9.9" }
            ]
        };
        var mismatchResult = await sp.GetRequiredService<IZestReleasePreflight>().RunAsync(mismatch);
        Assert.False(mismatchResult.Passed);

        var cycle = new ZestReleaseManifest
        {
            ReleaseId = "y",
            HostVersion = "1.0.0",
            Modules =
            [
                new ZestReleasePackagePin { Id = "A", Version = "1.0.0", Dependencies = ["B"] },
                new ZestReleasePackagePin { Id = "B", Version = "1.0.0", Dependencies = ["A"] }
            ]
        };
        var cycleResult = await sp.GetRequiredService<IZestReleasePreflight>().RunAsync(cycle);
        Assert.False(cycleResult.Passed);
        Assert.Contains(cycleResult.Messages, m => m.Contains("Circular", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Preflight_enforces_requiredSchemaVersion_against_ledger()
    {
        var services = new ServiceCollection();
        services.AddZestPackageControlPlane();
        services.AddSingleton<IMigrationLedger>(new FakeLedger(["20261206-expand"]));
        await using var sp = services.BuildServiceProvider();

        var okManifest = new ZestReleaseManifest
        {
            ReleaseId = "r1",
            HostVersion = "1.0.0",
            RequiredSchemaVersion = "20261206-expand"
        };
        var ok = await sp.GetRequiredService<IZestReleasePreflight>().RunAsync(okManifest);
        Assert.True(ok.Passed, string.Join("; ", ok.Messages));

        var badManifest = new ZestReleaseManifest
        {
            ReleaseId = "r2",
            HostVersion = "1.0.0",
            RequiredSchemaVersion = "missing-schema"
        };
        var bad = await sp.GetRequiredService<IZestReleasePreflight>().RunAsync(badManifest);
        Assert.False(bad.Passed);
        Assert.Contains(bad.Messages, m => m.Contains("requiredSchemaVersion", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Preflight_fails_when_schema_required_but_ledger_missing()
    {
        var services = new ServiceCollection();
        services.AddZestPackageControlPlane();
        await using var sp = services.BuildServiceProvider();

        var manifest = new ZestReleaseManifest
        {
            ReleaseId = "r3",
            HostVersion = "1.0.0",
            RequiredSchemaVersion = "20261206-expand"
        };
        var result = await sp.GetRequiredService<IZestReleasePreflight>().RunAsync(manifest);
        Assert.False(result.Passed);
        Assert.Contains(result.Messages, m => m.Contains("IMigrationLedger", StringComparison.Ordinal));
    }

    private sealed class FakeLedger(IReadOnlyList<string> ids) : IMigrationLedger
    {
        public Task<IReadOnlyList<MigrationLedgerEntry>> ListAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<MigrationLedgerEntry>>(
                ids.Select(id => new MigrationLedgerEntry(id, id, DateTimeOffset.UtcNow)).ToArray());

        public Task<bool> HasAsync(string id, CancellationToken cancellationToken = default) =>
            Task.FromResult(ids.Contains(id, StringComparer.OrdinalIgnoreCase));

        public Task RecordAsync(string id, string version, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task RemoveAsync(string id, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }

    private sealed class FakeFeatureRegistry(IReadOnlyList<IZestFeature> features) : IZestFeatureRegistry
    {
        public IReadOnlyList<IZestFeature> Features { get; } = features;
        public IZestFeature? GetFeature(string featureId) =>
            Features.FirstOrDefault(f =>
                string.Equals(f.Manifest.Id, featureId, StringComparison.OrdinalIgnoreCase));
        public ZestFeatureState GetState(string featureId) => ZestFeatureState.Activated;
        public bool IsActivated(string featureId) => true;
        public bool IsLive(string featureId) => true;
    }

    private sealed class FakeFeature(string id, string version) : IZestFeature
    {
        public ZestModuleManifest Manifest { get; } = new()
        {
            Id = id,
            Name = id,
            Version = version
        };

        public void ConfigureServices(IServiceCollection services) { }
        public Task InstallAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task ActivateAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task DeactivateAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
        public Task UninstallAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
    }

    private sealed class FakeWidgetRegistry(IReadOnlyList<IWidgetRenderingStrategy> strategies) : IWidgetStrategyRegistry
    {
        public IReadOnlyList<IWidgetRenderingStrategy> Strategies { get; } = strategies;
        public IReadOnlyList<string> Types => Strategies.Select(s => s.WidgetType).ToArray();
        public IWidgetRenderingStrategy? GetStrategy(string widgetType) =>
            Strategies.FirstOrDefault(s =>
                string.Equals(s.WidgetType, widgetType, StringComparison.OrdinalIgnoreCase));
    }

    private sealed class FakeWidgetStrategy(string id, string version) : IWidgetRenderingStrategy
    {
        public ZestWidgetManifest Manifest { get; } = new()
        {
            Id = id,
            Version = version,
            Label = id
        };

        public string WidgetType => id;
        public string RenderHtml(string? configJson) => string.Empty;
    }
}
