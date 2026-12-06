using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Forms;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Updates;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Domain.ContentTypes;
using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Domain.Media;
using codeislife.Zest.Domain.Themes;
using codeislife.Zest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using codeislife.Zest.Core.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MysticMind.PostgresEmbed;
using Xunit;

namespace codeislife.Zest.Core.Tests.Persistence;

/// <summary>Phase 9 madde 8 — PostgreSQL CMS smoke (embedded; Docker gerekmez).</summary>
public sealed class PostgresPersistenceTests
{
    [Fact]
    public async Task Pages_forms_ledger_survive_migrate_and_reload()
    {
        await using var harness = await PostgresHarness.CreateAsync();

        var pageId = Guid.Empty;
        var formId = Guid.Empty;

        {
            var pages = harness.Services.GetRequiredService<IDynamicPageRepository>();
            var forms = harness.Services.GetRequiredService<IFormDefinitionRepository>();
            var media = harness.Services.GetRequiredService<IMediaAssetRepository>();
            var ledger = harness.Services.GetRequiredService<IMigrationLedger>();
            var themes = harness.Services.GetRequiredService<IActiveThemeStore>();

            var page = DynamicPage.Create("Pg Smoke", "pg-smoke");
            page.SaveDraft("Pg Smoke", "pg-smoke", BuildCanvas("heading", "{\"t\":1}"));
            page.Publish("v1");
            await pages.AddAsync(page);
            pageId = page.Id;

            var form = FormDefinition.Create(
                "Pg Form",
                "pg-form",
                fields: [FormField.Create("name", "Ad", FormFieldType.Text, required: true)]);
            await forms.AddAsync(form);
            formId = form.Id;

            await media.AddAsync(MediaAsset.Create("a.png", "image/png", 4, title: "A"));
            await ledger.RecordAsync("pg.smoke.001", "0.1.0");
            themes.SetActiveThemeId("Zest.Theme.Default");
        }

        {
            var pages = harness.Services.GetRequiredService<IDynamicPageRepository>();
            var forms = harness.Services.GetRequiredService<IFormDefinitionRepository>();
            var ledger = harness.Services.GetRequiredService<IMigrationLedger>();
            var themes = harness.Services.GetRequiredService<IActiveThemeStore>();

            var page = await pages.GetByIdAsync(pageId);
            Assert.NotNull(page);
            Assert.Equal("pg-smoke", page!.Slug);
            Assert.NotNull(page.Live);
            Assert.Single(page.Revisions);

            Assert.NotNull(await forms.GetByIdAsync(formId));
            Assert.True(await ledger.HasAsync("pg.smoke.001"));
            Assert.Equal("Zest.Theme.Default", themes.GetActiveThemeId());

            var factory = harness.Services.GetRequiredService<IDbContextFactory<ZestDbContext>>();
            await using var db = await factory.CreateDbContextAsync();
            Assert.Equal("Npgsql.EntityFrameworkCore.PostgreSQL", db.Database.ProviderName);
        }
    }

    [Fact]
    public async Task Initializer_seeds_home_on_postgres()
    {
        await using var harness = await PostgresHarness.CreateAsync(runInitializer: true);
        var pages = harness.Services.GetRequiredService<IDynamicPageRepository>();
        var home = await pages.GetBySlugAsync("home");
        Assert.NotNull(home);
        Assert.NotNull(home!.Live);
    }

    private static PageCanvas BuildCanvas(string type, string config)
    {
        var canvas = new PageCanvas();
        var row = new PageRow();
        var cell = new PageCell { Span = 12 };
        cell.Widgets.Add(new PageWidget { Type = type, ConfigJson = config });
        row.Cells.Add(cell);
        canvas.Rows.Add(row);
        return canvas;
    }

    private sealed class PostgresHarness : IAsyncDisposable
    {
        private readonly PgServer _server;
        public required ServiceProvider Services { get; init; }

        private PostgresHarness(PgServer server) => _server = server;

        public static async Task<PostgresHarness> CreateAsync(bool runInitializer = false)
        {
            var server = new PgServer("17");
            await server.StartAsync().ConfigureAwait(false);

            // Trust auth; create dedicated DB for isolation.
            var adminCs = server.ConnectionString;
            await using (var admin = new Npgsql.NpgsqlConnection(adminCs))
            {
                await admin.OpenAsync().ConfigureAwait(false);
                await using var cmd = new Npgsql.NpgsqlCommand(
                    "SELECT 1 FROM pg_database WHERE datname = 'zest_pg_smoke'",
                    admin);
                var exists = await cmd.ExecuteScalarAsync().ConfigureAwait(false);
                if (exists is null)
                {
                    await using var create = new Npgsql.NpgsqlCommand(
                        "CREATE DATABASE zest_pg_smoke",
                        admin);
                    await create.ExecuteNonQueryAsync().ConfigureAwait(false);
                }
            }

            var builder = new Npgsql.NpgsqlConnectionStringBuilder(adminCs)
            {
                Database = "zest_pg_smoke"
            };
            var cs = builder.ConnectionString;

            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Zest:Persistence:Provider"] = "PostgreSql",
                    ["ConnectionStrings:Zest"] = cs
                })
                .Build();

            var services = new ServiceCollection();
            services.AddLogging();
            services.AddZestPersistence(config);

            var provider = services.BuildServiceProvider();
            var factory = provider.GetRequiredService<IDbContextFactory<ZestDbContext>>();
            await using (var db = await factory.CreateDbContextAsync().ConfigureAwait(false))
            {
                await db.Database.MigrateAsync().ConfigureAwait(false);
            }

            if (runInitializer)
            {
                var initializer = new ZestDbInitializer(
                    provider.GetRequiredService<IServiceScopeFactory>(),
                    Options.Create(new ZestMigrationOptions { RunMigrationsOnStartup = true, MigratorHostId = "" }),
                    Options.Create(new ZestSharedCmsOptions { HostId = "Admin" }),
                    provider.GetRequiredService<ILogger<ZestDbInitializer>>());
                await initializer.StartAsync(CancellationToken.None).ConfigureAwait(false);
            }

            return new PostgresHarness(server) { Services = provider };
        }

        public async ValueTask DisposeAsync()
        {
            await Services.DisposeAsync().ConfigureAwait(false);
            await _server.DisposeAsync().ConfigureAwait(false);
        }
    }
}
