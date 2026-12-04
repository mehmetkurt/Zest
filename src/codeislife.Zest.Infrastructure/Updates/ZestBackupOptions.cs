using codeislife.Zest.Core.Persistence;

namespace codeislife.Zest.Infrastructure.Updates;

/// <summary>Dosya tabanlı yedek kök dizini — yapılandırılabilir yerel path.</summary>
public sealed class ZestBackupOptions
{
    public const string SectionName = "Zest:Backup";

    /// <summary>Yedek kök dizini (göreli veya mutlak). Varsayılan: <c>zest-backups</c>.</summary>
    public string RootPath { get; set; } = "zest-backups";

    /// <summary>
    /// Opsiyonel connection string.
    /// Boşsa <c>ConnectionStrings:Zest</c> / varsayılan Sqlite kullanılır.
    /// </summary>
    public string? ConnectionString { get; set; }

    /// <summary>
    /// Backup DB stratejisi override. Boşsa <c>Zest:Persistence:Provider</c> miras.
    /// Sqlite → dosya; PostgreSql/MongoDb → logical JSON.
    /// </summary>
    public ZestPersistenceProvider? Provider { get; set; }
}
