using codeislife.Zest.Infrastructure.Persistence;
using Xunit;

namespace codeislife.Zest.Core.Tests.Persistence;

public sealed class ZestSqliteConnectionStringTests
{
    [Fact]
    public void Resolve_makes_relative_data_source_absolute_under_content_root()
    {
        var contentRoot = Path.Combine(Path.GetTempPath(), "zest-sqlite-cs-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(contentRoot);
        try
        {
            var resolved = ZestSqliteConnectionString.Resolve(
                "Data Source=../../zest.shared.db",
                contentRoot);
            Assert.Contains("Data Source=", resolved, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("Data Source=../../", resolved, StringComparison.Ordinal);
            Assert.True(Path.IsPathRooted(
                new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(resolved).DataSource));
        }
        finally
        {
            try { Directory.Delete(contentRoot, recursive: true); } catch { /* best-effort */ }
        }
    }

    [Fact]
    public void Resolve_leaves_memory_and_absolute_unchanged()
    {
        Assert.Equal(
            "Data Source=:memory:",
            ZestSqliteConnectionString.Resolve("Data Source=:memory:", "/tmp/zest-content"));

        var abs = "Data Source=" + Path.Combine(Path.GetTempPath(), "zest-abs.db");
        Assert.Equal(abs, ZestSqliteConnectionString.Resolve(abs, "/tmp/other"));
    }

    [Fact]
    public void Resolve_admin_and_public_content_roots_share_repo_db()
    {
        var repo = Path.Combine(Path.GetTempPath(), "zest-repo-" + Guid.NewGuid().ToString("N"));
        var adminRoot = Path.Combine(repo, "src", "codeislife.Zest.Web.Admin");
        var publicRoot = Path.Combine(repo, "src", "codeislife.Zest.Web.Public");
        Directory.CreateDirectory(adminRoot);
        Directory.CreateDirectory(publicRoot);
        try
        {
            var adminCs = ZestSqliteConnectionString.Resolve(
                ZestPersistenceServiceCollectionExtensions.DefaultSqliteConnection,
                adminRoot);
            var publicCs = ZestSqliteConnectionString.Resolve(
                ZestPersistenceServiceCollectionExtensions.DefaultSqliteConnection,
                publicRoot);
            var adminPath = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(adminCs).DataSource;
            var publicPath = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(publicCs).DataSource;
            Assert.Equal(Path.GetFullPath(adminPath), Path.GetFullPath(publicPath));
            Assert.Equal(
                Path.GetFullPath(Path.Combine(repo, "zest.shared.db")),
                Path.GetFullPath(adminPath));

            // Per-host zest.db (eski varsayılan) → ContentRoot drift (coerce yok)
            var driftAdmin = ZestSqliteConnectionString.Resolve("Data Source=zest.db", adminRoot);
            var driftPublic = ZestSqliteConnectionString.Resolve("Data Source=zest.db", publicRoot);
            Assert.NotEqual(
                Path.GetFullPath(new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(driftAdmin).DataSource),
                Path.GetFullPath(new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(driftPublic).DataSource));
        }
        finally
        {
            try { Directory.Delete(repo, recursive: true); } catch { /* best-effort */ }
        }
    }

    [Fact]
    public void DefaultSqliteConnection_is_shared_repo_relative_path()
    {
        Assert.Equal(
            "Data Source=../../zest.shared.db",
            ZestPersistenceServiceCollectionExtensions.DefaultSqliteConnection);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Data Source=zest.db")]
    [InlineData("Data Source=./zest.db")]
    [InlineData("Data Source=ZEST.DB;Mode=ReadWriteCreate")]
    public void IsLegacyPerHost_detects_empty_and_bare_zest_db(string? cs)
        => Assert.True(ZestSqliteConnectionString.IsLegacyPerHost(cs));

    [Theory]
    [InlineData("Data Source=../../zest.shared.db")]
    [InlineData("Data Source=:memory:")]
    [InlineData("Data Source=custom.db")]
    [InlineData("Data Source=data/zest.db")]
    public void IsLegacyPerHost_ignores_shared_memory_and_nested(string cs)
        => Assert.False(ZestSqliteConnectionString.IsLegacyPerHost(cs));

    [Fact]
    public void IsLegacyPerHost_detects_content_root_absolute_zest_db()
    {
        var adminRoot = Path.Combine(
            Path.GetTempPath(),
            "zest-abs-legacy-" + Guid.NewGuid().ToString("N"),
            "src",
            "codeislife.Zest.Web.Admin");
        Directory.CreateDirectory(adminRoot);
        try
        {
            var abs = "Data Source=" + Path.Combine(adminRoot, "zest.db");
            Assert.True(ZestSqliteConnectionString.IsLegacyPerHost(abs, adminRoot));
            Assert.True(ZestSqliteConnectionString.IsLegacyPerHost(abs)); // host-folder heuristic
            Assert.False(ZestSqliteConnectionString.IsLegacyPerHost(
                "Data Source=" + Path.Combine(Path.GetTempPath(), "custom-keep", "zest.db")));
        }
        finally
        {
            try
            {
                Directory.Delete(Path.GetDirectoryName(Path.GetDirectoryName(adminRoot))!, recursive: true);
            }
            catch { /* best-effort */ }
        }
    }

    [Fact]
    public void CoerceSharedDefault_maps_legacy_to_shared()
    {
        Assert.Equal(
            ZestPersistenceServiceCollectionExtensions.DefaultSqliteConnection,
            ZestSqliteConnectionString.CoerceSharedDefault("Data Source=zest.db"));
        Assert.Equal(
            "Data Source=keep.db",
            ZestSqliteConnectionString.CoerceSharedDefault("Data Source=keep.db"));
    }

    [Fact]
    public void CoerceSharedDefault_with_content_root_uses_absolute_shared()
    {
        var repo = Path.Combine(Path.GetTempPath(), "zest-coerce-abs-" + Guid.NewGuid().ToString("N"));
        var adminRoot = Path.Combine(repo, "src", "codeislife.Zest.Web.Admin");
        Directory.CreateDirectory(adminRoot);
        File.WriteAllText(Path.Combine(adminRoot, "zest.db"), "leftover");
        try
        {
            var absLegacy = "Data Source=" + Path.Combine(adminRoot, "zest.db");
            var coerced = ZestSqliteConnectionString.CoerceSharedDefault(absLegacy, adminRoot);
            var path = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(coerced).DataSource;
            Assert.Equal(
                Path.GetFullPath(Path.Combine(repo, "zest.shared.db")),
                Path.GetFullPath(path));
            // Silinmeyen admin zest.db dosyası path override’ı bozmaz
            Assert.True(File.Exists(Path.Combine(adminRoot, "zest.db")));
        }
        finally
        {
            try { Directory.Delete(repo, recursive: true); } catch { /* best-effort */ }
        }
    }

    [Fact]
    public void ResolveForHost_coerces_legacy_then_shares_absolute_path()
    {
        var repo = Path.Combine(Path.GetTempPath(), "zest-coerce-" + Guid.NewGuid().ToString("N"));
        var adminRoot = Path.Combine(repo, "src", "codeislife.Zest.Web.Admin");
        var publicRoot = Path.Combine(repo, "src", "codeislife.Zest.Web.Public");
        Directory.CreateDirectory(adminRoot);
        Directory.CreateDirectory(publicRoot);
        File.WriteAllText(Path.Combine(adminRoot, "zest.db"), "leftover-admin");
        try
        {
            var adminCs = ZestSqliteConnectionString.ResolveForHost("Data Source=zest.db", adminRoot);
            var publicCs = ZestSqliteConnectionString.ResolveForHost("Data Source=zest.db", publicRoot);
            var adminAbs = ZestSqliteConnectionString.ResolveForHost(
                "Data Source=" + Path.Combine(adminRoot, "zest.db"),
                adminRoot);
            var adminPath = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(adminCs).DataSource;
            var publicPath = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(publicCs).DataSource;
            var adminAbsPath = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(adminAbs).DataSource;
            Assert.Equal(Path.GetFullPath(adminPath), Path.GetFullPath(publicPath));
            Assert.Equal(Path.GetFullPath(adminPath), Path.GetFullPath(adminAbsPath));
            Assert.Equal(
                Path.GetFullPath(Path.Combine(repo, "zest.shared.db")),
                Path.GetFullPath(adminPath));
        }
        finally
        {
            try { Directory.Delete(repo, recursive: true); } catch { /* best-effort */ }
        }
    }

    [Fact]
    public void AbsoluteSharedConnection_admin_and_public_match()
    {
        var repo = Path.Combine(Path.GetTempPath(), "zest-abs-shared-" + Guid.NewGuid().ToString("N"));
        var adminRoot = Path.Combine(repo, "src", "codeislife.Zest.Web.Admin");
        var publicRoot = Path.Combine(repo, "src", "codeislife.Zest.Web.Public");
        Directory.CreateDirectory(adminRoot);
        Directory.CreateDirectory(publicRoot);
        try
        {
            var a = ZestSqliteConnectionString.AbsoluteSharedConnection(adminRoot);
            var b = ZestSqliteConnectionString.AbsoluteSharedConnection(publicRoot);
            Assert.Equal(
                Path.GetFullPath(new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(a).DataSource),
                Path.GetFullPath(new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(b).DataSource));
        }
        finally
        {
            try { Directory.Delete(repo, recursive: true); } catch { /* best-effort */ }
        }
    }

    [Fact]
    public void IsLegacyPerHost_detects_bin_output_under_web_admin()
    {
        var adminRoot = Path.Combine(
            Path.GetTempPath(),
            "zest-bin-legacy-" + Guid.NewGuid().ToString("N"),
            "src",
            "codeislife.Zest.Web.Admin");
        var binDb = Path.Combine(adminRoot, "bin", "Debug", "net11.0", "zest.db");
        Directory.CreateDirectory(Path.GetDirectoryName(binDb)!);
        try
        {
            var cs = "Data Source=" + binDb;
            Assert.True(ZestSqliteConnectionString.IsLegacyPerHost(cs));
            Assert.True(ZestSqliteConnectionString.FingerprintTargetIsLegacyPerHost(
                "Sqlite|" + Path.GetFullPath(binDb).Replace('\\', '/').ToLowerInvariant()));
        }
        finally
        {
            try
            {
                Directory.Delete(Path.GetDirectoryName(Path.GetDirectoryName(adminRoot))!, recursive: true);
            }
            catch { /* best-effort */ }
        }
    }
}
