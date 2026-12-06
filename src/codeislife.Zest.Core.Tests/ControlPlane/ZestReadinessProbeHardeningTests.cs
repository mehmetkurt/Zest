using codeislife.Zest.Core.ControlPlane;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Core.Updates;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;

namespace codeislife.Zest.Core.Tests.ControlPlane;

public sealed class ZestReadinessProbeHardeningTests
{
    [Fact]
    public async Task Db_ping_failure_marks_not_ready()
    {
        var services = new ServiceCollection();
        services.AddZestPackageControlPlane();
        services.Configure<ZestReadinessOptions>(o =>
        {
            o.RequireDbPing = true;
            o.WarmupHttpGet = false;
        });
        services.AddSingleton<IZestCmsConnectivity>(new FakeConnectivity(ok: false));
        await using var sp = services.BuildServiceProvider();

        var result = await sp.GetRequiredService<IZestReadinessProbe>().CheckAsync();
        Assert.False(result.Ready);
        Assert.Contains(result.Messages, m => m.Contains("FAIL", StringComparison.OrdinalIgnoreCase)
            || m.Contains("ping", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Schema_pin_mismatch_marks_not_ready()
    {
        var services = new ServiceCollection();
        services.AddZestPackageControlPlane();
        services.Configure<ZestReadinessOptions>(o =>
        {
            o.RequireDbPing = false;
            o.WarmupHttpGet = false;
            o.RequiredSchemaVersion = "20261206-expand";
        });
        services.AddSingleton<IMigrationLedger>(new FakeLedger(["other-id"]));
        await using var sp = services.BuildServiceProvider();

        var result = await sp.GetRequiredService<IZestReadinessProbe>().CheckAsync();
        Assert.False(result.Ready);
        Assert.Contains(result.Messages, m => m.Contains("Schema pin", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Schema_pin_match_keeps_ready()
    {
        var services = new ServiceCollection();
        services.AddZestPackageControlPlane();
        services.Configure<ZestReadinessOptions>(o =>
        {
            o.RequireDbPing = false;
            o.WarmupHttpGet = false;
            o.RequiredSchemaVersion = "20261206-expand";
        });
        services.AddSingleton<IMigrationLedger>(new FakeLedger(["20261206-expand"]));
        await using var sp = services.BuildServiceProvider();

        var result = await sp.GetRequiredService<IZestReadinessProbe>().CheckAsync();
        Assert.True(result.Ready);
        Assert.Contains(result.Messages, m => m.Contains("Schema pin OK", StringComparison.Ordinal));
    }

    [Fact]
    public void Public_503_body_is_plain()
    {
        var body = ZestReadinessHttp.NotReady("Shared-CS/Provider drift: secret=xyz");
        Assert.Equal("not-ready", body.Status);
        Assert.NotNull(body.Reason);
        Assert.True(body.Reason!.Length <= 120);
    }

    private sealed class FakeConnectivity(bool ok) : IZestCmsConnectivity
    {
        public Task<ZestCmsPingResult> PingAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new ZestCmsPingResult(ok, "Sqlite", ok ? "DB ping OK." : "DB ping FAIL."));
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
