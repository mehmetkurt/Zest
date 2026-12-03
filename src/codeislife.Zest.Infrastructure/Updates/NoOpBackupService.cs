using codeislife.Zest.Core.Updates;

namespace codeislife.Zest.Infrastructure.Updates;

/// <summary>MVP no-op backup — gerçek DB+blob export sonraki faz.</summary>
public sealed class NoOpBackupService : IBackupService
{
    public Task<BackupResult> CreateBackupAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(new BackupResult(true, "noop://mvp", null));
}
