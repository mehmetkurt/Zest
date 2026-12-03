using codeislife.Zest.Core.Updates;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Infrastructure.Updates;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Updates;

public sealed class UpdatePipelineTests
{
    [Fact]
    public async Task Pipeline_registers_and_runs_preflight_backup_migrate_verify()
    {
        await using var provider = BuildProvider();
        var pipeline = provider.GetRequiredService<IUpdatePipeline>();
        var ledger = provider.GetRequiredService<IMigrationLedger>();

        var before = await ledger.ListAsync();
        Assert.Empty(before);

        var result = await pipeline.RunAsync();
        Assert.True(result.Succeeded, result.Error);
        Assert.False(result.Quarantined);
        Assert.NotNull(result.BackupLocation);
        Assert.Contains(result.Steps, s => s.Stage == UpdatePipelineStage.Preflight && s.Succeeded);
        Assert.Contains(result.Steps, s => s.Stage == UpdatePipelineStage.Backup && s.Succeeded);
        Assert.Contains(result.Steps, s => s.Stage == UpdatePipelineStage.Lock && s.Succeeded);
        Assert.Contains(result.Steps, s => s.Stage == UpdatePipelineStage.Migrate && s.Succeeded);
        Assert.Contains(result.Steps, s => s.Stage == UpdatePipelineStage.Verify && s.Succeeded);
        Assert.Contains(result.AppliedMigrationIds, id => id == "core.001.baseline");
        Assert.Contains(result.AppliedMigrationIds, id => id == "core.002.update-surface");

        var after = await ledger.ListAsync();
        Assert.Equal(2, after.Count);

        var status = await pipeline.GetStatusAsync();
        Assert.False(status.IsLocked);
        Assert.False(status.IsQuarantined);
        Assert.Equal(2, status.AppliedMigrations.Count);
    }

    [Fact]
    public async Task Second_run_is_noop_when_ledger_complete()
    {
        await using var provider = BuildProvider();
        var pipeline = provider.GetRequiredService<IUpdatePipeline>();

        Assert.True((await pipeline.RunAsync()).Succeeded);
        var second = await pipeline.RunAsync();
        Assert.True(second.Succeeded, second.Error);
        Assert.Empty(second.AppliedMigrationIds);
        Assert.Contains(second.Steps, s =>
            s.Stage == UpdatePipelineStage.Migrate &&
            s.Message.Contains("pending", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Backup_includes_db_blob_and_content_artifacts()
    {
        await using var provider = BuildProvider();
        var backup = provider.GetRequiredService<IBackupService>();

        var result = await backup.CreateBackupAsync();
        Assert.True(result.Succeeded);
        Assert.NotNull(result.Location);
        Assert.Contains(result.Artifacts, a => a.Kind == "database");
        Assert.Contains(result.Artifacts, a => a.Kind == "blob");
        Assert.Contains(result.Artifacts, a => a.Kind == "content");

        var restored = await backup.RestoreAsync(result.Location!);
        Assert.True(restored.Succeeded);
    }

    [Fact]
    public async Task Preflight_failure_skips_migrate_and_does_not_quarantine()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IMigrationLedger, InMemoryMigrationLedger>();
        services.AddSingleton<IBackupService, InMemoryBackupService>();
        services.AddSingleton<IUpdateLock, InMemoryUpdateLock>();
        services.AddSingleton<IUpdateQuarantine, InMemoryUpdateQuarantine>();
        services.AddSingleton<ISchemaMigration, CoreBaselineMigration>();
        services.AddSingleton<IUpdateVerifier, LedgerAwareUpdateVerifier>();
        services.AddSingleton<IUpdatePreflight>(_ => new FixedPreflight(false, "dep missing"));
        services.AddSingleton<IUpdatePipeline, UpdatePipeline>();

        await using var provider = services.BuildServiceProvider();
        var pipeline = provider.GetRequiredService<IUpdatePipeline>();
        var ledger = provider.GetRequiredService<IMigrationLedger>();

        var result = await pipeline.RunAsync();
        Assert.False(result.Succeeded);
        Assert.Equal(UpdatePipelineStage.Preflight, result.FailedAt);
        Assert.False(result.Quarantined);
        Assert.Empty(await ledger.ListAsync());
    }

    [Fact]
    public async Task Verify_failure_rolls_back_and_quarantines()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IMigrationLedger, InMemoryMigrationLedger>();
        services.AddSingleton<IBackupService, InMemoryBackupService>();
        services.AddSingleton<IUpdateLock, InMemoryUpdateLock>();
        services.AddSingleton<IUpdateQuarantine, InMemoryUpdateQuarantine>();
        services.AddSingleton<ISchemaMigration, CoreBaselineMigration>();
        services.AddSingleton<IUpdatePreflight, PassThroughUpdatePreflight>();
        services.AddSingleton<IUpdateVerifier>(_ => new FixedVerifier(false, "integrity fail"));
        services.AddSingleton<IUpdatePipeline, UpdatePipeline>();

        await using var provider = services.BuildServiceProvider();
        var pipeline = provider.GetRequiredService<IUpdatePipeline>();
        var ledger = provider.GetRequiredService<IMigrationLedger>();
        var quarantine = provider.GetRequiredService<IUpdateQuarantine>();

        var result = await pipeline.RunAsync();
        Assert.False(result.Succeeded);
        Assert.Equal(UpdatePipelineStage.Verify, result.FailedAt);
        Assert.True(result.Quarantined);
        Assert.Empty(await ledger.ListAsync());
        Assert.NotNull(await quarantine.GetCurrentAsync());

        var blocked = await pipeline.RunAsync();
        Assert.False(blocked.Succeeded);
        Assert.Equal(UpdatePipelineStage.Quarantined, blocked.FailedAt);

        await quarantine.ClearAsync();
        // Verifier still failing — stays quarantined after next attempt
        var again = await pipeline.RunAsync();
        Assert.False(again.Succeeded);
        Assert.True(again.Quarantined);
    }

    [Fact]
    public async Task Concurrent_lock_rejects_second_owner()
    {
        await using var provider = BuildProvider();
        var updateLock = provider.GetRequiredService<IUpdateLock>();

        Assert.True(await updateLock.TryAcquireAsync("owner-a"));
        Assert.False(await updateLock.TryAcquireAsync("owner-b"));
        await updateLock.ReleaseAsync("owner-a");
        Assert.True(await updateLock.TryAcquireAsync("owner-b"));
    }

    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddZestInfrastructureStubs();
        return services.BuildServiceProvider();
    }

    private sealed class FixedPreflight(bool passed, string message) : IUpdatePreflight
    {
        public Task<PreflightResult> RunAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(new PreflightResult(passed, [message]));
    }

    private sealed class FixedVerifier(bool passed, string message) : IUpdateVerifier
    {
        public Task<VerifyResult> VerifyAsync(CancellationToken cancellationToken = default)
            => Task.FromResult(new VerifyResult(passed, [message]));
    }
}
