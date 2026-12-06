using codeislife.Zest.Core.ControlPlane;
using codeislife.Zest.Core.Installation;
using codeislife.Zest.Core.Persistence;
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
