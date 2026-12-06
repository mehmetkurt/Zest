using codeislife.Zest.Core.ControlPlane;
using codeislife.Zest.Core.Updates;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.ControlPlane;

public sealed class ZestExpandMigrateContractTests
{
    [Fact]
    public async Task Expand_passes_without_contract_flags()
    {
        await using var sp = Build(new ZestExpandMigrateContractOptions());
        var checklist = sp.GetRequiredService<IZestExpandMigrateContractChecklist>();
        var result = await checklist.EvaluateAsync(new ZestReleaseManifest
        {
            ReleaseId = "1.5.0",
            HostVersion = "1.0.0",
            SchemaPhase = ZestSchemaPhase.Expand,
            RequiredSchemaVersion = "20261206-expand"
        });

        Assert.True(result.Passed, string.Join("; ", result.Messages));
        Assert.NotEmpty(result.ChecklistItems);
    }

    [Fact]
    public async Task Contract_fails_by_default()
    {
        await using var sp = Build(new ZestExpandMigrateContractOptions());
        var checklist = sp.GetRequiredService<IZestExpandMigrateContractChecklist>();
        var result = await checklist.EvaluateAsync(new ZestReleaseManifest
        {
            ReleaseId = "1.6.0",
            HostVersion = "1.0.0",
            SchemaPhase = ZestSchemaPhase.Contract
        });

        Assert.False(result.Passed);
        Assert.Contains(result.Messages, m => m.Contains("AllowContract", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Contract_passes_when_operator_flags_set()
    {
        await using var sp = Build(new ZestExpandMigrateContractOptions
        {
            AllowContract = true,
            OldSlotDrained = true,
            RollbackWindowClosed = true
        });
        var checklist = sp.GetRequiredService<IZestExpandMigrateContractChecklist>();
        var result = await checklist.EvaluateAsync(new ZestReleaseManifest
        {
            ReleaseId = "1.6.0",
            HostVersion = "1.0.0",
            SchemaPhase = ZestSchemaPhase.Contract
        });

        Assert.True(result.Passed, string.Join("; ", result.Messages));
    }

    [Fact]
    public async Task Migrate_requires_schema_in_ledger()
    {
        var services = new ServiceCollection();
        services.AddZestPackageControlPlane();
        services.AddSingleton<IMigrationLedger>(new FakeLedger(["20261206-expand"]));
        await using var sp = services.BuildServiceProvider();

        var preflight = sp.GetRequiredService<IZestReleasePreflight>();
        var ok = await preflight.RunAsync(new ZestReleaseManifest
        {
            ReleaseId = "m1",
            HostVersion = "1.0.0",
            SchemaPhase = ZestSchemaPhase.Migrate,
            RequiredSchemaVersion = "20261206-expand"
        });
        Assert.True(ok.Passed, string.Join("; ", ok.Messages));

        var bad = await preflight.RunAsync(new ZestReleaseManifest
        {
            ReleaseId = "m2",
            HostVersion = "1.0.0",
            SchemaPhase = ZestSchemaPhase.Migrate,
            RequiredSchemaVersion = "missing"
        });
        Assert.False(bad.Passed);
    }

    [Fact]
    public void Parser_reads_schemaPhase()
    {
        var json = """
            {
              "releaseId": "1.5.0",
              "hostVersion": "1.0.0",
              "schemaPhase": "Expand",
              "requiredSchemaVersion": "20261206-expand"
            }
            """;
        var manifest = ZestReleaseManifestParser.Parse(json);
        Assert.Equal(ZestSchemaPhase.Expand, manifest.SchemaPhase);
    }

    private static ServiceProvider Build(ZestExpandMigrateContractOptions opts)
    {
        var services = new ServiceCollection();
        services.AddZestPackageControlPlane();
        services.PostConfigure<ZestExpandMigrateContractOptions>(o =>
        {
            o.AllowContract = opts.AllowContract;
            o.OldSlotDrained = opts.OldSlotDrained;
            o.RollbackWindowClosed = opts.RollbackWindowClosed;
        });
        return services.BuildServiceProvider();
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
}
