using codeislife.Zest.Core.ControlPlane;
using codeislife.Zest.Core.Installation;
using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Infrastructure.Installation;
using codeislife.Zest.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace codeislife.Zest.Core.Tests.Persistence;

public sealed class ZestSharedCmsGuardTests
{
    [Fact]
    public async Task Matching_hosts_are_consistent()
    {
        var dataDir = CreateTempDir();
        var sharedCs = $"Data Source={Path.Combine(dataDir, "shared.db")}";
        var admin = BuildGuard("Admin", dataDir, sharedCs);
        var pub = BuildGuard("Public", dataDir, sharedCs);

        await admin.PublishAsync();
        await pub.PublishAsync();

        var adminResult = await admin.EvaluateAsync();
        var pubResult = await pub.EvaluateAsync();

        Assert.True(adminResult.Consistent);
        Assert.True(pubResult.Consistent);
        Assert.Equal(adminResult.Fingerprint, pubResult.Fingerprint);
    }

    [Fact]
    public async Task Drift_marks_not_consistent()
    {
        var dataDir = CreateTempDir();
        var admin = BuildGuard("Admin", dataDir, $"Data Source={Path.Combine(dataDir, "admin.db")}");
        var pub = BuildGuard("Public", dataDir, $"Data Source={Path.Combine(dataDir, "public.db")}");

        await admin.PublishAsync();
        await pub.PublishAsync();

        var result = await admin.EvaluateAsync();
        Assert.False(result.Consistent);
        Assert.Contains("drift", result.Message!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Readiness_fails_on_shared_cms_drift()
    {
        var dataDir = CreateTempDir();
        var admin = BuildGuard("Admin", dataDir, $"Data Source={Path.Combine(dataDir, "a.db")}");
        var pub = BuildGuard("Public", dataDir, $"Data Source={Path.Combine(dataDir, "b.db")}");
        await admin.PublishAsync();
        await pub.PublishAsync();

        var services = new ServiceCollection();
        services.AddZestPackageControlPlane();
        services.AddSingleton(admin);
        await using var sp = services.BuildServiceProvider();

        var probe = sp.GetRequiredService<IZestReadinessProbe>();
        var ready = await probe.CheckAsync();
        Assert.False(ready.Ready);
        Assert.Contains(ready.Messages, m => m.Contains("drift", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task FailFast_hosted_service_throws_on_drift()
    {
        var dataDir = CreateTempDir();
        var admin = BuildGuard("Admin", dataDir, $"Data Source={Path.Combine(dataDir, "a.db")}");
        var pub = BuildGuard(
            "Public",
            dataDir,
            $"Data Source={Path.Combine(dataDir, "b.db")}",
            failFast: true);

        await admin.PublishAsync();

        var hosted = new ZestSharedCmsGuardHostedService(
            pub,
            Options.Create(new ZestSharedCmsOptions
            {
                Enabled = true,
                FailFastOnBoot = true,
                HostId = "Public"
            }),
            NullLogger<ZestSharedCmsGuardHostedService>.Instance);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            hosted.StartAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Legacy_zest_db_coerced_to_shared_is_consistent()
    {
        var repo = CreateTempDir();
        var dataDir = Path.Combine(repo, "zest-data");
        Directory.CreateDirectory(dataDir);
        var adminRoot = Path.Combine(repo, "src", "codeislife.Zest.Web.Admin");
        var publicRoot = Path.Combine(repo, "src", "codeislife.Zest.Web.Public");
        Directory.CreateDirectory(adminRoot);
        Directory.CreateDirectory(publicRoot);

        var admin = BuildGuardAt("Admin", dataDir, "Data Source=zest.db", adminRoot);
        var pub = BuildGuardAt("Public", dataDir, "Data Source=zest.db", publicRoot);

        await admin.PublishAsync();
        await pub.PublishAsync();

        var adminResult = await admin.EvaluateAsync();
        var pubResult = await pub.EvaluateAsync();

        Assert.True(adminResult.Consistent);
        Assert.True(pubResult.Consistent);
        Assert.Equal(adminResult.Fingerprint, pubResult.Fingerprint);
        Assert.Contains("zest.shared.db", adminResult.Fingerprint, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Absolute_admin_zest_db_coerced_matches_public_shared_no_false_positive()
    {
        var repo = CreateTempDir();
        var dataDir = Path.Combine(repo, "zest-data");
        Directory.CreateDirectory(dataDir);
        var adminRoot = Path.Combine(repo, "src", "codeislife.Zest.Web.Admin");
        var publicRoot = Path.Combine(repo, "src", "codeislife.Zest.Web.Public");
        Directory.CreateDirectory(adminRoot);
        Directory.CreateDirectory(publicRoot);
        // Silinmeyen leftover — path override; fingerprint’e karışmaz
        File.WriteAllText(Path.Combine(adminRoot, "zest.db"), "leftover");

        var adminAbs = "Data Source=" + Path.Combine(adminRoot, "zest.db");
        var admin = BuildGuardAt("Admin", dataDir, adminAbs, adminRoot);
        var pub = BuildGuardAt(
            "Public",
            dataDir,
            ZestPersistenceServiceCollectionExtensions.DefaultSqliteConnection,
            publicRoot);

        await admin.PublishAsync();
        await pub.PublishAsync();

        var adminResult = await admin.EvaluateAsync();
        var pubResult = await pub.EvaluateAsync();

        Assert.True(adminResult.Consistent);
        Assert.True(pubResult.Consistent);
        Assert.Equal(adminResult.Fingerprint, pubResult.Fingerprint);
        Assert.Contains("zest.shared.db", adminResult.Fingerprint, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(
            "web.admin/zest.db",
            adminResult.Fingerprint.Replace('\\', '/'),
            StringComparison.OrdinalIgnoreCase);
        Assert.True(File.Exists(Path.Combine(adminRoot, "zest.db")));
    }

    [Fact]
    public async Task Relative_shared_fingerprints_match_across_hosts()
    {
        var repo = CreateTempDir();
        var dataDir = Path.Combine(repo, "zest-data");
        Directory.CreateDirectory(dataDir);
        var adminRoot = Path.Combine(repo, "src", "codeislife.Zest.Web.Admin");
        var publicRoot = Path.Combine(repo, "src", "codeislife.Zest.Web.Public");
        Directory.CreateDirectory(adminRoot);
        Directory.CreateDirectory(publicRoot);

        var shared = ZestPersistenceServiceCollectionExtensions.DefaultSqliteConnection;
        var admin = BuildGuardAt("Admin", dataDir, shared, adminRoot);
        var pub = BuildGuardAt("Public", dataDir, shared, publicRoot);

        await admin.PublishAsync();
        await pub.PublishAsync();

        var adminResult = await admin.EvaluateAsync();
        var pubResult = await pub.EvaluateAsync();

        Assert.True(adminResult.Consistent);
        Assert.True(pubResult.Consistent);
        Assert.Equal(adminResult.Fingerprint, pubResult.Fingerprint);
    }

    /// <summary>
    /// #170 sonrası semptom: Public=shared · Admin peer=…/Web.Admin/zest.db —
    /// stale fingerprint dosyası coerce öncesi Admin kaydı tutuyordu.
    /// </summary>
    [Fact]
    public async Task Stale_admin_legacy_fingerprint_scrubbed_on_public_publish()
    {
        var repo = CreateTempDir();
        var dataDir = Path.Combine(repo, "zest-data");
        Directory.CreateDirectory(dataDir);
        var adminRoot = Path.Combine(repo, "src", "codeislife.Zest.Web.Admin");
        var publicRoot = Path.Combine(repo, "src", "codeislife.Zest.Web.Public");
        Directory.CreateDirectory(adminRoot);
        Directory.CreateDirectory(publicRoot);
        File.WriteAllText(Path.Combine(adminRoot, "zest.db"), "leftover");

        var adminAbs = Path.GetFullPath(Path.Combine(adminRoot, "zest.db"));
        var staleFp = ZestSharedCmsFingerprint.Compute(
            ZestPersistenceProvider.Sqlite,
            "Data Source=" + adminAbs,
            adminRoot);
        Assert.Contains("zest.db", staleFp, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("zest.shared.db", staleFp, StringComparison.OrdinalIgnoreCase);

        var registryPath = Path.Combine(dataDir, "shared-cms.fingerprint.json");
        File.WriteAllText(registryPath, $$"""
            {
              "hosts": {
                "Admin": {
                  "fingerprint": "{{staleFp.Replace("\\", "\\\\")}}",
                  "updatedAtUtc": "2026-01-01T00:00:00+00:00"
                }
              }
            }
            """);

        var pub = BuildGuardAt(
            "Public",
            dataDir,
            ZestPersistenceServiceCollectionExtensions.DefaultSqliteConnection,
            publicRoot);

        await pub.PublishAsync();
        var result = await pub.EvaluateAsync();

        Assert.True(result.Consistent);
        Assert.Contains("zest.shared.db", result.Fingerprint, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(
            "web.admin/zest.db",
            string.Join(" ", result.PeerFingerprints).Replace('\\', '/'),
            StringComparison.OrdinalIgnoreCase);
        var registryText = File.ReadAllText(registryPath);
        Assert.Contains("zest.shared.db", registryText, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(
            adminAbs.Replace('\\', '/'),
            registryText.Replace('\\', '/'),
            StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Integration_admin_contentroot_zest_db_plus_public_shared_after_overlay()
    {
        var repo = CreateTempDir();
        var dataDir = Path.Combine(repo, "zest-data");
        Directory.CreateDirectory(dataDir);
        var adminRoot = Path.Combine(repo, "src", "codeislife.Zest.Web.Admin");
        var publicRoot = Path.Combine(repo, "src", "codeislife.Zest.Web.Public");
        Directory.CreateDirectory(adminRoot);
        Directory.CreateDirectory(publicRoot);
        File.WriteAllText(Path.Combine(adminRoot, "zest.db"), "leftover-admin");

        var absAdmin = Path.Combine(adminRoot, "zest.db").Replace('\\', '/');
        var overlay = Path.Combine(dataDir, "appsettings.Installation.json");
        File.WriteAllText(overlay, $$"""
            {
              "Zest": {
                "Persistence": { "Provider": "Sqlite", "ConnectionStringName": "Zest" },
                "SharedCms": { "Enabled": "true", "FileName": "shared-cms.fingerprint.json" }
              },
              "ConnectionStrings": { "Zest": "Data Source={{absAdmin}}" }
            }
            """);

        var staleFp = ZestSharedCmsFingerprint.Compute(
            ZestPersistenceProvider.Sqlite,
            "Data Source=" + absAdmin,
            adminRoot);
        File.WriteAllText(Path.Combine(dataDir, "shared-cms.fingerprint.json"), $$"""
            {
              "hosts": {
                "Admin": { "fingerprint": "{{staleFp.Replace("\\", "\\\\")}}", "updatedAtUtc": "2026-01-01T00:00:00+00:00" }
              }
            }
            """);

        // Public boot: overlay rewrite + memory coerce + fingerprint scrub
        var publicConfig = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Zest:Installation:DataDir"] = dataDir,
                ["Zest:Persistence:Provider"] = "Sqlite",
                ["Zest:SharedCms:Enabled"] = "true"
            })
            .AddZestInstallationOverlay(publicRoot, dataDir: dataDir)
            .Build();

        Assert.Contains(
            "zest.shared.db",
            publicConfig["ConnectionStrings:Zest"]!,
            StringComparison.OrdinalIgnoreCase);
        Assert.Contains(
            "zest.shared.db",
            File.ReadAllText(overlay),
            StringComparison.OrdinalIgnoreCase);

        var pub = BuildGuardAt(
            "Public",
            dataDir,
            publicConfig["ConnectionStrings:Zest"]!,
            publicRoot);
        await pub.PublishAsync();
        var pubResult = await pub.EvaluateAsync();
        Assert.True(pubResult.Consistent);

        // Admin boot: leftover zest.db dosyası kalsın; CS shared
        var adminConfig = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Zest:Installation:DataDir"] = dataDir,
                ["Zest:Persistence:Provider"] = "Sqlite"
            })
            .AddZestInstallationOverlay(adminRoot, dataDir: dataDir)
            .Build();
        var adminResolved = ZestSqliteConnectionString.ResolveForHost(
            adminConfig["ConnectionStrings:Zest"],
            adminRoot);
        Assert.Equal(
            Path.GetFullPath(Path.Combine(repo, "zest.shared.db")),
            Path.GetFullPath(new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(adminResolved).DataSource));

        var admin = BuildGuardAt("Admin", dataDir, adminConfig["ConnectionStrings:Zest"]!, adminRoot);
        await admin.PublishAsync();
        var adminResult = await admin.EvaluateAsync();
        Assert.True(adminResult.Consistent);
        Assert.Equal(pubResult.Fingerprint, adminResult.Fingerprint);
        Assert.True(File.Exists(Path.Combine(adminRoot, "zest.db")));
    }

    private static string CreateTempDir()
    {
        var dir = Path.Combine(Path.GetTempPath(), "zest-shared-cms-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        return dir;
    }

    private static IZestSharedCmsGuard BuildGuard(
        string hostId,
        string dataDir,
        string connectionString,
        bool failFast = false)
    {
        var contentRoot = Path.Combine(dataDir, hostId);
        Directory.CreateDirectory(contentRoot);
        return BuildGuardAt(hostId, dataDir, connectionString, contentRoot, failFast);
    }

    private static IZestSharedCmsGuard BuildGuardAt(
        string hostId,
        string dataDir,
        string connectionString,
        string contentRoot,
        bool failFast = false)
    {
        Directory.CreateDirectory(contentRoot);

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Zest"] = connectionString,
                ["Zest:Persistence:Provider"] = "Sqlite",
                ["Zest:Persistence:ConnectionStringName"] = "Zest",
                ["Zest:Installation:DataDir"] = dataDir,
                ["Zest:SharedCms:Enabled"] = "true",
                ["Zest:SharedCms:FailFastOnBoot"] = failFast ? "true" : "false",
                ["Zest:SharedCms:HostId"] = hostId
            })
            .Build();

        var env = new FakeHostEnvironment(contentRoot, $"Zest.Web.{hostId}");
        return new FileZestSharedCmsGuard(
            Options.Create(new ZestSharedCmsOptions
            {
                Enabled = true,
                FailFastOnBoot = failFast,
                HostId = hostId
            }),
            Options.Create(new ZestPersistenceOptions
            {
                Provider = ZestPersistenceProvider.Sqlite,
                ConnectionStringName = "Zest"
            }),
            Options.Create(new ZestInstallationOptions { DataDir = dataDir }),
            config,
            env,
            NullLogger<FileZestSharedCmsGuard>.Instance);
    }

    private sealed class FakeHostEnvironment(string contentRoot, string applicationName) : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;
        public string ApplicationName { get; set; } = applicationName;
        public string ContentRootPath { get; set; } = contentRoot;
        public IFileProvider ContentRootFileProvider { get; set; } =
            new PhysicalFileProvider(contentRoot);
    }
}
