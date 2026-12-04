using codeislife.Zest.Core.Installation;
using codeislife.Zest.Infrastructure.Installation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Xunit;

namespace codeislife.Zest.Core.Tests.Installation;

public sealed class ZestInstallationStateTests
{
    [Fact]
    public void Options_bind_from_configuration()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Zest:Installation:Mode"] = "Preconfigured",
                ["Zest:Installation:StatePath"] = "custom-marker.json",
                ["Zest:Installation:AllowReconfigure"] = "true",
                ["Zest:Installation:SetupSecret"] = "s3cret"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddZestInstallation(config);
        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<ZestInstallationOptions>>().Value;

        Assert.Equal(ZestInstallationMode.Preconfigured, options.Mode);
        Assert.Equal("custom-marker.json", options.StatePath);
        Assert.True(options.AllowReconfigure);
        Assert.Equal("s3cret", options.SetupSecret);
    }

    [Fact]
    public void Options_defaults_interactive_marker_path()
    {
        var services = new ServiceCollection();
        services.AddZestInstallation(configuration: null);
        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<ZestInstallationOptions>>().Value;

        Assert.Equal(ZestInstallationMode.Interactive, options.Mode);
        Assert.Equal("zest-installation.json", options.StatePath);
        Assert.Equal(ZestInstallationOptions.DefaultDataDir, options.DataDir);
        Assert.Equal(ZestInstallationOptions.DefaultOverlayFileName, options.OverlayFileName);
        Assert.False(options.AllowReconfigure);
        Assert.True(string.IsNullOrEmpty(options.SetupSecret));
    }

    [Fact]
    public async Task Read_returns_null_when_marker_missing()
    {
        using var dir = new TempDir();
        var state = new FileZestInstallationState(Path.Combine(dir.Path, "missing.json"));
        Assert.Null(await state.ReadAsync());
        Assert.False(await state.IsInstalledAsync());
    }

    [Fact]
    public async Task Write_then_read_roundtrips_marker()
    {
        using var dir = new TempDir();
        var path = Path.Combine(dir.Path, "zest-installation.json");
        var state = new FileZestInstallationState(path);

        var marker = new ZestInstallationMarker
        {
            Version = 1,
            Status = "completed",
            CompletedUtc = new DateTimeOffset(2026, 12, 4, 18, 0, 0, TimeSpan.Zero),
            PersistenceProvider = "PostgreSql",
            IdentityStore = "Relational",
            AuthMode = "AspNetIdentity",
            RecipeApplied = "baseline",
            Source = ZestInstallationSource.Wizard
        };

        await state.WriteAsync(marker);

        Assert.True(File.Exists(path));
        var read = await state.ReadAsync();
        Assert.NotNull(read);
        Assert.Equal(1, read.Version);
        Assert.Equal("completed", read.Status);
        Assert.Equal(marker.CompletedUtc, read.CompletedUtc);
        Assert.Equal("PostgreSql", read.PersistenceProvider);
        Assert.Equal("Relational", read.IdentityStore);
        Assert.Equal("AspNetIdentity", read.AuthMode);
        Assert.Equal("baseline", read.RecipeApplied);
        Assert.Equal(ZestInstallationSource.Wizard, read.Source);
        Assert.True(read.IsCompleted);
        Assert.True(await state.IsInstalledAsync());
    }

    [Fact]
    public void Marker_IsCompleted_with_completedUtc_only()
    {
        var marker = new ZestInstallationMarker
        {
            CompletedUtc = DateTimeOffset.UtcNow,
            Source = ZestInstallationSource.Preconfigured
        };
        Assert.True(marker.IsCompleted);
    }

    [Fact]
    public async Task AddZestInstallation_resolves_state_against_data_dir()
    {
        using var dir = new TempDir();
        var dataDir = Path.Combine(dir.Path, "shared-data");
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Zest:Installation:DataDir"] = dataDir,
                ["Zest:Installation:StatePath"] = "zest-installation.json"
            })
            .Build();

        var services = new ServiceCollection();
        services.AddSingleton<IHostEnvironment>(new FakeHostEnvironment(dir.Path));
        services.AddZestInstallation(config);

        using var provider = services.BuildServiceProvider();
        var state = provider.GetRequiredService<IZestInstallationState>();
        Assert.Equal(
            Path.GetFullPath(Path.Combine(dataDir, "zest-installation.json")),
            state.ResolvedPath);

        await state.WriteAsync(new ZestInstallationMarker
        {
            Status = "completed",
            CompletedUtc = DateTimeOffset.UtcNow,
            Source = ZestInstallationSource.Preconfigured
        });
        Assert.True(await state.IsInstalledAsync());
    }

    private sealed class TempDir : IDisposable
    {
        public string Path { get; } = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            "zest-install-" + Guid.NewGuid().ToString("N"));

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
