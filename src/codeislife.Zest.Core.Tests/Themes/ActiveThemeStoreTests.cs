using codeislife.Zest.Core.Themes;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Infrastructure.Persistence;
using codeislife.Zest.Infrastructure.Persistence.Repositories;
using codeislife.Zest.Infrastructure.Themes;
using codeislife.Zest.Theme.Default;
using codeislife.Zest.Theme.Harbor;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Themes;

public sealed class ActiveThemeStoreTests
{
    [Fact]
    public void InMemory_store_roundtrips_active_theme_id()
    {
        var store = new InMemoryActiveThemeStore();
        Assert.Null(store.GetActiveThemeId());

        store.SetActiveThemeId("Zest.Theme.Harbor");
        Assert.Equal("Zest.Theme.Harbor", store.GetActiveThemeId());
    }

    [Fact]
    public void Registry_SetActive_persists_and_ActiveZestTheme_follows()
    {
        var services = new ServiceCollection();
        services.AddZestThemes();
        services.AddZestThemesFromAssemblies(typeof(HarborZestTheme).Assembly);
        using var provider = services.BuildServiceProvider();

        var store = provider.GetRequiredService<IActiveThemeStore>();
        var registry = provider.GetRequiredService<IZestThemeRegistry>();
        var theme = provider.GetRequiredService<IZestTheme>();

        Assert.Equal("Zest.Theme.Default", registry.ActiveThemeId);
        Assert.Equal("Zest.Theme.Default", store.GetActiveThemeId());

        registry.SetActive("Zest.Theme.Harbor");

        Assert.Equal("Zest.Theme.Harbor", store.GetActiveThemeId());
        Assert.Equal("Zest.Theme.Harbor", registry.ActiveThemeId);
        Assert.Equal("Zest.Theme.Harbor", theme.Manifest.Id);
    }

    [Fact]
    public void Registry_prefers_shared_store_so_Public_sees_Admin_SetActive()
    {
        // Paylaşılan kalıcılık (prod: EF SQLite zest.shared.db) — cookie değil.
        var shared = new InMemoryActiveThemeStore();

        var admin = new ZestThemeRegistry(new PassThroughThemeActivationValidator(), shared);
        admin.Register(new DefaultZestTheme());
        admin.Register(new HarborZestTheme());
        admin.SetActive("Zest.Theme.Default");
        admin.SetActive("Zest.Theme.Harbor");

        // Ayrı Public registry — önce Default ile ayağa kalkmış; Admin sonra store'a Harbor yazmış.
        var publicHost = new ZestThemeRegistry(new PassThroughThemeActivationValidator(), shared);
        publicHost.Register(new DefaultZestTheme());
        publicHost.Register(new HarborZestTheme());
        publicHost.SetActive("Zest.Theme.Default");
        // Admin Activate (yukarıdaki SetActive Harbor) sonrası store’u yeniden Harbor yap:
        shared.SetActiveThemeId("Zest.Theme.Harbor");

        Assert.Equal("Zest.Theme.Harbor", shared.GetActiveThemeId());
        Assert.Equal("Zest.Theme.Harbor", publicHost.ActiveThemeId);
        Assert.Equal("Zest.Theme.Harbor", publicHost.GetActiveTheme().Manifest.Id);

        var html = new DefaultThemePageRenderer()
            .Render(publicHost.GetActiveTheme(), DefaultThemeZoneContent.Build(publicHost.GetActiveTheme()));
        Assert.Contains("data-theme-id=\"Zest.Theme.Harbor\"", html, StringComparison.Ordinal);
        Assert.Contains("/_content/codeislife.Zest.Theme.Harbor/public/css/theme.css", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Ef_store_survives_new_context_and_feeds_second_registry()
    {
        await using var harness = await SqliteActiveThemeHarness.CreateAsync();

        {
            var store = harness.Services.GetRequiredService<IActiveThemeStore>();
            Assert.IsType<EfActiveThemeStore>(store);
            store.SetActiveThemeId("Zest.Theme.UstaYapi");
            Assert.Equal("Zest.Theme.UstaYapi", store.GetActiveThemeId());
        }

        // Yeni store örneği — aynı SQLite (Admin→Public restart-free)
        {
            var store = new EfActiveThemeStore(
                harness.Services.GetRequiredService<IDbContextFactory<ZestDbContext>>());
            Assert.Equal("Zest.Theme.UstaYapi", store.GetActiveThemeId());

            var registry = new ZestThemeRegistry(new PassThroughThemeActivationValidator(), store);
            registry.Register(new DefaultZestTheme());
            registry.Register(new HarborZestTheme());
            // UstaYapi kayıtlı değilse store değeri yok sayılır → bellek gerekir
            registry.SetActive("Zest.Theme.Default");
            store.SetActiveThemeId("Zest.Theme.Harbor");
            Assert.Equal("Zest.Theme.Harbor", registry.ActiveThemeId);
        }
    }

    [Fact]
    public async Task SeedActiveTheme_writes_default_when_store_empty_and_preserves_existing()
    {
        await using var harness = await SqliteActiveThemeHarness.CreateAsync();
        var store = harness.Services.GetRequiredService<IActiveThemeStore>();
        Assert.Null(store.GetActiveThemeId());

        ZestDbInitializer.SeedActiveTheme(store, harness.Services);
        Assert.Equal("Zest.Theme.Default", store.GetActiveThemeId());

        store.SetActiveThemeId("Zest.Theme.Harbor");
        ZestDbInitializer.SeedActiveTheme(store, harness.Services);
        Assert.Equal("Zest.Theme.Harbor", store.GetActiveThemeId());
    }

    private sealed class SqliteActiveThemeHarness : IAsyncDisposable
    {
        private readonly SqliteConnection _keepAlive;
        public required ServiceProvider Services { get; init; }

        private SqliteActiveThemeHarness(SqliteConnection keepAlive) => _keepAlive = keepAlive;

        public static async Task<SqliteActiveThemeHarness> CreateAsync()
        {
            var keepAlive = new SqliteConnection("Data Source=:memory:");
            await keepAlive.OpenAsync();

            var services = new ServiceCollection();
            services.AddLogging();
            services.AddZestThemes();
            services.AddDbContextFactory<ZestDbContext>(options =>
                options.UseZestSqlite(keepAlive));
            services.AddSingleton<IActiveThemeStore, EfActiveThemeStore>();

            var provider = services.BuildServiceProvider();
            var factory = provider.GetRequiredService<IDbContextFactory<ZestDbContext>>();
            await using (var db = await factory.CreateDbContextAsync())
            {
                await db.Database.MigrateAsync();
            }

            return new SqliteActiveThemeHarness(keepAlive) { Services = provider };
        }

        public async ValueTask DisposeAsync()
        {
            await Services.DisposeAsync();
            await _keepAlive.DisposeAsync();
        }
    }
}
