using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Infrastructure.Persistence;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace codeislife.Zest.Core.Tests.Persistence;

public sealed class ZestStartupMigrationGateTests
{
    [Fact]
    public void Disabled_flag_skips()
    {
        var ok = ZestStartupMigrationGate.ShouldRunMigrations(
            new ZestMigrationOptions { RunMigrationsOnStartup = false, MigratorHostId = "Admin" },
            new ZestSharedCmsOptions { HostId = "Admin" },
            NullLogger.Instance);
        Assert.False(ok);
    }

    [Fact]
    public void Non_migrator_host_skips()
    {
        var ok = ZestStartupMigrationGate.ShouldRunMigrations(
            new ZestMigrationOptions { RunMigrationsOnStartup = true, MigratorHostId = "Admin" },
            new ZestSharedCmsOptions { HostId = "Public" },
            NullLogger.Instance);
        Assert.False(ok);
    }

    [Fact]
    public void Migrator_host_runs()
    {
        var ok = ZestStartupMigrationGate.ShouldRunMigrations(
            new ZestMigrationOptions { RunMigrationsOnStartup = true, MigratorHostId = "Admin" },
            new ZestSharedCmsOptions { HostId = "Admin" },
            NullLogger.Instance);
        Assert.True(ok);
    }
}
