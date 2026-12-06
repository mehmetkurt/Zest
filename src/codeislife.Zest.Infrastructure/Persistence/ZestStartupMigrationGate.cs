using codeislife.Zest.Core.Persistence;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Infrastructure.Persistence;

/// <summary>CPH-M1 — bu process startup migrate çalıştırmalı mı?</summary>
public static class ZestStartupMigrationGate
{
    public static bool ShouldRunMigrations(
        ZestMigrationOptions migration,
        ZestSharedCmsOptions sharedCms,
        ILogger logger)
    {
        if (!migration.RunMigrationsOnStartup)
        {
            logger.LogInformation(
                "Startup migrate kapalı (Zest:Migration:RunMigrationsOnStartup=false) — update pipeline / migrator host kullanın.");
            return false;
        }

        var migrator = migration.MigratorHostId?.Trim() ?? "";
        if (migrator.Length == 0)
            return true;

        var hostId = sharedCms.HostId?.Trim() ?? "";
        if (hostId.Length == 0)
        {
            logger.LogWarning(
                "MigratorHostId={Migrator} ayarlı ama SharedCms:HostId boş — migrate çalıştırılacak (tek host varsayımı).",
                migrator);
            return true;
        }

        if (string.Equals(hostId, migrator, StringComparison.OrdinalIgnoreCase))
            return true;

        logger.LogInformation(
            "Startup migrate atlandı — bu host={HostId}, migrator={Migrator} (CPH-M1 tek migrator).",
            hostId,
            migrator);
        return false;
    }
}
