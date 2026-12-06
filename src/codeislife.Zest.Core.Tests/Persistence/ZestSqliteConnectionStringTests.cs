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

            // Per-host zest.db (eski varsayılan) → ContentRoot drift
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
}
