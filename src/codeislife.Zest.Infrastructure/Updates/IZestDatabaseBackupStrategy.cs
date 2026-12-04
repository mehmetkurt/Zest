using codeislife.Zest.Core.Persistence;

namespace codeislife.Zest.Infrastructure.Updates;

/// <summary>
/// Provider-özel DB yedek/restore — blob + content export her zaman disk’te kalır.
/// Sqlite: dosya <c>BackupDatabase</c>; Postgres/Mongo: logical JSON export.
/// </summary>
public interface IZestDatabaseBackupStrategy
{
    ZestPersistenceProvider Provider { get; }

    /// <summary>Artifact dosya adı (<c>zest.db</c> veya <c>logical-export.json</c>).</summary>
    string ArtifactFileName { get; }

    Task BackupAsync(string destinationPath, CancellationToken cancellationToken = default);

    Task RestoreAsync(string sourcePath, CancellationToken cancellationToken = default);
}
