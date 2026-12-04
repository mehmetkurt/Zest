using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Installation;
using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Core.Recipes;
using codeislife.Zest.Infrastructure.Installation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Xunit;

namespace codeislife.Zest.Core.Tests.Installation;

/// <summary>
/// Faz 7 — marker/options/geçersiz kombinasyon + preconfigured/wizard overlay sync.
/// </summary>
public sealed class ZestInstallationFaz7SyncTests
{
    [Fact]
    public void Options_bind_data_dir_and_overlay_filename()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Zest:Installation:DataDir"] = "/var/zest-data",
                ["Zest:Installation:OverlayFileName"] = "runtime.Installation.json",
                ["Zest:Installation:Mode"] = "Interactive"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddZestInstallation(config);
        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<ZestInstallationOptions>>().Value;

        Assert.Equal("/var/zest-data", options.DataDir);
        Assert.Equal("runtime.Installation.json", options.OverlayFileName);
        Assert.Equal(ZestInstallationMode.Interactive, options.Mode);
    }

    [Fact]
    public async Task Marker_roundtrip_includes_pending_recipe()
    {
        using var dir = new TempDir();
        var state = new FileZestInstallationState(Path.Combine(dir.Path, "m.json"));
        await state.WriteAsync(new ZestInstallationMarker
        {
            Status = ZestInstallationStatuses.PendingRestart,
            PersistenceProvider = "Sqlite",
            PendingRecipe = "baseline",
            Source = ZestInstallationSource.Wizard
        });

        var read = await state.ReadAsync();
        Assert.NotNull(read);
        Assert.Equal("baseline", read.PendingRecipe);
        Assert.Null(read.RecipeApplied);
        Assert.False(read.IsCompleted);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Oracle")]
    public async Task Writer_rejects_invalid_persistence_provider(string? provider)
    {
        using var dir = new TempDir();
        var writer = new FileZestInstallationConfigWriter(
            new FileZestInstallationState(Path.Combine(dir.Path, "m.json")),
            Path.Combine(dir.Path, "o.json"));

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            writer.WritePendingRestartAsync(new ZestInstallationWriteRequest
            {
                PersistenceProvider = provider,
                AuthMode = "CookieStub"
            }));
        Assert.Contains("persistenceProvider", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Writer_rejects_unknown_auth_mode()
    {
        using var dir = new TempDir();
        var writer = new FileZestInstallationConfigWriter(
            new FileZestInstallationState(Path.Combine(dir.Path, "m.json")),
            Path.Combine(dir.Path, "o.json"));

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            writer.WritePendingRestartAsync(new ZestInstallationWriteRequest
            {
                PersistenceProvider = "Sqlite",
                AuthMode = "Ldap"
            }));
        Assert.Contains("authMode", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Writer_rejects_unknown_identity_store()
    {
        using var dir = new TempDir();
        var writer = new FileZestInstallationConfigWriter(
            new FileZestInstallationState(Path.Combine(dir.Path, "m.json")),
            Path.Combine(dir.Path, "o.json"));

        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            writer.WritePendingRestartAsync(new ZestInstallationWriteRequest
            {
                PersistenceProvider = "Sqlite",
                AuthMode = "AspNetIdentity",
                IdentityStore = "Redis"
            }));
        Assert.Contains("identityStore", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Integration_wizard_write_overlay_then_restart_and_recipe()
    {
        using var dir = new TempDir();
        var markerPath = Path.Combine(dir.Path, "zest-installation.json");
        var overlayPath = Path.Combine(dir.Path, "appsettings.Installation.json");
        var state = new FileZestInstallationState(markerPath);
        var writer = new FileZestInstallationConfigWriter(state, overlayPath);

        var marker = await writer.WritePendingRestartAsync(new ZestInstallationWriteRequest
        {
            PersistenceProvider = "Sqlite",
            ConnectionString = "Data Source=wizard-temp.db",
            AuthMode = "CookieStub",
            ApplyRecipe = true,
            RecipeName = "baseline"
        });

        Assert.Equal(ZestInstallationStatuses.PendingRestart, marker.Status);
        Assert.Equal("baseline", marker.PendingRecipe);
        Assert.True(File.Exists(overlayPath));

        var loaded = new ConfigurationBuilder()
            .AddJsonFile(overlayPath, optional: false)
            .Build();
        Assert.Equal("Sqlite", loaded["Zest:Persistence:Provider"]);
        Assert.Equal("Data Source=wizard-temp.db", loaded["ConnectionStrings:Zest"]);
        Assert.Equal("CookieStub", loaded["Zest:Auth:Mode"]);

        var fake = new FakeExecutor();
        var services = new ServiceCollection();
        services.AddSingleton<IZestInstallationState>(state);
        services.Configure<ZestPersistenceOptions>(o =>
        {
            o.Provider = ZestPersistenceProvider.Sqlite;
            o.ConnectionStringName = "Zest";
        });
        services.Configure<ZestAuthOptions>(o => o.Mode = ZestAuthMode.CookieStub);
        services.AddSingleton<IConfiguration>(loaded);
        services.AddLogging();
        services.AddSingleton<IZestRecipeExecutor>(fake);
        services.AddSingleton<ZestInstallationRestartCompleter>();
        services.AddSingleton<ZestInstallationPendingRecipeHook>();

        await using var provider = services.BuildServiceProvider();
        await provider.GetRequiredService<ZestInstallationRestartCompleter>()
            .StartAsync(CancellationToken.None);
        await provider.GetRequiredService<ZestInstallationPendingRecipeHook>()
            .StartAsync(CancellationToken.None);

        var final = await state.ReadAsync();
        Assert.NotNull(final);
        Assert.True(final.IsCompleted);
        Assert.Equal("baseline", final.RecipeApplied);
        Assert.Null(final.PendingRecipe);
        Assert.Equal(["baseline"], fake.Calls);
        Assert.False(ZestInstallationGateEvaluator.IsGateActive(
            ZestInstallationMode.Interactive,
            envCompleted: false,
            markerCompleted: final.IsCompleted));
    }

    [Fact]
    public async Task Integration_preconfigured_boot_closes_gate()
    {
        using var dir = new TempDir();
        var state = new FileZestInstallationState(Path.Combine(dir.Path, "m.json"));
        var services = new ServiceCollection();
        services.AddSingleton<IZestInstallationState>(state);
        services.Configure<ZestInstallationOptions>(o => o.Mode = ZestInstallationMode.Preconfigured);
        services.Configure<ZestPersistenceOptions>(o =>
        {
            o.Provider = ZestPersistenceProvider.Sqlite;
            o.ConnectionStringName = "Zest";
        });
        services.Configure<ZestAuthOptions>(o => o.Mode = ZestAuthMode.CookieStub);
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Zest"] = "Data Source=:memory:"
            })
            .Build());
        services.AddLogging();
        services.AddSingleton<ZestPreconfiguredInstallationBootstrap>();

        await using var provider = services.BuildServiceProvider();
        await provider.GetRequiredService<ZestPreconfiguredInstallationBootstrap>()
            .StartAsync(CancellationToken.None);

        Assert.True(await state.IsInstalledAsync());
        Assert.False(ZestInstallationGateEvaluator.IsGateActive(
            ZestInstallationMode.Preconfigured,
            envCompleted: false,
            markerCompleted: true));
    }

    [Fact]
    public void Success_criteria_recipe_default_not_blind()
    {
        // D4: ApplyRecipe varsayılan false; ApplyOnStartup boş = no-op.
        var request = new ZestInstallationWriteRequest();
        Assert.False(request.ApplyRecipe);
        Assert.Empty(new ZestRecipeOptions().ApplyOnStartup);
    }

    private sealed class FakeExecutor : IZestRecipeExecutor
    {
        public List<string> Calls { get; } = [];

        public Task<ZestRecipeExecutionResult> ExecuteAsync(
            string recipeName,
            CancellationToken cancellationToken = default)
        {
            Calls.Add(recipeName);
            return Task.FromResult(new ZestRecipeExecutionResult
            {
                RecipeName = recipeName,
                Succeeded = true,
                ActiveThemeId = "Zest.Theme.Harbor"
            });
        }
    }

    private sealed class TempDir : IDisposable
    {
        public string Path { get; } = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            "zest-faz7-" + Guid.NewGuid().ToString("N"));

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
