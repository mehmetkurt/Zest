namespace codeislife.Zest.Core.Updates;

public enum UpdatePipelineStage
{
    Idle = 0,
    Preflight = 1,
    Backup = 2,
    Lock = 3,
    Migrate = 4,
    Verify = 5,
    Completed = 6,
    Failed = 7,
    Quarantined = 8
}

/// <summary>Manuel pipeline isteği — kör auto-update yok.</summary>
public sealed record UpdatePipelineRequest(
    string? TargetVersion = null,
    IReadOnlyList<string>? MigrationIds = null);

public sealed record UpdatePipelineStepResult(
    UpdatePipelineStage Stage,
    bool Succeeded,
    string Message,
    DateTimeOffset AtUtc);

public sealed record UpdatePipelineResult(
    bool Succeeded,
    UpdatePipelineStage FailedAt,
    string? BackupLocation,
    IReadOnlyList<string> AppliedMigrationIds,
    IReadOnlyList<UpdatePipelineStepResult> Steps,
    bool Quarantined,
    string? Error);

public sealed record UpdatePipelineStatus(
    bool IsLocked,
    string? LockOwner,
    bool IsQuarantined,
    string? QuarantineReason,
    IReadOnlyList<MigrationLedgerEntry> AppliedMigrations,
    UpdatePipelineResult? LastRun);
