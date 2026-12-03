namespace codeislife.Zest.Infrastructure.Updates;

/// <summary>Dosya tabanlı yedek kök dizini — yapılandırılabilir yerel path.</summary>
public sealed class ZestBackupOptions
{
    public const string SectionName = "Zest:Backup";

    /// <summary>Yedek kök dizini (göreli veya mutlak). Varsayılan: <c>zest-backups</c>.</summary>
    public string RootPath { get; set; } = "zest-backups";

    /// <summary>
    /// Opsiyonel SQLite connection string.
    /// Boşsa <c>ConnectionStrings:Zest</c> / varsayılan <c>Data Source=zest.db</c> kullanılır.
    /// </summary>
    public string? ConnectionString { get; set; }
}
