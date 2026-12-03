namespace codeislife.Zest.Infrastructure.Persistence.Entities;

/// <summary>Tek satırlık Forms Notify overlay (JSON).</summary>
public sealed class FormsNotifySettingsRecord
{
    /// <summary>Singleton satır — her zaman <c>1</c>.</summary>
    public int Id { get; set; }

    public string DocumentJson { get; set; } = "{}";

    public DateTimeOffset UpdatedAtUtc { get; set; }
}
