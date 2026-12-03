namespace codeislife.Zest.Core.Updates;

public sealed record MigrationLedgerEntry(string Id, string Version, DateTimeOffset AppliedAtUtc);

/// <summary>Uygulanmış migration kayıt defteri.</summary>
public interface IMigrationLedger
{
    Task<IReadOnlyList<MigrationLedgerEntry>> ListAsync(CancellationToken cancellationToken = default);

    Task RecordAsync(string id, string version, CancellationToken cancellationToken = default);
}
