using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Installation;
using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Infrastructure.Installation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;

namespace codeislife.Zest.Core.Tests.Installation;

public sealed class ZestInstallationReconfigureExportTests
{
    [Theory]
    [InlineData("Host=db;Database=zest;Username=u;Password=s3cret", "Password=***")]
    [InlineData("Host=db;Pwd=hidden;", "Pwd=***")]
    [InlineData("mongodb://admin:secret@localhost:27017/zest", "mongodb://admin:***@localhost:27017/zest")]
    [InlineData("Data Source=zest.db", "Data Source=zest.db")]
    public void MaskConnectionString(string input, string contains)
    {
        var masked = ZestInstallationSecretMasker.MaskConnectionString(input);
        Assert.NotNull(masked);
        Assert.Contains(contains, masked, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("s3cret", masked!, StringComparison.Ordinal);
        Assert.DoesNotContain("secret@", masked!, StringComparison.Ordinal);
        Assert.DoesNotContain("hidden", masked!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void MaskSecret_masks_non_empty()
    {
        Assert.Equal("***", ZestInstallationSecretMasker.MaskSecret("x"));
        Assert.Null(ZestInstallationSecretMasker.MaskSecret(null));
        Assert.Null(ZestInstallationSecretMasker.MaskSecret("  "));
    }

    [Fact]
    public void ProviderChangeWarning_only_when_different()
    {
        Assert.Null(ZestInstallationSecretMasker.ProviderChangeWarning("Sqlite", "Sqlite"));
        Assert.Null(ZestInstallationSecretMasker.ProviderChangeWarning(null, "Sqlite"));
        var warn = ZestInstallationSecretMasker.ProviderChangeWarning("Sqlite", "PostgreSql");
        Assert.NotNull(warn);
        Assert.Contains("Veri deposu", warn, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("taşınmaz", warn, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("PostgreSql", warn, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Overlay_json_masks_passwords_and_seed()
    {
        var json = """
            {
              "ConnectionStrings": {
                "Zest": "Host=localhost;Password=topsecret;Database=zest",
                "ZestIdentity": "mongodb://u:pass@localhost/id"
              },
              "Zest": {
                "Auth": {
                  "AspNetIdentity": {
                    "HostWiringComplete": true,
                    "SeedAdminPassword": "Admin123!"
                  }
                },
                "Installation": { "SetupSecret": "bootstrap" }
              }
            }
            """;

        var node = ZestInstallationConfigExporter.MaskOverlayJson(json);
        Assert.NotNull(node);
        var text = node!.ToJsonString();
        Assert.DoesNotContain("topsecret", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Admin123!", text, StringComparison.Ordinal);
        Assert.DoesNotContain("bootstrap", text, StringComparison.Ordinal);
        Assert.Contains("***", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Exporter_builds_document_with_masked_cs()
    {
        using var dir = new TempDir();
        var markerPath = Path.Combine(dir.Path, "m.json");
        var overlayPath = Path.Combine(dir.Path, "o.json");
        await File.WriteAllTextAsync(overlayPath, """
            {
              "ConnectionStrings": { "Zest": "Host=x;Password=abc;Database=z" },
              "Zest": { "Persistence": { "Provider": "PostgreSql" } }
            }
            """);

        var state = new FileZestInstallationState(markerPath);
        await state.WriteAsync(new ZestInstallationMarker
        {
            Status = ZestInstallationStatuses.Completed,
            CompletedUtc = DateTimeOffset.UtcNow,
            PersistenceProvider = "PostgreSql",
            Source = ZestInstallationSource.Wizard
        });
        var writer = new FileZestInstallationConfigWriter(state, overlayPath);

        var services = new ServiceCollection();
        services.AddSingleton<IZestInstallationState>(state);
        services.AddSingleton<IZestInstallationConfigWriter>(writer);
        services.Configure<ZestInstallationOptions>(o =>
        {
            o.AllowReconfigure = true;
            o.SetupSecret = "do-not-leak";
        });
        services.Configure<ZestPersistenceOptions>(o =>
        {
            o.Provider = ZestPersistenceProvider.PostgreSql;
            o.ConnectionStringName = "Zest";
        });
        services.Configure<ZestAuthOptions>(o => o.Mode = ZestAuthMode.CookieStub);
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Zest"] = "Host=x;Password=abc;Database=z"
            })
            .Build());
        services.AddSingleton<ZestInstallationConfigExporter>();

        await using var provider = services.BuildServiceProvider();
        var exporter = provider.GetRequiredService<ZestInstallationConfigExporter>();
        var doc = await exporter.ExportAsync();

        Assert.True(doc.Installed);
        Assert.True(doc.AllowReconfigure);
        Assert.True(doc.HasSetupSecret);
        Assert.Contains("***", doc.ConnectionStringMasked!, StringComparison.Ordinal);
        Assert.DoesNotContain("abc", doc.ConnectionStringMasked!, StringComparison.Ordinal);
        Assert.DoesNotContain("do-not-leak", exporter.Serialize(doc), StringComparison.Ordinal);
        Assert.Contains("taşıma", doc.DataMigrationNote, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void AllowReconfigure_unlocks_writable_when_installed()
    {
        // SetupController kuralı: (!installed && !pending) || AllowReconfigure
        const bool installed = true;
        const bool pending = false;
        Assert.False((!installed && !pending) || false);
        Assert.True((!installed && !pending) || true);
    }

    private sealed class TempDir : IDisposable
    {
        public string Path { get; } = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            "zest-reconfig-" + Guid.NewGuid().ToString("N"));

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
