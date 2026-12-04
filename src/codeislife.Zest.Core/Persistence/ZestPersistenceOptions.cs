namespace codeislife.Zest.Core.Persistence;

/// <summary>
/// Pluggable persistence seçimi (<c>Zest:Persistence</c>).
/// Connection string <c>ConnectionStrings:{ConnectionStringName}</c> üzerinden okunur.
/// </summary>
public sealed class ZestPersistenceOptions
{
    public const string SectionName = "Zest:Persistence";

    /// <summary>
    /// Sağlayıcı. Varsayılan <see cref="ZestPersistenceProvider.Sqlite"/> (dev).
    /// Bilinmeyen / henüz kayıtlı olmayan provider fail-fast.
    /// </summary>
    public ZestPersistenceProvider Provider { get; set; } = ZestPersistenceProvider.Sqlite;

    /// <summary>
    /// <c>ConnectionStrings</c> anahtarı. Varsayılan <c>Zest</c>.
    /// </summary>
    public string ConnectionStringName { get; set; } = "Zest";
}
