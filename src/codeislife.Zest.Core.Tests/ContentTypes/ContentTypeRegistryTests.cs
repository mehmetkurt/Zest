using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Domain.ContentTypes;
using codeislife.Zest.Infrastructure.ContentTypes;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Infrastructure.Persistence;
using codeislife.Zest.Infrastructure.Persistence.Repositories;
using codeislife.Zest.Modules.Contents.ContentTypes;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using codeislife.Zest.Core.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using Xunit;

namespace codeislife.Zest.Core.Tests.ContentTypes;

public sealed class ContentTypeRegistryTests
{
    [Fact]
    public void Create_normalizes_alias_and_rejects_duplicate_field_keys()
    {
        var type = ContentTypeDefinition.Create(
            " Blog Post ",
            "Blog",
            fields:
            [
                ContentTypeField.Create("title", "Başlık", ContentTypeFieldKind.Text, required: true),
                ContentTypeField.Create("body", "Gövde", ContentTypeFieldKind.RichText)
            ]);

        Assert.Equal("blog-post", type.Alias);
        Assert.Equal(2, type.Fields.Count);

        Assert.Throws<ArgumentException>(() => ContentTypeDefinition.Create(
            "x",
            "X",
            fields:
            [
                ContentTypeField.Create("title", "A"),
                ContentTypeField.Create("title", "B")
            ]));
    }

    [Fact]
    public async Task Registry_lists_seed_types_and_registers_custom()
    {
        await using var harness = await SqliteHarness.CreateAsync(runInitializer: true);
        var registry = harness.Services.GetRequiredService<IContentTypeRegistry>();

        var seeded = await registry.ListAsync();
        Assert.Contains(seeded, t => t.Alias == "page" && t.UsesCanvas && t.IsSystem);
        Assert.Contains(seeded, t => t.Alias == ZestCatalogAliases.Article && t.Fields.Count == 6 && t.IsSystem);

        Assert.Contains(seeded, t => t.Alias == ZestCatalogAliases.Product && t.IsSystem);
        Assert.Contains(seeded, t => t.Alias == ZestCatalogAliases.ProductCategory && t.IsSystem);
        Assert.Contains(seeded, t => t.Alias == ZestCatalogAliases.Project && t.IsSystem);

        var created = await registry.RegisterAsync(
            "gadget",
            "Gadget",
            description: "Özel tip",
            usesCanvas: false,
            fields:
            [
                new ContentTypeFieldInput
                {
                    Key = "sku",
                    Label = "SKU",
                    FieldKind = ContentTypeFieldKind.Text,
                    Required = true,
                    SortOrder = 1
                }
            ]);

        Assert.Equal("gadget", created.Alias);
        Assert.False(created.IsSystem);
        Assert.Single(created.Fields);

        var byAlias = await registry.GetByAliasAsync("gadget");
        Assert.NotNull(byAlias);
        Assert.Equal(created.Id, byAlias!.Id);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            registry.RegisterAsync("gadget", "Tekrar"));
    }

    [Fact]
    public async Task Content_types_survive_new_context()
    {
        await using var harness = await SqliteHarness.CreateAsync();
        var repo = harness.Services.GetRequiredService<IContentTypeRepository>();

        var seed = ContentTypeDefinition.Create(
            "note",
            "Not",
            fields: [ContentTypeField.Create("text", "Metin")]);
        await repo.AddAsync(seed);

        var again = await repo.GetByAliasAsync("note");
        Assert.NotNull(again);
        Assert.Equal(seed.Id, again!.Id);
        Assert.Single(again.Fields);
        Assert.Equal("text", again.Fields[0].Key);
    }

    private sealed class SqliteHarness : IAsyncDisposable
    {
        private readonly SqliteConnection _keepAlive;
        public required ServiceProvider Services { get; init; }

        private SqliteHarness(SqliteConnection keepAlive) => _keepAlive = keepAlive;

        public static async Task<SqliteHarness> CreateAsync(bool runInitializer = false)
        {
            var keepAlive = new SqliteConnection("Data Source=:memory:");
            await keepAlive.OpenAsync();

            var services = new ServiceCollection();
            services.AddLogging();
            services.AddZestInfrastructureStubs(includeInMemoryLedger: false);
            services.AddDbContextFactory<ZestDbContext>(options =>
                options.UseZestSqlite(keepAlive));
            services.AddSingleton<IContentTypeRepository, EfContentTypeRepository>();
            services.AddSingleton<IContentTypeRegistry, ContentTypeRegistry>();
            services.AddSingleton<ICatalogEntryRepository, EfCatalogEntryRepository>();
            services.AddSingleton<ICatalogStore, CatalogStore>();
            services.AddSingleton<Domain.Contents.IDynamicPageRepository, EfDynamicPageRepository>();
            services.AddSingleton<Domain.Forms.IFormDefinitionRepository, EfFormDefinitionRepository>();
            services.AddSingleton<Domain.Forms.IFormSubmissionRepository, EfFormSubmissionRepository>();
            services.AddSingleton<Domain.Media.IMediaAssetRepository, EfMediaAssetRepository>();
            services.AddSingleton<Domain.Themes.IPaneAssignmentRepository, EfPaneAssignmentRepository>();
            services.AddSingleton<Core.Updates.IMigrationLedger, EfMigrationLedger>();
            services.AddZestContentTypeSeedContributor<ContentsContentTypeSeedContributor>();

            var provider = services.BuildServiceProvider();
            var factory = provider.GetRequiredService<IDbContextFactory<ZestDbContext>>();
            await using (var db = await factory.CreateDbContextAsync())
            {
                await db.Database.MigrateAsync();
            }

            if (runInitializer)
            {
                var initializer = new ZestDbInitializer(
                    provider.GetRequiredService<IServiceScopeFactory>(),
                    Options.Create(new ZestMigrationOptions { RunMigrationsOnStartup = true, MigratorHostId = "" }),
                    Options.Create(new ZestSharedCmsOptions { HostId = "Admin" }),
                    provider.GetRequiredService<ILogger<ZestDbInitializer>>());
                await initializer.StartAsync(CancellationToken.None);
            }

            return new SqliteHarness(keepAlive) { Services = provider };
        }

        public async ValueTask DisposeAsync()
        {
            await Services.DisposeAsync();
            await _keepAlive.DisposeAsync();
        }
    }
}
