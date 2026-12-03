namespace codeislife.Zest.Infrastructure.Persistence.Entities;

/// <summary>Tek satırlık aktif tema kaydı (site geneli; cookie değil).</summary>
public sealed class ActiveThemeRecord
{
    /// <summary>Singleton satır — her zaman <c>1</c>.</summary>
    public int Id { get; set; }

    public string ThemeId { get; set; } = string.Empty;

    public DateTimeOffset UpdatedAtUtc { get; set; }
}
