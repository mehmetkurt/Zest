using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Installation;
using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Infrastructure.Installation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Xunit;

namespace codeislife.Zest.Core.Tests.Installation;

public sealed class ZestPreconfiguredBootstrapTests
{
    [Fact]
    public void Evaluator_interactive_without_env_is_noop()
    {
        var d = ZestPreconfiguredBootstrapEvaluator.Evaluate(
            ZestInstallationMode.Interactive,
            envCompleted: false,
            existing: null,
            hasValidPersistenceConfig: true);
        Assert.Equal(ZestPreconfiguredBootstrapAction.None, d.Action);
    }

    [Fact]
    public void Evaluator_preconfigured_with_valid_config_writes()
    {
        var d = ZestPreconfiguredBootstrapEvaluator.Evaluate(
            ZestInstallationMode.Preconfigured,
            envCompleted: false,
            existing: null,
            hasValidPersistenceConfig: true);
        Assert.Equal(ZestPreconfiguredBootstrapAction.WriteCompleted, d.Action);
    }

    [Fact]
    public void Evaluator_env_flag_writes_even_if_interactive()
    {
        var d = ZestPreconfiguredBootstrapEvaluator.Evaluate(
            ZestInstallationMode.Interactive,
            envCompleted: true,
            existing: null,
            hasValidPersistenceConfig: true);
        Assert.Equal(ZestPreconfiguredBootstrapAction.WriteCompleted, d.Action);
    }

    [Fact]
    public void Evaluator_already_completed_is_noop()
    {
        var d = ZestPreconfiguredBootstrapEvaluator.Evaluate(
            ZestInstallationMode.Preconfigured,
            envCompleted: true,
            existing: new ZestInstallationMarker
            {
                Status = "completed",
                CompletedUtc = DateTimeOffset.UtcNow
            },
            hasValidPersistenceConfig: true);
        Assert.Equal(ZestPreconfiguredBootstrapAction.None, d.Action);
    }

    [Fact]
    public void Evaluator_preconfigured_without_cs_fails()
    {
        var d = ZestPreconfiguredBootstrapEvaluator.Evaluate(
            ZestInstallationMode.Preconfigured,
            envCompleted: false,
            existing: null,
            hasValidPersistenceConfig: false);
        Assert.Equal(ZestPreconfiguredBootstrapAction.Fail, d.Action);
        Assert.Contains("ConnectionStrings", d.Error!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Evaluator_pending_restart_contradiction_fails()
    {
        var d = ZestPreconfiguredBootstrapEvaluator.Evaluate(
            ZestInstallationMode.Preconfigured,
            envCompleted: false,
            existing: new ZestInstallationMarker { Status = "pending-restart" },
            hasValidPersistenceConfig: true);
        Assert.Equal(ZestPreconfiguredBootstrapAction.Fail, d.Action);
        Assert.Contains("pending-restart", d.Error!, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("1", true)]
    [InlineData("true", true)]
    [InlineData("YES", true)]
    [InlineData("0", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Env_flag_parse(string? value, bool expected)
        => Assert.Equal(expected, ZestInstallationEnv.IsCompletedFlag(value));

    [Fact]
    public void HasValidPersistence_sqlite_without_cs_ok()
    {
        var opts = new ZestPersistenceOptions { Provider = ZestPersistenceProvider.Sqlite };
        Assert.True(ZestPreconfiguredInstallationBootstrap.HasValidPersistenceConfig(opts, configuration: null));
    }

    [Fact]
    public void HasValidPersistence_postgres_requires_cs()
    {
        var opts = new ZestPersistenceOptions { Provider = ZestPersistenceProvider.PostgreSql };
        Assert.False(ZestPreconfiguredInstallationBootstrap.HasValidPersistenceConfig(opts, configuration: null));

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Zest"] = "Host=localhost;Database=zest;Username=zest;Password=zest"
            })
            .Build();
        Assert.True(ZestPreconfiguredInstallationBootstrap.HasValidPersistenceConfig(opts, config));
    }

    [Fact]
    public async Task Bootstrap_writes_completed_marker_for_preconfigured()
    {
        using var dir = new TempDir();
        var markerPath = Path.Combine(dir.Path, "zest-installation.json");
        var state = new FileZestInstallationState(markerPath);

        var services = new ServiceCollection();
        services.AddSingleton<IHostEnvironment>(new FakeHostEnvironment(dir.Path));
        services.AddSingleton(state);
        services.AddSingleton<IZestInstallationState>(state);
        services.Configure<ZestInstallationOptions>(o =>
        {
            o.Mode = ZestInstallationMode.Preconfigured;
            o.StatePath = "zest-installation.json";
        });
        services.Configure<ZestPersistenceOptions>(o =>
        {
            o.Provider = ZestPersistenceProvider.Sqlite;
            o.ConnectionStringName = "Zest";
        });
        services.Configure<ZestAuthOptions>(o =>
        {
            o.Mode = ZestAuthMode.CookieStub;
            o.IdentityStore = ZestIdentityStoreKind.Relational;
        });
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Zest"] = "Data Source=:memory:"
            })
            .Build());
        services.AddLogging();
        services.AddSingleton<ZestPreconfiguredInstallationBootstrap>();

        await using var provider = services.BuildServiceProvider();
        var bootstrap = provider.GetRequiredService<ZestPreconfiguredInstallationBootstrap>();

        await bootstrap.StartAsync(CancellationToken.None);

        Assert.True(await state.IsInstalledAsync());
        var marker = await state.ReadAsync();
        Assert.NotNull(marker);
        Assert.Equal("completed", marker.Status);
        Assert.Equal(ZestInstallationSource.Preconfigured, marker.Source);
        Assert.Equal("Sqlite", marker.PersistenceProvider);
        Assert.Equal("CookieStub", marker.AuthMode);
    }

    [Fact]
    public async Task Bootstrap_interactive_without_env_skips_write()
    {
        using var dir = new TempDir();
        var markerPath = Path.Combine(dir.Path, "zest-installation.json");
        var state = new FileZestInstallationState(markerPath);

        var services = new ServiceCollection();
        services.AddSingleton(state);
        services.AddSingleton<IZestInstallationState>(state);
        services.Configure<ZestInstallationOptions>(o => o.Mode = ZestInstallationMode.Interactive);
        services.Configure<ZestPersistenceOptions>(o => o.Provider = ZestPersistenceProvider.Sqlite);
        services.AddSingleton<IConfiguration>(new ConfigurationBuilder().Build());
        services.AddLogging();
        services.AddSingleton<ZestPreconfiguredInstallationBootstrap>();
        await using var provider = services.BuildServiceProvider();
        var bootstrap = provider.GetRequiredService<ZestPreconfiguredInstallationBootstrap>();

        await bootstrap.StartAsync(CancellationToken.None);
        Assert.False(await state.IsInstalledAsync());
        Assert.False(File.Exists(markerPath));
    }

    [Fact]
    public void Dual_host_appsettings_share_installation_mode_and_cs()
    {
        var admin = LoadHostJson("Web.Admin");
        var pub = LoadHostJson("Web.Public");

        Assert.Equal(admin["Zest:Installation:Mode"], pub["Zest:Installation:Mode"]);
        Assert.Equal(admin["Zest:Installation:StatePath"], pub["Zest:Installation:StatePath"]);
        Assert.Equal(admin["Zest:Persistence:Provider"], pub["Zest:Persistence:Provider"]);
        Assert.Equal(admin["ConnectionStrings:Zest"], pub["ConnectionStrings:Zest"]);
        Assert.False(string.IsNullOrWhiteSpace(admin["ConnectionStrings:Zest"]));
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
            "zest-preconfig-" + Guid.NewGuid().ToString("N"));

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

    private sealed class FakeHostEnvironment(string contentRoot) : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;
        public string ApplicationName { get; set; } = "Zest.Tests";
        public string ContentRootPath { get; set; } = contentRoot;
        public IFileProvider ContentRootFileProvider { get; set; } =
            new PhysicalFileProvider(contentRoot);
    }
}
