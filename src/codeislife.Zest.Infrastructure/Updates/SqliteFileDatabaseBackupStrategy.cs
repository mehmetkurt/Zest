using codeislife.Zest.Core.Persistence;
using Microsoft.Data.Sqlite;

namespace codeislife.Zest.Infrastructure.Updates;

/// <summary>SQLite dosya yedeği — <c>BackupDatabase</c> + WAL checkpoint.</summary>
public sealed class SqliteFileDatabaseBackupStrategy(string connectionString) : IZestDatabaseBackupStrategy
{
    public ZestPersistenceProvider Provider => ZestPersistenceProvider.Sqlite;

    public string ArtifactFileName => "zest.db";

    public async Task BackupAsync(string destinationPath, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(destinationPath);

        await using var source = new SqliteConnection(connectionString);
        await source.OpenAsync(cancellationToken).ConfigureAwait(false);

        await using (var cmd = source.CreateCommand())
        {
            cmd.CommandText = "PRAGMA wal_checkpoint(TRUNCATE);";
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        await using var dest = new SqliteConnection(
            new SqliteConnectionStringBuilder { DataSource = destinationPath }.ConnectionString);
        await dest.OpenAsync(cancellationToken).ConfigureAwait(false);
        source.BackupDatabase(dest);
    }

    public async Task RestoreAsync(string sourcePath, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourcePath);
        if (!File.Exists(sourcePath))
            throw new FileNotFoundException("SQLite backup dosyası yok.", sourcePath);

        SqliteConnection.ClearAllPools();

        await using var source = new SqliteConnection(
            new SqliteConnectionStringBuilder { DataSource = sourcePath }.ConnectionString);
        await source.OpenAsync(cancellationToken).ConfigureAwait(false);

        await using var dest = new SqliteConnection(connectionString);
        await dest.OpenAsync(cancellationToken).ConfigureAwait(false);
        source.BackupDatabase(dest);

        await using (var cmd = dest.CreateCommand())
        {
            cmd.CommandText = "PRAGMA wal_checkpoint(TRUNCATE);";
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        SqliteConnection.ClearAllPools();
    }
}
