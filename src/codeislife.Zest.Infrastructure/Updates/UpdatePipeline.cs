using codeislife.Zest.Core.Updates;

namespace codeislife.Zest.Infrastructure.Updates;

/// <summary>
/// Preflight → Backup → Lock → Migrate → Verify.
/// Başarısızlıkta Down / restore + quarantine. Kör auto-update yok.
/// </summary>
public sealed class UpdatePipeline(
    IUpdatePreflight preflight,
    IBackupService backup,
    IUpdateLock updateLock,
    IMigrationLedger ledger,
    IEnumerable<ISchemaMigration> migrations,
    IUpdateVerifier verifier,
    IUpdateQuarantine quarantine) : IUpdatePipeline
{
    private readonly object _gate = new();
    private UpdatePipelineResult? _lastRun;

    public async Task<UpdatePipelineResult> RunAsync(
        UpdatePipelineRequest? request = null,
        CancellationToken cancellationToken = default)
    {
        request ??= new UpdatePipelineRequest();
        var steps = new List<UpdatePipelineStepResult>();
        var appliedThisRun = new List<string>();
        string? backupLocation = null;
        var owner = $"manual:{Guid.NewGuid():N}";

        var existingQuarantine = await quarantine.GetCurrentAsync(cancellationToken).ConfigureAwait(false);
        if (existingQuarantine is not null)
        {
            return Finish(Fail(
                UpdatePipelineStage.Quarantined,
                backupLocation,
                appliedThisRun,
                steps,
                quarantined: true,
                $"Quarantine aktif: {existingQuarantine.Reason}. Önce temizleyin."));
        }

        // 1) Preflight
        var pre = await preflight.RunAsync(cancellationToken).ConfigureAwait(false);
        steps.Add(Step(UpdatePipelineStage.Preflight, pre.Passed, string.Join("; ", pre.Messages)));
        if (!pre.Passed)
        {
            return Finish(Fail(UpdatePipelineStage.Preflight, null, appliedThisRun, steps, false,
                "Preflight başarısız — migrate atlandı."));
        }

        // 2) Backup (Lock/Migrate öncesi zorunlu)
        var bak = await backup.CreateBackupAsync(cancellationToken).ConfigureAwait(false);
        backupLocation = bak.Location;
        var bakMsg = bak.Succeeded
            ? $"Backup OK: {bak.Location} [{string.Join(", ", bak.Artifacts.Select(a => a.Kind))}]"
            : bak.Error ?? "Backup başarısız";
        steps.Add(Step(UpdatePipelineStage.Backup, bak.Succeeded, bakMsg));
        if (!bak.Succeeded || string.IsNullOrWhiteSpace(bak.Location) || bak.Artifacts.Count < 3)
        {
            return Finish(Fail(UpdatePipelineStage.Backup, backupLocation, appliedThisRun, steps, false,
                bak.Error ?? "Backup tamamlanmadan migrate yok (db+blob+content gerekli)."));
        }

        // 3) Lock
        var locked = await updateLock.TryAcquireAsync(owner, cancellationToken).ConfigureAwait(false);
        steps.Add(Step(UpdatePipelineStage.Lock, locked, locked ? $"Lock alındı ({owner})" : "Lock meşgul"));
        if (!locked)
        {
            return Finish(Fail(UpdatePipelineStage.Lock, backupLocation, appliedThisRun, steps, false,
                "Update kilidi alınamadı — eşzamanlı çalışma yok."));
        }

        try
        {
            // 4) Migrate
            var pending = await ResolvePendingAsync(request, cancellationToken).ConfigureAwait(false);
            if (pending.Count == 0)
            {
                steps.Add(Step(UpdatePipelineStage.Migrate, true, "Uygulanacak pending migration yok."));
            }
            else
            {
                foreach (var migration in pending)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    try
                    {
                        await migration.UpAsync(cancellationToken).ConfigureAwait(false);
                        await ledger.RecordAsync(migration.Id, migration.Version, cancellationToken)
                            .ConfigureAwait(false);
                        appliedThisRun.Add(migration.Id);
                        steps.Add(Step(UpdatePipelineStage.Migrate, true,
                            $"Up OK: {migration.Id}@{migration.Version}"));
                    }
                    catch (Exception ex)
                    {
                        steps.Add(Step(UpdatePipelineStage.Migrate, false,
                            $"Up FAIL: {migration.Id} — {ex.Message}"));
                        return await FailAndRecoverAsync(
                                UpdatePipelineStage.Migrate,
                                backupLocation,
                                appliedThisRun,
                                steps,
                                $"Migration başarısız: {migration.Id}",
                                cancellationToken)
                            .ConfigureAwait(false);
                    }
                }
            }

            // 5) Verify
            var verify = await verifier.VerifyAsync(cancellationToken).ConfigureAwait(false);
            steps.Add(Step(UpdatePipelineStage.Verify, verify.Passed, string.Join("; ", verify.Messages)));
            if (!verify.Passed)
            {
                return await FailAndRecoverAsync(
                        UpdatePipelineStage.Verify,
                        backupLocation,
                        appliedThisRun,
                        steps,
                        "Verify başarısız",
                        cancellationToken)
                    .ConfigureAwait(false);
            }

            steps.Add(Step(UpdatePipelineStage.Completed, true, "Pipeline tamamlandı."));
            return Finish(new UpdatePipelineResult(
                Succeeded: true,
                FailedAt: UpdatePipelineStage.Completed,
                BackupLocation: backupLocation,
                AppliedMigrationIds: appliedThisRun.ToArray(),
                Steps: steps.ToArray(),
                Quarantined: false,
                Error: null));
        }
        finally
        {
            await updateLock.ReleaseAsync(owner, CancellationToken.None).ConfigureAwait(false);
        }
    }

    public async Task<UpdatePipelineStatus> GetStatusAsync(CancellationToken cancellationToken = default)
    {
        var isLocked = await updateLock.IsHeldAsync(cancellationToken).ConfigureAwait(false);
        var owner = await updateLock.GetOwnerAsync(cancellationToken).ConfigureAwait(false);
        var q = await quarantine.GetCurrentAsync(cancellationToken).ConfigureAwait(false);
        var applied = await ledger.ListAsync(cancellationToken).ConfigureAwait(false);
        UpdatePipelineResult? last;
        lock (_gate)
        {
            last = _lastRun;
        }

        return new UpdatePipelineStatus(
            IsLocked: isLocked,
            LockOwner: owner,
            IsQuarantined: q is not null,
            QuarantineReason: q?.Reason,
            AppliedMigrations: applied,
            LastRun: last);
    }

    private async Task<IReadOnlyList<ISchemaMigration>> ResolvePendingAsync(
        UpdatePipelineRequest request,
        CancellationToken cancellationToken)
    {
        var all = migrations.OrderBy(m => m.Id, StringComparer.OrdinalIgnoreCase).ToArray();
        if (request.MigrationIds is { Count: > 0 })
        {
            var wanted = request.MigrationIds.ToHashSet(StringComparer.OrdinalIgnoreCase);
            all = all.Where(m => wanted.Contains(m.Id)).ToArray();
        }

        var pending = new List<ISchemaMigration>();
        foreach (var migration in all)
        {
            if (!await ledger.HasAsync(migration.Id, cancellationToken).ConfigureAwait(false))
                pending.Add(migration);
        }

        return pending;
    }

    private async Task<UpdatePipelineResult> FailAndRecoverAsync(
        UpdatePipelineStage failedAt,
        string? backupLocation,
        List<string> appliedThisRun,
        List<UpdatePipelineStepResult> steps,
        string error,
        CancellationToken cancellationToken)
    {
        // Down in reverse for this run
        foreach (var id in appliedThisRun.AsEnumerable().Reverse())
        {
            var migration = migrations.FirstOrDefault(m => m.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (migration is null)
                continue;

            try
            {
                await migration.DownAsync(cancellationToken).ConfigureAwait(false);
                await ledger.RemoveAsync(id, cancellationToken).ConfigureAwait(false);
                steps.Add(Step(UpdatePipelineStage.Migrate, true, $"Down OK: {id}"));
            }
            catch (Exception ex)
            {
                steps.Add(Step(UpdatePipelineStage.Migrate, false, $"Down FAIL: {id} — {ex.Message}"));
            }
        }

        if (!string.IsNullOrWhiteSpace(backupLocation))
        {
            var restore = await backup.RestoreAsync(backupLocation, cancellationToken).ConfigureAwait(false);
            steps.Add(Step(UpdatePipelineStage.Backup, restore.Succeeded,
                restore.Succeeded
                    ? $"Restore OK: {backupLocation}"
                    : restore.Error ?? "Restore başarısız"));
        }

        var result = Fail(failedAt, backupLocation, appliedThisRun, steps, quarantined: true, error);
        await quarantine.QuarantineAsync(error, result, cancellationToken).ConfigureAwait(false);
        steps.Add(Step(UpdatePipelineStage.Quarantined, true, $"Quarantine: {error}"));
        result = result with
        {
            Steps = steps.ToArray(),
            Quarantined = true
        };
        return Finish(result);
    }

    private UpdatePipelineResult Finish(UpdatePipelineResult result)
    {
        lock (_gate)
        {
            _lastRun = result;
        }

        return result;
    }

    private static UpdatePipelineResult Fail(
        UpdatePipelineStage failedAt,
        string? backupLocation,
        List<string> appliedThisRun,
        List<UpdatePipelineStepResult> steps,
        bool quarantined,
        string error) =>
        new(
            Succeeded: false,
            FailedAt: failedAt,
            BackupLocation: backupLocation,
            AppliedMigrationIds: appliedThisRun.ToArray(),
            Steps: steps.ToArray(),
            Quarantined: quarantined,
            Error: error);

    private static UpdatePipelineStepResult Step(UpdatePipelineStage stage, bool ok, string message) =>
        new(stage, ok, message, DateTimeOffset.UtcNow);
}
