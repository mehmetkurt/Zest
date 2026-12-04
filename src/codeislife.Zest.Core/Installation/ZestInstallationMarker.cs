namespace codeislife.Zest.Core.Installation;

/// <summary>
/// Disk marker (<c>zest-installation.json</c>) — “kurulum bitti” + denetim izi.
/// Connection string / seed şifreleri yazılmaz.
/// </summary>
public sealed class ZestInstallationMarker
{
    /// <summary>Şema sürümü (şu an 1).</summary>
    public int Version { get; set; } = 1;

    /// <summary>
    /// Opsiyonel durum: <c>pending-restart</c> · <c>completed</c> (Faz 2+).
    /// Yoksa <see cref="CompletedUtc"/> doluysa tamamlanmış sayılır.
    /// </summary>
    public string? Status { get; set; }

    /// <summary>Kurulum tamamlanma zamanı (UTC).</summary>
    public DateTimeOffset? CompletedUtc { get; set; }

    /// <summary>Kayıt anındaki Persistence Provider adı (denetim; config kaynağı değil).</summary>
    public string? PersistenceProvider { get; set; }

    /// <summary>Kayıt anındaki IdentityStore adı.</summary>
    public string? IdentityStore { get; set; }

    /// <summary>Kayıt anındaki Auth Mode adı.</summary>
    public string? AuthMode { get; set; }

    /// <summary>Uygulanan recipe id (yoksa null / boş).</summary>
    public string? RecipeApplied { get; set; }

    /// <summary>
    /// Wizard’da seçilen; restart sonrası hook bir kez çalıştırır → <see cref="RecipeApplied"/>.
    /// Secret değildir. Preconfigured için <c>ApplyOnStartup</c> kullanılır (bu alan değil).
    /// </summary>
    public string? PendingRecipe { get; set; }

    /// <summary>
    /// Kaynak: <see cref="ZestInstallationSource.Wizard"/> veya
    /// <see cref="ZestInstallationSource.Preconfigured"/>.
    /// </summary>
    public string? Source { get; set; }

    /// <summary>
    /// Kurulum tamamlandı mı?
    /// <c>Status=completed</c> veya <see cref="CompletedUtc"/> dolu.
    /// </summary>
    public bool IsCompleted =>
        string.Equals(Status, "completed", StringComparison.OrdinalIgnoreCase)
        || CompletedUtc is not null;
}
