using codeislife.Zest.Core.Persistence;

namespace codeislife.Zest.Infrastructure.Updates;

/// <summary>
/// Postgres/Mongo logical DB yedeği — <paramref name="contentExportPath"/> JSON’unu
/// <c>database/logical-export.json</c> olarak kopyalar. Gerçek restore içerik import ile yapılır
/// (<see cref="DiskBackupService"/>); bu strateji artifact üretimi + doğrulama.
/// </summary>
public sealed class LogicalJsonDatabaseBackupStrategy(
    ZestPersistenceProvider provider,
    Func<CancellationToken, Task<string>> ensureContentExportAsync) : IZestDatabaseBackupStrategy
{
    public ZestPersistenceProvider Provider { get; } =
        provider is ZestPersistenceProvider.Sqlite
            ? throw new ArgumentException("Logical strategy is for PostgreSql/MongoDb.", nameof(provider))
            : provider;

    public string ArtifactFileName => "logical-export.json";

    public async Task BackupAsync(string destinationPath, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(destinationPath);
        var exportPath = await ensureContentExportAsync(cancellationToken).ConfigureAwait(false);
        if (!File.Exists(exportPath))
            throw new InvalidOperationException($"Logical content export missing: {exportPath}");

        var destDir = Path.GetDirectoryName(destinationPath);
        if (!string.IsNullOrEmpty(destDir))
            Directory.CreateDirectory(destDir);

        File.Copy(exportPath, destinationPath, overwrite: true);

        var markerPath = Path.Combine(
            destDir ?? Path.GetDirectoryName(destinationPath)!,
            "provider.json");
        await File.WriteAllTextAsync(
                markerPath,
                $"{{\"provider\":\"{Provider}\"}}",
                cancellationToken)
            .ConfigureAwait(false);
    }

    public Task RestoreAsync(string sourcePath, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourcePath);
        if (!File.Exists(sourcePath))
            throw new FileNotFoundException("Logical backup export yok.", sourcePath);

        // İçerik import DiskBackupService.RestoreLogicalContentAsync tarafından yapılır.
        return Task.CompletedTask;
    }
}
