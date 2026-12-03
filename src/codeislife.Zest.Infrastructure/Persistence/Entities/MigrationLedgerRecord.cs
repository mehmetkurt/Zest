namespace codeislife.Zest.Infrastructure.Persistence.Entities;

public sealed class MigrationLedgerRecord
{
    public string Id { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public DateTimeOffset AppliedAtUtc { get; set; }
}
