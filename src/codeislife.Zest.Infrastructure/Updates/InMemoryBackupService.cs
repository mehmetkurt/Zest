using System.Collections.Concurrent;
using codeislife.Zest.Core.Updates;

namespace codeislife.Zest.Infrastructure.Updates;

/// <summary>
/// Stub/test in-memory backup — DB + blob + content artifact kimlikleri üretir.
/// Host yüzeyi <see cref="DiskBackupService"/> kullanır.
/// </summary>
public sealed class InMemoryBackupService : IBackupService
{
    private readonly ConcurrentDictionary<string, BackupResult> _snapshots = new(StringComparer.Ordinal);

    public Task<BackupResult> CreateBackupAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var id = $"bak_{DateTimeOffset.UtcNow:yyyyMMddHHmmssfff}_{Guid.NewGuid():N}"[..36];
        var location = $"memory://backup/{id}";
        var artifacts = new BackupArtifact[]
        {
            new("database", $"{location}/db.json", SizeBytes: 128),
            new("blob", $"{location}/blob-index.json", SizeBytes: 256),
            new("content", $"{location}/content-export.json", SizeBytes: 512)
        };

        var result = new BackupResult(true, location, artifacts, null);
        _snapshots[location] = result;
        return Task.FromResult(result);
    }

    public Task<BackupResult> RestoreAsync(string location, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(location);
        cancellationToken.ThrowIfCancellationRequested();

        if (!_snapshots.TryGetValue(location, out var snapshot))
        {
            return Task.FromResult(new BackupResult(
                false,
                location,
                [],
                $"Backup bulunamadı: {location}"));
        }

        return Task.FromResult(new BackupResult(
            true,
            location,
            snapshot.Artifacts,
            null));
    }
}
