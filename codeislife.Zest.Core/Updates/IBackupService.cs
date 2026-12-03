namespace codeislife.Zest.Core.Updates;

public sealed record BackupResult(bool Succeeded, string? Location, string? Error);

/// <summary>
/// Yedekleme: DB + blob + içerik export (yalnızca SQL yetmez).
/// MVP: no-op / in-memory.
/// </summary>
public interface IBackupService
{
    Task<BackupResult> CreateBackupAsync(CancellationToken cancellationToken = default);
}
