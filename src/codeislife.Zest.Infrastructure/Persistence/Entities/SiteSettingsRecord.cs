namespace codeislife.Zest.Infrastructure.Persistence.Entities;

/// <summary>Tek satırlık site kimliği / chrome overlay (JSON).</summary>
public sealed class SiteSettingsRecord
{
    /// <summary>Singleton satır — her zaman <c>1</c>.</summary>
    public int Id { get; set; }

    public string DocumentJson { get; set; } = "{}";

    public DateTimeOffset UpdatedAtUtc { get; set; }
}
