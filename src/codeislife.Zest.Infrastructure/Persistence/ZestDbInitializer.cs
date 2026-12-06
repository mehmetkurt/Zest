using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Forms;
using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Domain.ContentTypes;
using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Domain.Themes;
using codeislife.Zest.Infrastructure.ContentTypes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Infrastructure.Persistence;

/// <summary>
/// Startup: EF <c>Migrate</c> (EnsureCreated yok) + Contents/Forms/ContentTypes/Catalog/PaneAssignments/ActiveTheme seed.
/// Kör update-pipeline / schema auto-update yok.
/// CPH-M1: migrate opt-in + dual-host tek migrator (<see cref="ZestMigrationOptions"/>).
/// </summary>
public sealed class ZestDbInitializer(
    IServiceScopeFactory scopeFactory,
    IOptions<ZestMigrationOptions> migrationOptions,
    IOptions<ZestSharedCmsOptions> sharedCmsOptions,
    ILogger<ZestDbInitializer> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var runMigrate = ZestStartupMigrationGate.ShouldRunMigrations(
            migrationOptions.Value,
            sharedCmsOptions.Value,
            logger);

        if (!runMigrate && !migrationOptions.Value.RunSeedWhenSkippingMigrate)
        {
            logger.LogInformation("ZestDbInitializer atlandı (migrate+seed — non-migrator host).");
            return;
        }

        await using var scope = scopeFactory.CreateAsyncScope();
        var dbFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ZestDbContext>>();
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);

        if (runMigrate)
        {
            logger.LogInformation("Applying EF migrations for ZestDbContext…");
            await db.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
        }
        else
        {
            logger.LogInformation("EF Migrate atlandı — yalnız seed (RunSeedWhenSkippingMigrate).");
        }

        var pages = scope.ServiceProvider.GetRequiredService<IDynamicPageRepository>();
        var forms = scope.ServiceProvider.GetRequiredService<IFormDefinitionRepository>();
        var contentTypes = scope.ServiceProvider.GetRequiredService<IContentTypeRepository>();
        var catalog = scope.ServiceProvider.GetRequiredService<ICatalogEntryRepository>();
        var panes = scope.ServiceProvider.GetRequiredService<IPaneAssignmentRepository>();
        var activeThemes = scope.ServiceProvider.GetRequiredService<IActiveThemeStore>();
        var ctSeeds = scope.ServiceProvider.GetServices<IContentTypeSeedContributor>();
        await SeedHomePageAsync(pages, cancellationToken).ConfigureAwait(false);
        await SeedContactFormAsync(forms, cancellationToken).ConfigureAwait(false);
        await SeedQuoteFormAsync(forms, cancellationToken).ConfigureAwait(false);
        await SeedPartnerFormAsync(forms, cancellationToken).ConfigureAwait(false);
        await SeedContentTypesAsync(contentTypes, ctSeeds, cancellationToken).ConfigureAwait(false);
        await SeedCatalogAsync(catalog, cancellationToken).ConfigureAwait(false);
        await SeedPaneAssignmentsAsync(panes, cancellationToken).ConfigureAwait(false);
        SeedActiveTheme(activeThemes, scope.ServiceProvider);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    internal static async Task SeedHomePageAsync(
        IDynamicPageRepository repository,
        CancellationToken cancellationToken)
    {
        const string homeSlug = "home";
        var existing = await repository.GetBySlugAsync(homeSlug, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
            return;

        var page = DynamicPage.Create("Ana Sayfa", homeSlug);
        var canvas = new PageCanvas();
        var row = new PageRow();
        var cell = new PageCell { Span = 12 };
        cell.Widgets.Add(new PageWidget
        {
            Type = "heading",
            ConfigJson = "{\"text\":\"Zest\"}"
        });
        cell.Widgets.Add(new PageWidget
        {
            Type = "text",
            ConfigJson = "{\"text\":\"Live DynamicPage · tema zone’ları\"}"
        });
        row.Cells.Add(cell);
        canvas.Rows.Add(row);
        page.SaveDraft("Ana Sayfa", homeSlug, canvas);
        page.Publish("seed");

        try
        {
            await repository.AddAsync(page, cancellationToken).ConfigureAwait(false);
        }
        catch (InvalidOperationException)
        {
            // Yarış / unique slug
        }
    }

    internal static async Task SeedContactFormAsync(
        IFormDefinitionRepository repository,
        CancellationToken cancellationToken)
    {
        var existing = await repository.GetBySlugAsync(ZestFormSeeds.ContactSlug, cancellationToken)
            .ConfigureAwait(false);
        if (existing is not null)
            return;

        try
        {
            await repository.AddAsync(ZestFormSeeds.CreateContactForm(), cancellationToken)
                .ConfigureAwait(false);
        }
        catch (InvalidOperationException)
        {
            // Yarış / unique slug
        }
    }

    internal static async Task SeedQuoteFormAsync(
        IFormDefinitionRepository repository,
        CancellationToken cancellationToken)
    {
        var existing = await repository.GetBySlugAsync(ZestFormSeeds.QuoteSlug, cancellationToken)
            .ConfigureAwait(false);
        if (existing is not null)
            return;

        try
        {
            await repository.AddAsync(ZestFormSeeds.CreateQuoteForm(), cancellationToken)
                .ConfigureAwait(false);
        }
        catch (InvalidOperationException)
        {
            // Yarış / unique slug
        }
    }

    internal static async Task SeedPartnerFormAsync(
        IFormDefinitionRepository repository,
        CancellationToken cancellationToken)
    {
        var existing = await repository.GetBySlugAsync(ZestFormSeeds.PartnerSlug, cancellationToken)
            .ConfigureAwait(false);
        if (existing is not null)
            return;

        try
        {
            await repository.AddAsync(ZestFormSeeds.CreatePartnerForm(), cancellationToken)
                .ConfigureAwait(false);
        }
        catch (InvalidOperationException)
        {
            // Yarış / unique slug
        }
    }

    /// <summary>
    /// Platform <c>page</c> + Feature <see cref="IContentTypeSeedContributor"/> şemaları.
    /// Katalog ürün tipleri Infrastructure’da hard-code değil.
    /// </summary>
    internal static async Task SeedContentTypesAsync(
        IContentTypeRepository repository,
        IEnumerable<IContentTypeSeedContributor>? contributors,
        CancellationToken cancellationToken)
    {
        await EnsureContentTypeAsync(
                repository,
                ContentTypeDefinition.Create(
                    alias: "page",
                    name: "Sayfa",
                    description: "Canvas-first DynamicPage (Row/Cell/Widget). Full CPT değil.",
                    usesCanvas: true,
                    isSystem: true,
                    fields: []),
                cancellationToken)
            .ConfigureAwait(false);

        if (contributors is null)
            return;

        foreach (var contributor in contributors.OrderBy(c => c.Order))
        {
            foreach (var seed in contributor.ContributeSeeds())
            {
                await EnsureContentTypeAsync(
                        repository,
                        ContentTypeSeedMapper.ToDefinition(seed),
                        cancellationToken)
                    .ConfigureAwait(false);
            }
        }
    }

    /// <summary>Geriye uyum — contributor yokken yalnız <c>page</c>.</summary>
    internal static Task SeedContentTypesAsync(
        IContentTypeRepository repository,
        CancellationToken cancellationToken)
        => SeedContentTypesAsync(repository, contributors: null, cancellationToken);

    internal static async Task SeedCatalogAsync(
        ICatalogEntryRepository repository,
        CancellationToken cancellationToken)
    {
        await EnsureCatalogEntryAsync(
                repository,
                CatalogEntry.Create(
                    contentTypeAlias: ZestCatalogAliases.ProductCategory,
                    title: "Büyükbaş",
                    slug: "buyukbas",
                    publish: true,
                    values: new Dictionary<string, string?>
                    {
                        [ZestCatalogFieldKeys.Summary] = "Büyükbaş hayvan ekipmanları",
                        [ZestCatalogFieldKeys.SortOrder] = "1"
                    }),
                cancellationToken)
            .ConfigureAwait(false);

        await EnsureCatalogEntryAsync(
                repository,
                CatalogEntry.Create(
                    contentTypeAlias: ZestCatalogAliases.ProductCategory,
                    title: "Küçükbaş",
                    slug: "kucukbas",
                    publish: true,
                    values: new Dictionary<string, string?>
                    {
                        [ZestCatalogFieldKeys.Summary] = "Küçükbaş hayvan ekipmanları",
                        [ZestCatalogFieldKeys.SortOrder] = "2"
                    }),
                cancellationToken)
            .ConfigureAwait(false);

        await EnsureCatalogEntryAsync(
                repository,
                CatalogEntry.Create(
                    contentTypeAlias: ZestCatalogAliases.Product,
                    title: "Örnek Yemlik",
                    slug: "ornek-yemlik",
                    publish: true,
                    values: new Dictionary<string, string?>
                    {
                        [ZestCatalogFieldKeys.Summary] = "Galvaniz yemlik — örnek katalog kaydı.",
                        [ZestCatalogFieldKeys.Body] = "Özel üretim teklif modeli; fiyat varsayılan gizli.",
                        [ZestCatalogFieldKeys.CategorySlug] = "buyukbas",
                        [ZestCatalogFieldKeys.Sku] = "UY-YEM-001",
                        [ZestCatalogFieldKeys.Price] = "12500",
                        [ZestCatalogFieldKeys.ShowPrice] = "false",
                        [ZestCatalogFieldKeys.SpecsJson] = """[{"label":"Malzeme","value":"Galvaniz"},{"label":"Kapasite","value":"2 m"}]""",
                        [ZestCatalogFieldKeys.SeoTitle] = "Örnek Yemlik | Katalog",
                        [ZestCatalogFieldKeys.SeoDescription] = "Büyükbaş yemlik örnek ürün.",
                        [ZestCatalogFieldKeys.RelatedProductSlugs] = """["ornek-suluk"]""",
                        [ZestCatalogFieldKeys.PdfUrl] = "",
                        [ZestCatalogFieldKeys.VideoUrl] = "",
                        [ZestCatalogFieldKeys.SortOrder] = "10"
                    }),
                cancellationToken)
            .ConfigureAwait(false);

        await EnsureCatalogEntryAsync(
                repository,
                CatalogEntry.Create(
                    contentTypeAlias: ZestCatalogAliases.Product,
                    title: "Örnek Suluk",
                    slug: "ornek-suluk",
                    publish: true,
                    values: new Dictionary<string, string?>
                    {
                        [ZestCatalogFieldKeys.Summary] = "Otomatik suluk — fiyat görünür örnek.",
                        [ZestCatalogFieldKeys.Body] = "Show-price açık demo kaydı.",
                        [ZestCatalogFieldKeys.CategorySlug] = "kucukbas",
                        [ZestCatalogFieldKeys.Sku] = "UY-SUL-002",
                        [ZestCatalogFieldKeys.Price] = "4800",
                        [ZestCatalogFieldKeys.ShowPrice] = "true",
                        [ZestCatalogFieldKeys.SpecsJson] = """[{"label":"Malzeme","value":"Paslanmaz"},{"label":"Hacim","value":"40 L"}]""",
                        [ZestCatalogFieldKeys.SeoTitle] = "Örnek Suluk | Katalog",
                        [ZestCatalogFieldKeys.RelatedProductSlugs] = """["ornek-yemlik"]""",
                        [ZestCatalogFieldKeys.SortOrder] = "20"
                    }),
                cancellationToken)
            .ConfigureAwait(false);

        await EnsureCatalogEntryAsync(
                repository,
                CatalogEntry.Create(
                    contentTypeAlias: ZestCatalogAliases.Project,
                    title: "Örnek Kurulum A",
                    slug: "ornek-kurulum-a",
                    publish: true,
                    values: new Dictionary<string, string?>
                    {
                        [ZestCatalogFieldKeys.Summary] = "Referans kurulum — örnek proje kaydı.",
                        [ZestCatalogFieldKeys.Body] = "Sahada montaj ve teslim özeti. Sepet yok.",
                        [ZestCatalogFieldKeys.GalleryJson] =
                            """[{"title":"Kurulum detay","caption":"Yerinde montaj","imageSrc":"","imageAlt":"Kurulum detay","href":""}]""",
                        [ZestCatalogFieldKeys.PdfUrl] = "",
                        [ZestCatalogFieldKeys.SeoTitle] = "Örnek Kurulum A | Projeler",
                        [ZestCatalogFieldKeys.SeoDescription] = "Referans proje örnek kaydı.",
                        [ZestCatalogFieldKeys.SortOrder] = "10"
                    }),
                cancellationToken)
            .ConfigureAwait(false);

        await EnsureCatalogEntryAsync(
                repository,
                CatalogEntry.Create(
                    contentTypeAlias: ZestCatalogAliases.Project,
                    title: "Örnek Kurulum B",
                    slug: "ornek-kurulum-b",
                    publish: true,
                    values: new Dictionary<string, string?>
                    {
                        [ZestCatalogFieldKeys.Summary] = "İkinci referans proje — galeri/PDF kancası.",
                        [ZestCatalogFieldKeys.Body] = "Özet gövde metni.",
                        [ZestCatalogFieldKeys.GalleryJson] =
                            """[{"title":"Hat detayı","caption":"Özel ölçü","imageSrc":"","imageAlt":"Hat detayı","href":""}]""",
                        [ZestCatalogFieldKeys.SeoTitle] = "Örnek Kurulum B | Projeler",
                        [ZestCatalogFieldKeys.SortOrder] = "20"
                    }),
                cancellationToken)
            .ConfigureAwait(false);

        await EnsureCatalogEntryAsync(
                repository,
                CatalogEntry.Create(
                    contentTypeAlias: ZestCatalogAliases.Article,
                    title: "Örnek Makale",
                    slug: "ornek-makale",
                    publish: true,
                    values: new Dictionary<string, string?>
                    {
                        [ZestCatalogFieldKeys.Summary] = "Platform içerik örneği — özet.",
                        [ZestCatalogFieldKeys.Body] =
                            "Makale gövde metni. Full CPT yok; CatalogEntry + tip alanları.",
                        [ZestCatalogFieldKeys.SeoTitle] = "Örnek Makale | Yazılar",
                        [ZestCatalogFieldKeys.SeoDescription] = "Örnek makale SEO açıklaması.",
                        [ZestCatalogFieldKeys.SortOrder] = "10"
                    }),
                cancellationToken)
            .ConfigureAwait(false);

        await EnsureCatalogEntryAsync(
                repository,
                CatalogEntry.Create(
                    contentTypeAlias: ZestCatalogAliases.Article,
                    title: "İkinci Makale",
                    slug: "ikinci-makale",
                    publish: true,
                    values: new Dictionary<string, string?>
                    {
                        [ZestCatalogFieldKeys.Summary] = "İkinci örnek yazı.",
                        [ZestCatalogFieldKeys.Body] = "Kısa gövde — liste sıralaması için.",
                        [ZestCatalogFieldKeys.SeoTitle] = "İkinci Makale | Yazılar",
                        [ZestCatalogFieldKeys.SortOrder] = "20"
                    }),
                cancellationToken)
            .ConfigureAwait(false);
    }

    private static async Task EnsureCatalogEntryAsync(
        ICatalogEntryRepository repository,
        CatalogEntry seed,
        CancellationToken cancellationToken)
    {
        var existing = await repository
            .GetBySlugAsync(seed.ContentTypeAlias, seed.Slug, cancellationToken)
            .ConfigureAwait(false);
        if (existing is not null)
            return;

        try
        {
            await repository.AddAsync(seed, cancellationToken).ConfigureAwait(false);
        }
        catch (InvalidOperationException)
        {
            // Yarış / unique slug
        }
    }

    private static async Task EnsureContentTypeAsync(
        IContentTypeRepository repository,
        ContentTypeDefinition seed,
        CancellationToken cancellationToken)
    {
        var existing = await repository.GetByAliasAsync(seed.Alias, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
        {
            // Sistem tiplerinde eksik şema alanlarını ekle (ör. product sort-order); özel alanları silme.
            if (existing.IsSystem && seed.IsSystem)
            {
                var missing = seed.Fields
                    .Where(sf => existing.Fields.All(ef =>
                        !string.Equals(ef.Key, sf.Key, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
                if (missing.Count > 0)
                {
                    var merged = existing.Fields.Concat(missing).ToList();
                    existing.Update(existing.Name, existing.Description, existing.UsesCanvas, merged);
                    await repository.UpdateAsync(existing, cancellationToken).ConfigureAwait(false);
                }
            }

            return;
        }

        try
        {
            await repository.AddAsync(seed, cancellationToken).ConfigureAwait(false);
        }
        catch (InvalidOperationException)
        {
            // Yarış / unique alias
        }
    }

    internal static async Task SeedPaneAssignmentsAsync(
        IPaneAssignmentRepository repository,
        CancellationToken cancellationToken)
    {
        var existing = await repository.ListByZoneAsync("Sidebar", cancellationToken).ConfigureAwait(false);
        if (existing.Count > 0)
            return;

        var seed = PaneAssignment.Create(
            zoneId: "Sidebar",
            widgetType: "text",
            configJson: "{\"text\":\"Global Sidebar · pane assignment\"}",
            sortOrder: 0);

        try
        {
            await repository.AddAsync(seed, cancellationToken).ConfigureAwait(false);
        }
        catch (InvalidOperationException)
        {
            // Yarış
        }
    }

    /// <summary>
    /// Migrate sonrası store boşsa config/Default yazar — UseZestThemes migrate’den önce soft-fail etmiş olabilir.
    /// Mevcut Admin SetActive değerini ezmez.
    /// </summary>
    public static void SeedActiveTheme(IActiveThemeStore store, IServiceProvider services)
    {
        if (!string.IsNullOrWhiteSpace(store.GetActiveThemeId()))
            return;

        var registry = services.GetService<IZestThemeRegistry>();
        if (registry is not null)
        {
            try
            {
                store.SetActiveThemeId(registry.ActiveThemeId);
                return;
            }
            catch (InvalidOperationException)
            {
                // Aktif henüz seçilmedi
            }
        }

        var options = services.GetService<IOptions<ZestThemeOptions>>()?.Value;
        var preferred = options?.ActiveThemeId;
        if (!string.IsNullOrWhiteSpace(preferred))
            store.SetActiveThemeId(preferred.Trim());
        else
            store.SetActiveThemeId("Zest.Theme.Default");
    }
}
