using codeislife.Zest.Core.Installation;
using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Infrastructure.Installation;
using codeislife.Zest.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;

namespace codeislife.Zest.Core.Tests.Installation;

public sealed class ZestInstallationOverlayTests
{
    [Fact]
    public void Paths_resolve_overlay_and_marker_under_data_dir()
    {
        using var dir = new TempDir();
        var options = new ZestInstallationOptions
        {
            DataDir = "data",
            StatePath = "zest-installation.json",
            OverlayFileName = "appsettings.Installation.json"
        };

        var marker = ZestInstallationPaths.ResolveMarkerPath(options, dir.Path);
        var overlay = ZestInstallationPaths.ResolveOverlayPath(options, dir.Path);

        Assert.Equal(Path.GetFullPath(Path.Combine(dir.Path, "data", "zest-installation.json")), marker);
        Assert.Equal(
            Path.GetFullPath(Path.Combine(dir.Path, "data", "appsettings.Installation.json")),
            overlay);
    }

    [Fact]
    public async Task Writer_creates_overlay_and_pending_restart_marker()
    {
        using var dir = new TempDir();
        var markerPath = Path.Combine(dir.Path, "zest-installation.json");
        var overlayPath = Path.Combine(dir.Path, "appsettings.Installation.json");
        var state = new FileZestInstallationState(markerPath);
        var writer = new FileZestInstallationConfigWriter(state, overlayPath);

        var marker = await writer.WritePendingRestartAsync(new ZestInstallationWriteRequest
        {
            PersistenceProvider = "PostgreSql",
            ConnectionString = "Host=localhost;Database=zest;Username=zest;Password=zest",
            AuthMode = "AspNetIdentity",
            IdentityStore = "Relational",
            IdentityConnectionString = "Host=localhost;Database=zest_id;Username=zest;Password=zest"
        });

        Assert.Equal(ZestInstallationStatuses.PendingRestart, marker.Status);
        Assert.Equal(ZestInstallationSource.Wizard, marker.Source);
        Assert.False(marker.IsCompleted);
        Assert.True(File.Exists(overlayPath));

        var config = new ConfigurationBuilder()
            .AddJsonFile(overlayPath, optional: false)
            .Build();
        Assert.Equal("PostgreSql", config["Zest:Persistence:Provider"]);
        Assert.Equal(
            "Host=localhost;Database=zest;Username=zest;Password=zest",
            config["ConnectionStrings:Zest"]);
        Assert.Equal("AspNetIdentity", config["Zest:Auth:Mode"]);
        Assert.Equal("Relational", config["Zest:Auth:IdentityStore"]);
        Assert.False(string.IsNullOrWhiteSpace(config["ConnectionStrings:ZestIdentity"]));
    }

    [Fact]
    public async Task Writer_aspnetidentity_seed_and_pending_recipe()
    {
        using var dir = new TempDir();
        var markerPath = Path.Combine(dir.Path, "zest-installation.json");
        var overlayPath = Path.Combine(dir.Path, "appsettings.Installation.json");
        var state = new FileZestInstallationState(markerPath);
        var writer = new FileZestInstallationConfigWriter(state, overlayPath);

        var marker = await writer.WritePendingRestartAsync(new ZestInstallationWriteRequest
        {
            PersistenceProvider = "Sqlite",
            ConnectionString = "Data Source=wizard.db",
            AuthMode = "AspNetIdentity",
            IdentityStore = "Mongo",
            SeedAdminPassword = "WizardPass9!",
            ApplyRecipe = true,
            RecipeName = "baseline"
        });

        Assert.Equal("baseline", marker.PendingRecipe);
        Assert.Null(marker.RecipeApplied);

        var config = new ConfigurationBuilder()
            .AddJsonFile(overlayPath, optional: false)
            .Build();
        Assert.True(bool.Parse(config["Zest:Auth:AspNetIdentity:HostWiringComplete"]!));
        Assert.Equal("WizardPass9!", config["Zest:Auth:AspNetIdentity:SeedAdminPassword"]);
        Assert.DoesNotContain("WizardPass9!", await File.ReadAllTextAsync(markerPath));
    }

    [Fact]
    public async Task Writer_recipe_unchecked_leaves_pending_null()
    {
        using var dir = new TempDir();
        var state = new FileZestInstallationState(Path.Combine(dir.Path, "m.json"));
        var writer = new FileZestInstallationConfigWriter(state, Path.Combine(dir.Path, "o.json"));

        var marker = await writer.WritePendingRestartAsync(new ZestInstallationWriteRequest
        {
            PersistenceProvider = "Sqlite",
            AuthMode = "CookieStub",
            ApplyRecipe = false,
            RecipeName = "baseline"
        });

        Assert.Null(marker.PendingRecipe);
    }

    [Fact]
    public async Task Writer_empty_sqlite_cs_uses_shared_default()
    {
        using var dir = new TempDir();
        var overlayPath = Path.Combine(dir.Path, "appsettings.Installation.json");
        var writer = new FileZestInstallationConfigWriter(
            new FileZestInstallationState(Path.Combine(dir.Path, "m.json")),
            overlayPath);

        await writer.WritePendingRestartAsync(new ZestInstallationWriteRequest
        {
            PersistenceProvider = "Sqlite",
            ConnectionString = "  ",
            AuthMode = "CookieStub"
        });

        var config = new ConfigurationBuilder()
            .AddJsonFile(overlayPath, optional: false)
            .Build();
        Assert.Equal(
            ZestPersistenceServiceCollectionExtensions.DefaultSqliteConnection,
            config["ConnectionStrings:Zest"]);
        Assert.Contains("zest.shared.db", config["ConnectionStrings:Zest"]!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Writer_legacy_zest_db_coerces_to_shared()
    {
        using var dir = new TempDir();
        var overlayPath = Path.Combine(dir.Path, "appsettings.Installation.json");
        var writer = new FileZestInstallationConfigWriter(
            new FileZestInstallationState(Path.Combine(dir.Path, "m.json")),
            overlayPath);

        await writer.WritePendingRestartAsync(new ZestInstallationWriteRequest
        {
            PersistenceProvider = "Sqlite",
            ConnectionString = "Data Source=zest.db",
            AuthMode = "CookieStub"
        });

        var config = new ConfigurationBuilder()
            .AddJsonFile(overlayPath, optional: false)
            .Build();
        Assert.Equal(
            ZestPersistenceServiceCollectionExtensions.DefaultSqliteConnection,
            config["ConnectionStrings:Zest"]);
    }

    [Fact]
    public void Legacy_overlay_rewrite_forces_shared_sqlite()
    {
        using var dir = new TempDir();
        var dataDir = Path.Combine(dir.Path, "zest-data");
        Directory.CreateDirectory(dataDir);
        var overlay = Path.Combine(dataDir, "appsettings.Installation.json");
        File.WriteAllText(overlay, """
            {
              "Zest": {
                "Persistence": { "Provider": "Sqlite", "ConnectionStringName": "Zest" }
              },
              "ConnectionStrings": { "Zest": "Data Source=zest.db" }
            }
            """);

        Assert.True(ZestInstallationOverlayLegacyFix.TryRewriteLegacySharedSqlite(overlay));

        var config = new ConfigurationBuilder()
            .AddZestInstallationOverlay(dir.Path, dataDir: dataDir)
            .Build();
        Assert.Equal(
            ZestPersistenceServiceCollectionExtensions.DefaultSqliteConnection,
            config["ConnectionStrings:Zest"]);
        Assert.Contains(
            "zest.shared.db",
            File.ReadAllText(overlay),
            StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain(
            "Data Source=zest.db",
            File.ReadAllText(overlay),
            StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Legacy_overlay_rewrite_skips_non_sqlite()
    {
        using var dir = new TempDir();
        var overlay = Path.Combine(dir.Path, "appsettings.Installation.json");
        File.WriteAllText(overlay, """
            {
              "Zest": { "Persistence": { "Provider": "PostgreSql" } },
              "ConnectionStrings": { "Zest": "Host=localhost;Database=zest" }
            }
            """);

        Assert.False(ZestInstallationOverlayLegacyFix.TryRewriteLegacySharedSqlite(overlay));
        Assert.Contains("Host=localhost", File.ReadAllText(overlay), StringComparison.Ordinal);
    }

    [Fact]
    public void Absolute_admin_zest_db_overlay_rewritten_on_both_host_roots()
    {
        using var dir = new TempDir();
        var repo = dir.Path;
        var dataDir = Path.Combine(repo, "zest-data");
        Directory.CreateDirectory(dataDir);
        var adminRoot = Path.Combine(repo, "src", "codeislife.Zest.Web.Admin");
        var publicRoot = Path.Combine(repo, "src", "codeislife.Zest.Web.Public");
        Directory.CreateDirectory(adminRoot);
        Directory.CreateDirectory(publicRoot);
        File.WriteAllText(Path.Combine(adminRoot, "zest.db"), "leftover");

        var overlay = Path.Combine(dataDir, "appsettings.Installation.json");
        var absAdmin = Path.Combine(adminRoot, "zest.db").Replace('\\', '/');
        File.WriteAllText(overlay, $$"""
            {
              "Zest": {
                "Persistence": { "Provider": "Sqlite", "ConnectionStringName": "Zest" }
              },
              "ConnectionStrings": { "Zest": "Data Source={{absAdmin}}" }
            }
            """);

        // Public host boot — peer’in mutlak Admin zest.db’sini de rewrite eder
        Assert.True(ZestInstallationOverlayLegacyFix.TryRewriteLegacySharedSqlite(overlay, publicRoot));
        Assert.Contains(
            "zest.shared.db",
            File.ReadAllText(overlay),
            StringComparison.OrdinalIgnoreCase);

        // Admin host: memory guard + leftover dosya kalsın
        File.WriteAllText(overlay, $$"""
            {
              "Zest": {
                "Persistence": { "Provider": "Sqlite", "ConnectionStringName": "Zest" }
              },
              "ConnectionStrings": { "Zest": "Data Source={{absAdmin}}" }
            }
            """);

        var adminConfig = new ConfigurationBuilder()
            .AddZestInstallationOverlay(adminRoot, dataDir: dataDir)
            .Build();
        var resolved = ZestSqliteConnectionString.ResolveForHost(
            adminConfig["ConnectionStrings:Zest"],
            adminRoot);
        var adminDs = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(resolved).DataSource;
        Assert.Equal(
            Path.GetFullPath(Path.Combine(repo, "zest.shared.db")),
            Path.GetFullPath(adminDs));
        Assert.Contains(
            "zest.shared.db",
            adminConfig["ConnectionStrings:Zest"]!,
            StringComparison.OrdinalIgnoreCase);
        Assert.True(File.Exists(Path.Combine(adminRoot, "zest.db")));
    }

    [Fact]
    public async Task Writer_rejects_postgres_without_connection_string()
    {
        using var dir = new TempDir();
        var state = new FileZestInstallationState(Path.Combine(dir.Path, "m.json"));
        var writer = new FileZestInstallationConfigWriter(state, Path.Combine(dir.Path, "o.json"));

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            writer.WritePendingRestartAsync(new ZestInstallationWriteRequest
            {
                PersistenceProvider = "MongoDb",
                AuthMode = "CookieStub"
            }));
        Assert.Contains("ConnectionString", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void AddJsonFile_overlay_optional_loads_when_present()
    {
        using var dir = new TempDir();
        var dataDir = Path.Combine(dir.Path, "zest-data");
        Directory.CreateDirectory(dataDir);
        var overlay = Path.Combine(dataDir, "appsettings.Installation.json");
        File.WriteAllText(overlay, """
            {
              "Zest": {
                "Persistence": { "Provider": "Sqlite", "ConnectionStringName": "Zest" }
              },
              "ConnectionStrings": { "Zest": "Data Source=from-overlay.db" }
            }
            """);

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Zest:Persistence:Provider"] = "PostgreSql"
            })
            .AddZestInstallationOverlay(dir.Path, dataDir: dataDir)
            .Build();

        Assert.Equal("Sqlite", config["Zest:Persistence:Provider"]);
        Assert.Equal("Data Source=from-overlay.db", config["ConnectionStrings:Zest"]);
    }

    [Fact]
    public async Task Restart_completer_promotes_pending_restart_to_completed()
    {
        using var dir = new TempDir();
        var markerPath = Path.Combine(dir.Path, "zest-installation.json");
        var state = new FileZestInstallationState(markerPath);
        await state.WriteAsync(new ZestInstallationMarker
        {
            Status = ZestInstallationStatuses.PendingRestart,
            Source = ZestInstallationSource.Wizard,
            PersistenceProvider = "Sqlite"
        });

        var services = new ServiceCollection();
        services.AddSingleton<IZestInstallationState>(state);
        services.Configure<ZestPersistenceOptions>(o =>
        {
            o.Provider = ZestPersistenceProvider.Sqlite;
            o.ConnectionStringName = "Zest";
        });
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Zest"] = "Data Source=:memory:"
            })
            .Build());
        services.AddLogging();
        services.AddSingleton<ZestInstallationRestartCompleter>();

        await using var provider = services.BuildServiceProvider();
        var completer = provider.GetRequiredService<ZestInstallationRestartCompleter>();
        await completer.StartAsync(CancellationToken.None);

        var marker = await state.ReadAsync();
        Assert.NotNull(marker);
        Assert.Equal(ZestInstallationStatuses.Completed, marker.Status);
        Assert.True(marker.IsCompleted);
        Assert.Equal(ZestInstallationSource.Wizard, marker.Source);
    }

    [Fact]
    public void Dual_host_share_data_dir_and_overlay_name()
    {
        var admin = LoadHostJson("Web.Admin");
        var pub = LoadHostJson("Web.Public");
        Assert.Equal(admin["Zest:Installation:DataDir"], pub["Zest:Installation:DataDir"]);
        Assert.Equal(
            admin["Zest:Installation:OverlayFileName"],
            pub["Zest:Installation:OverlayFileName"]);
        Assert.Equal("appsettings.Installation.json", admin["Zest:Installation:OverlayFileName"]);
    }

    private static IConfiguration LoadHostJson(string hostFolder)
    {
        var path = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..", "..",
            $"codeislife.Zest.{hostFolder}",
            "appsettings.json"));
        Assert.True(File.Exists(path), $"Missing host appsettings: {path}");
        return new ConfigurationBuilder().AddJsonFile(path).Build();
    }

    private sealed class TempDir : IDisposable
    {
        public string Path { get; } = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            "zest-overlay-" + Guid.NewGuid().ToString("N"));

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
}
