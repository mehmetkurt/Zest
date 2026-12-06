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

public sealed class CatalogStoreTests
{
    [Fact]
    public void Catalog_entry_hides_price_unless_show_price_truthy()
    {
        var hidden = CatalogEntry.Create(
            ZestCatalogAliases.Product,
            "Gizli",
            values: new Dictionary<string, string?>
            {
                [ZestCatalogFieldKeys.Price] = "100",
                [ZestCatalogFieldKeys.ShowPrice] = "false"
            });
        Assert.False(hidden.ShouldDisplayPrice());

        var shown = CatalogEntry.Create(
            ZestCatalogAliases.Product,
            "Görünür",
            values: new Dictionary<string, string?>
            {
                [ZestCatalogFieldKeys.Price] = "100",
                [ZestCatalogFieldKeys.ShowPrice] = "true"
            });
        Assert.True(shown.ShouldDisplayPrice());
    }

    [Fact]
    public void Related_slugs_parse_json_and_csv_fallback()
    {
        var fromJson = CatalogPublicHtmlRenderer.ParseRelatedSlugs("""["ornek-yemlik"," Ornek-Suluk "]""");
        Assert.Equal(["ornek-yemlik", "ornek-suluk"], fromJson);

        var fromCsv = CatalogPublicHtmlRenderer.ParseRelatedSlugs("a, b;c");
        Assert.Equal(["a", "b", "c"], fromCsv);
    }

    [Fact]
    public async Task Seed_includes_product_types_and_sample_catalog()
    {
        await using var harness = await SqliteHarness.CreateAsync(runInitializer: true);
        var types = harness.Services.GetRequiredService<IContentTypeRegistry>();
        var catalog = harness.Services.GetRequiredService<ICatalogStore>();

        var seeded = await types.ListAsync();
        Assert.Contains(seeded, t => t.Alias == ZestCatalogAliases.Product && t.IsSystem && t.Fields.Count >= 10);
        Assert.Contains(seeded, t => t.Alias == ZestCatalogAliases.ProductCategory && t.IsSystem);
        Assert.Contains(seeded, t => t.Alias == ZestCatalogAliases.Project && t.IsSystem);

        var products = await catalog.ListAsync(ZestCatalogAliases.Product, publishedOnly: true);
        Assert.Contains(products, p => p.Slug == "ornek-yemlik");
        Assert.Contains(products, p => p.Slug == "ornek-suluk");

        var categories = await catalog.ListAsync(ZestCatalogAliases.ProductCategory, publishedOnly: true);
        Assert.Contains(categories, c => c.Slug == "buyukbas");
        Assert.Contains(categories, c => c.Slug == "kucukbas");
    }

    [Fact]
    public async Task Store_crud_and_slug_unique_per_type()
    {
        await using var harness = await SqliteHarness.CreateAsync(runInitializer: true);
        var catalog = harness.Services.GetRequiredService<ICatalogStore>();

        var created = await catalog.CreateAsync(new CatalogEntryInput
        {
            ContentTypeAlias = ZestCatalogAliases.Product,
            Title = "Yeni Ürün",
            Slug = "yeni-urun",
            Publish = true,
            Values = new Dictionary<string, string?>
            {
                [ZestCatalogFieldKeys.ShowPrice] = "false",
                [ZestCatalogFieldKeys.Price] = "999"
            }
        });

        Assert.Equal("yeni-urun", created.Slug);
        Assert.True(created.IsPublished);

        var updated = await catalog.UpdateAsync(created.Id, new CatalogEntryInput
        {
            ContentTypeAlias = ZestCatalogAliases.Product,
            Title = "Yeni Ürün 2",
            Slug = "yeni-urun",
            Publish = false,
            Values = new Dictionary<string, string?>
            {
                [ZestCatalogFieldKeys.Summary] = "Güncellendi"
            }
        });
        Assert.NotNull(updated);
        Assert.False(updated!.IsPublished);
        Assert.Equal("Güncellendi", updated.Values[ZestCatalogFieldKeys.Summary]);

        await Assert.ThrowsAsync<InvalidOperationException>(() => catalog.CreateAsync(new CatalogEntryInput
        {
            ContentTypeAlias = ZestCatalogAliases.Product,
            Title = "Çakışma",
            Slug = "yeni-urun"
        }));

        Assert.True(await catalog.DeleteAsync(created.Id));
        Assert.Null(await catalog.GetByIdAsync(created.Id));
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
