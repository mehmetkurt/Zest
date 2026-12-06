using codeislife.Zest.Core.Persistence;
using Xunit;

namespace codeislife.Zest.Core.Tests.Persistence;

public sealed class ZestSharedCmsFingerprintTests
{
    [Fact]
    public void Sqlite_relative_paths_normalize_to_same_absolute()
    {
        var root = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "zest-fp-root"));
        Directory.CreateDirectory(root);

        var a = ZestSharedCmsFingerprint.Compute(
            ZestPersistenceProvider.Sqlite,
            "Data Source=../../zest.shared.db",
            Path.Combine(root, "src", "Admin"));
        var b = ZestSharedCmsFingerprint.Compute(
            ZestPersistenceProvider.Sqlite,
            "Data Source=../../zest.shared.db",
            Path.Combine(root, "src", "Public"));

        Assert.Equal(a, b);
        Assert.StartsWith("Sqlite|", a, StringComparison.Ordinal);
        Assert.Contains("zest.shared.db", a, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Sqlite_different_files_differ()
    {
        var root = "/tmp/zest-fp-diff";
        var a = ZestSharedCmsFingerprint.Compute(
            ZestPersistenceProvider.Sqlite, "Data Source=a.db", root);
        var b = ZestSharedCmsFingerprint.Compute(
            ZestPersistenceProvider.Sqlite, "Data Source=b.db", root);
        Assert.NotEqual(a, b);
    }

    [Fact]
    public void Provider_mismatch_differs()
    {
        var a = ZestSharedCmsFingerprint.Compute(
            ZestPersistenceProvider.Sqlite, "Data Source=:memory:");
        var b = ZestSharedCmsFingerprint.Compute(
            ZestPersistenceProvider.PostgreSql,
            "Host=localhost;Database=zest;Username=zest;Password=secret");
        Assert.NotEqual(a, b);
    }

    [Fact]
    public void Postgres_ignores_password()
    {
        var a = ZestSharedCmsFingerprint.Compute(
            ZestPersistenceProvider.PostgreSql,
            "Host=db;Database=zest;Username=zest;Password=one;Port=5432");
        var b = ZestSharedCmsFingerprint.Compute(
            ZestPersistenceProvider.PostgreSql,
            "Host=db;Database=zest;Username=zest;Password=two;Port=5432");
        Assert.Equal(a, b);
        Assert.DoesNotContain("one", a, StringComparison.Ordinal);
        Assert.DoesNotContain("two", a, StringComparison.Ordinal);
    }

    [Fact]
    public void Mongo_normalizes_host_and_db()
    {
        var a = ZestSharedCmsFingerprint.Compute(
            ZestPersistenceProvider.MongoDb, "mongodb://localhost:27017/zest");
        var b = ZestSharedCmsFingerprint.Compute(
            ZestPersistenceProvider.MongoDb, "mongodb://LOCALHOST:27017/zest");
        Assert.Equal(a, b);
        Assert.StartsWith("MongoDb|mongo://", a, StringComparison.Ordinal);
    }
}
