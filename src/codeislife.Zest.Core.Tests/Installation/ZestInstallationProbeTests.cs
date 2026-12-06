using codeislife.Zest.Core.Installation;
using codeislife.Zest.Infrastructure.Auth.Identity;
using codeislife.Zest.Infrastructure.Installation;
using Xunit;

namespace codeislife.Zest.Core.Tests.Installation;

public sealed class ZestInstallationProbeTests
{
    private readonly ZestInstallationConnectionProbe _probe = new();

    [Fact]
    public async Task Sqlite_memory_ok()
    {
        var result = await _probe.ProbeAsync(new ZestInstallationProbeRequest
        {
            PersistenceProvider = "Sqlite",
            ConnectionString = "Data Source=:memory:",
            AuthMode = "CookieStub"
        });

        Assert.True(result.Ok);
        Assert.True(result.PersistenceOk);
        Assert.False(result.IdentityChecked);
        Assert.Contains("memory", result.PersistenceMessage!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Sqlite_legacy_zest_db_coerces_and_resolves_under_content_root()
    {
        using var dir = new TempDir();
        var contentRoot = Path.Combine(dir.Path, "src", "codeislife.Zest.Web.Admin");
        Directory.CreateDirectory(contentRoot);
        var env = new FakeHostEnvironment(contentRoot);
        var probe = new ZestInstallationConnectionProbe(env);

        var result = await probe.ProbeAsync(new ZestInstallationProbeRequest
        {
            PersistenceProvider = "Sqlite",
            ConnectionString = "Data Source=zest.db",
            AuthMode = "CookieStub"
        });

        Assert.True(result.Ok);
        Assert.True(result.PersistenceOk);
        Assert.Contains("zest.shared.db", result.PersistenceMessage!, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(
            Path.GetFullPath(Path.Combine(dir.Path, "zest.shared.db")),
            result.PersistenceMessage!,
            StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Sqlite_file_path_ok()
    {
        using var dir = new TempDir();
        var db = Path.Combine(dir.Path, "probe.db");
        var result = await _probe.ProbeAsync(new ZestInstallationProbeRequest
        {
            PersistenceProvider = "Sqlite",
            ConnectionString = $"Data Source={db}",
            AuthMode = "CookieStub"
        });

        Assert.True(result.Ok);
        Assert.True(result.PersistenceOk);
        Assert.True(File.Exists(db) || result.PersistenceMessage!.Contains(db, StringComparison.Ordinal));
    }

    [Fact]
    public async Task Postgres_without_cs_fails()
    {
        var result = await _probe.ProbeAsync(new ZestInstallationProbeRequest
        {
            PersistenceProvider = "PostgreSql",
            AuthMode = "CookieStub"
        });

        Assert.False(result.Ok);
        Assert.False(result.PersistenceOk);
        Assert.Contains("ConnectionString", result.PersistenceMessage!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Mongo_provider_rejects_non_mongo_cs()
    {
        var result = await _probe.ProbeAsync(new ZestInstallationProbeRequest
        {
            PersistenceProvider = "MongoDb",
            ConnectionString = "Host=localhost;Database=zest",
            AuthMode = "CookieStub"
        });

        Assert.False(result.Ok);
        Assert.False(result.PersistenceOk);
        Assert.Contains("mongodb", result.PersistenceMessage!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Identity_relational_rejects_mongo_cs()
    {
        var result = await _probe.ProbeAsync(new ZestInstallationProbeRequest
        {
            PersistenceProvider = "Sqlite",
            ConnectionString = "Data Source=:memory:",
            AuthMode = "AspNetIdentity",
            IdentityStore = "Relational",
            IdentityConnectionString = "mongodb://localhost:27017/zest_id"
        });

        Assert.False(result.Ok);
        Assert.True(result.PersistenceOk);
        Assert.True(result.IdentityChecked);
        Assert.False(result.IdentityOk);
        Assert.True(result.IdentityLooksLikeMongo);
        Assert.True(ZestIdentityServiceCollectionExtensions.LooksLikeMongoConnectionString(
            "mongodb://localhost:27017/zest_id"));
    }

    [Fact]
    public async Task Identity_mongo_rejects_relational_cs()
    {
        var result = await _probe.ProbeAsync(new ZestInstallationProbeRequest
        {
            PersistenceProvider = "Sqlite",
            ConnectionString = "Data Source=:memory:",
            AuthMode = "AspNetIdentity",
            IdentityStore = "Mongo",
            IdentityConnectionString = "Data Source=identity.db"
        });

        Assert.False(result.Ok);
        Assert.True(result.IdentityChecked);
        Assert.False(result.IdentityOk);
        Assert.False(result.IdentityLooksLikeMongo);
        Assert.Contains("mongodb://", result.IdentityMessage!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Identity_relational_sqlite_ok()
    {
        using var dir = new TempDir();
        var idDb = Path.Combine(dir.Path, "id.db");
        var result = await _probe.ProbeAsync(new ZestInstallationProbeRequest
        {
            PersistenceProvider = "Sqlite",
            ConnectionString = "Data Source=:memory:",
            AuthMode = "AspNetIdentity",
            IdentityStore = "Relational",
            IdentityConnectionString = $"Data Source={idDb}"
        });

        Assert.True(result.Ok);
        Assert.True(result.IdentityOk);
        Assert.False(result.IdentityLooksLikeMongo);
    }

    [Fact]
    public void LooksLikeMongo_helper_shared()
    {
        Assert.True(ZestIdentityServiceCollectionExtensions.LooksLikeMongoConnectionString("mongodb://x"));
        Assert.True(ZestIdentityServiceCollectionExtensions.LooksLikeMongoConnectionString("mongodb+srv://x"));
        Assert.False(ZestIdentityServiceCollectionExtensions.LooksLikeMongoConnectionString("Host=localhost"));
    }

    private sealed class TempDir : IDisposable
    {
        public string Path { get; } = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            "zest-probe-" + Guid.NewGuid().ToString("N"));

        public TempDir() => Directory.CreateDirectory(Path);

        public void Dispose()
        {
            try
            {
                if (Directory.Exists(Path))
                    Directory.Delete(Path, recursive: true);
            }
            catch
            {
                // best-effort
            }
        }
    }

    private sealed class FakeHostEnvironment(string contentRoot) : Microsoft.Extensions.Hosting.IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Microsoft.Extensions.Hosting.Environments.Development;
        public string ApplicationName { get; set; } = "Zest.Web.Admin";
        public string ContentRootPath { get; set; } = contentRoot;
        public Microsoft.Extensions.FileProviders.IFileProvider ContentRootFileProvider { get; set; } =
            new Microsoft.Extensions.FileProviders.PhysicalFileProvider(contentRoot);
    }
}
