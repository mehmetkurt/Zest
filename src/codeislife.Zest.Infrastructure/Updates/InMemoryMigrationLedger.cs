using codeislife.Zest.Core.Updates;

namespace codeislife.Zest.Infrastructure.Updates;

/// <summary>MVP in-memory migration ledger (kalıcı store sonraki faz).</summary>
public sealed class InMemoryMigrationLedger : IMigrationLedger
{
    private readonly List<MigrationLedgerEntry> _entries = [];
    private readonly object _gate = new();

    public Task<IReadOnlyList<MigrationLedgerEntry>> ListAsync(CancellationToken cancellationToken = default)
    {
        lock (_gate)
        {
            return Task.FromResult<IReadOnlyList<MigrationLedgerEntry>>(_entries.ToArray());
        }
    }

    public Task<bool> HasAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        lock (_gate)
        {
            return Task.FromResult(_entries.Exists(e => e.Id.Equals(id, StringComparison.OrdinalIgnoreCase)));
        }
    }

    public Task RecordAsync(string id, string version, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(version);
        lock (_gate)
        {
            if (_entries.Exists(e => e.Id.Equals(id, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException($"Migration already recorded: {id}");

            _entries.Add(new MigrationLedgerEntry(id, version, DateTimeOffset.UtcNow));
        }

        return Task.CompletedTask;
    }

    public Task RemoveAsync(string id, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        lock (_gate)
        {
            _entries.RemoveAll(e => e.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
        }

        return Task.CompletedTask;
    }
}
