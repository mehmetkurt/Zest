namespace codeislife.Zest.Core.Persistence;

/// <summary>
/// Startup migration disiplini (CPH-M1 / ZD §7.2). Yapılandırma: <c>Zest:Migration</c>.
/// Dual-host’ta yalnız bir migrator; update pipeline birincil migrate yolu olabilir.
/// </summary>
public sealed class ZestMigrationOptions
{
    public const string SectionName = "Zest:Migration";

    /// <summary>
    /// Web startup’ta EF <c>Database.Migrate</c> / Mongo index ensure.
    /// Dual-host Blue-Green’de Public’te <c>false</c> önerilir.
    /// </summary>
    public bool RunMigrationsOnStartup { get; set; } = true;

    /// <summary>
    /// Tek migrator host id (<c>Admin</c>). Boşsa <see cref="RunMigrationsOnStartup"/> yeterli.
    /// <c>Zest:SharedCms:HostId</c> ile eşleşmeli.
    /// </summary>
    public string MigratorHostId { get; set; } = "Admin";

    /// <summary>Startup migrate atlanırken seed de atlanır (şema yok riski).</summary>
    public bool RunSeedWhenSkippingMigrate { get; set; } = false;
}
