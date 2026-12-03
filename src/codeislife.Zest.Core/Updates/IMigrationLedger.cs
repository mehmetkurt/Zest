namespace codeislife.Zest.Core.Updates;

public sealed record MigrationLedgerEntry(string Id, string Version, DateTimeOffset AppliedAtUtc);

/// <summary>Uygulanmış migration kayıt defteri (EnsureCreated / sessiz schema drift yok).</summary>
public interface IMigrationLedger
{
    Task<IReadOnlyList<MigrationLedgerEntry>> ListAsync(CancellationToken cancellationToken = default);

    Task<bool> HasAsync(string id, CancellationToken cancellationToken = default);

    Task RecordAsync(string id, string version, CancellationToken cancellationToken = default);

    /// <summary>Down sonrası ledger’dan düşürme.</summary>
    Task RemoveAsync(string id, CancellationToken cancellationToken = default);
}
