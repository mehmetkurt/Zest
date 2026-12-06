using codeislife.Zest.Core.Assets;
using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.ControlPlane;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Forms;
using codeislife.Zest.Core.Localization;
using codeislife.Zest.Core.Recipes;
using codeislife.Zest.Core.Seo;
using codeislife.Zest.Core.Sites;
using codeislife.Zest.Core.Studio;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Widgets;
using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Infrastructure.Contents;
using codeislife.Zest.Infrastructure.ContentTypes;
using codeislife.Zest.Infrastructure.Forms;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Infrastructure.Installation;
using codeislife.Zest.Infrastructure.Seo;
using codeislife.Zest.Infrastructure.Sites;
using codeislife.Zest.Infrastructure.Themes;
using codeislife.Zest.Modules.Contents;
using codeislife.Zest.Modules.Contents.Persistence;
using codeislife.Zest.Modules.Contents.Recipes;
using codeislife.Zest.Modules.Forms;
using codeislife.Zest.Modules.Media;
using codeislife.Zest.Modules.PageBuilder;
using codeislife.Zest.Modules.Studio;
using codeislife.Zest.Modules.Payments;
using codeislife.Zest.Modules.WidgetKit;
using codeislife.Zest.Theme.Default;
using codeislife.Zest.Theme.Harbor;
using codeislife.Zest.Theme.UstaYapi;
using codeislife.Zest.Web.Public;
using codeislife.Zest.Web.Public.Api;
using Microsoft.Extensions.Options;
using codeislife.Zest.Widget.Callout;
using codeislife.Zest.Widget.CategoryTiles;
using codeislife.Zest.Widget.Faq;
using codeislife.Zest.Widget.Hero;
using codeislife.Zest.Widget.ProductGrid;
using codeislife.Zest.Widget.ProjectGallery;
using codeislife.Zest.Widget.SpecList;
using codeislife.Zest.Widget.QuoteForm;
using codeislife.Zest.Widget.Testimonial;
using codeislife.Zest.Widget.TrustCounters;

var builder = WebApplication.CreateBuilder(args);
builder.AddZestInstallationOverlay();

builder.Services.Configure<PreviewTokenOptions>(
    builder.Configuration.GetSection(PreviewTokenOptions.SectionName));
builder.Services.Configure<ZestHostOptions>(
    builder.Configuration.GetSection(ZestHostOptions.SectionName));
builder.Services.AddSingleton<IPublicEditorSessionService>(sp =>
{
    var opts = sp.GetRequiredService<IOptions<PreviewTokenOptions>>().Value;
    return new HmacPublicEditorSessionService(opts);
});

builder.Services.AddZestInfrastructure(builder.Configuration);
builder.Services.AddZestThemesFromAssemblies(
    typeof(DefaultZestTheme).Assembly,
    typeof(HarborZestTheme).Assembly,
    typeof(UstaYapiZestTheme).Assembly);
builder.Services.Configure<ZestRecipeOptions>(options =>
{
    options.RootPath ??= Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "..", "recipes"));
});
builder.Services.AddSingleton<IContentSeedHook, ContentsContentSeedHook>();
builder.Services.AddZestFeaturesFromAssemblies(
    typeof(ContentsFeature).Assembly,
    typeof(MediaFeature).Assembly,
    typeof(FormsFeature).Assembly,
    typeof(PageBuilderFeature).Assembly,
    typeof(StudioFeature).Assembly,
    typeof(PaymentsStubFeature).Assembly,
    typeof(WidgetKitFeature).Assembly);
builder.Services.AddZestWidgetStrategiesFromAssemblies(
    typeof(CalloutWidgetStrategy).Assembly,
    typeof(HeroSlideshowWidgetStrategy).Assembly,
    typeof(CategoryTilesWidgetStrategy).Assembly,
    typeof(QuoteFormWidgetStrategy).Assembly,
    typeof(TrustCountersWidgetStrategy).Assembly,
    typeof(ProjectGalleryWidgetStrategy).Assembly,
    typeof(FaqWidgetStrategy).Assembly,
    typeof(TestimonialWidgetStrategy).Assembly,
    typeof(ProductGridWidgetStrategy).Assembly,
    typeof(SpecListWidgetStrategy).Assembly);
builder.Services.AddZestAssetCatalog();
builder.Services.AddZestPackageControlPlane();

var app = builder.Build();
app.UseZestFeatures();
app.UseZestSiteAndCulture();
app.UseZestThemes();
app.UseZestWidgets();
app.UseZestPackageControlPlane();
// P5: Public’te /_content/…/admin/… sızıntısını kes (SWA + inject öncesi)
app.UseZestPublicAdminAssetBlock();
app.UseStaticFiles();
app.MapPublicEditorBridge();

// Teşhis — kayıtlı widget strategies (marketplace yok)
app.MapGet("/_zest/widgets", (IWidgetStrategyRegistry widgets) =>
{
    return Results.Json(new
    {
        types = widgets.Types,
        strategies = widgets.Strategies.Select(s => new
        {
            id = s.Manifest.Id,
            version = s.Manifest.Version,
            label = s.Manifest.Label,
            description = s.Manifest.Description,
            allowedParents = s.Manifest.AllowedParents,
            allowInAreas = s.Manifest.AllowInAreas
        })
    });
});

// Teşhis — Unified Package Catalog / Control Plane (CP2–CP3)
app.MapGet("/_zest/packages", (IZestPackageControlPlane plane) =>
    Results.Json(new
    {
        note = "Control Plane catalog + registry facade; marketplace / hot-swap OUT.",
        packages = plane.Packages.Select(p => new
        {
            id = p.Id,
            kind = p.Kind.ToString().ToLowerInvariant(),
            version = p.Version,
            assembly = p.AssemblyName,
            displayName = p.DisplayName,
            moduleKind = p.ModuleKind?.ToString().ToLowerInvariant(),
            active = plane.IsActive(p.Id),
            assetCount = p.Assets.Count
        })
    }));

app.MapGet("/_zest/patterns", (IZestCanvasPatternCatalog patterns) =>
    Results.Json(new
    {
        note = "FE registerCanvasPattern contribution; marketplace store OUT.",
        patterns = patterns.Patterns.Select(p => new
        {
            id = p.Id,
            label = p.Label,
            description = p.Description,
            source = p.Source
        })
    }));

// Teşhis — aktif tema manifest + pane assignments
app.MapGet("/_zest/theme", async (
    IZestThemeRegistry registry,
    IPaneRegionAssignmentStore panes,
    CancellationToken cancellationToken) =>
{
    var theme = registry.GetActiveTheme();
    var assignments = await panes.ListAsync(cancellationToken).ConfigureAwait(false);
    return Results.Json(new
    {
        activeThemeId = registry.ActiveThemeId,
        id = theme.Manifest.Id,
        name = theme.Manifest.Name,
        version = theme.Manifest.Version,
        zones = theme.Manifest.Zones.Select(z => new
        {
            id = z.Id,
            displayName = z.DisplayName,
            role = z.Role.ToString()
        }),
        assets = theme.Manifest.Assets.Select(a => new
        {
            path = a.Path,
            kind = a.Kind.ToString()
        }),
        paneAssignments = assignments.Select(a => new
        {
            id = a.Id,
            zoneId = a.ZoneId,
            widgetType = a.WidgetType,
            sortOrder = a.SortOrder
        }),
        themes = registry.Themes.Select(t => new
        {
            id = t.Manifest.Id,
            name = t.Manifest.Name,
            version = t.Manifest.Version
        })
    });
});

// Teşhis — recipe katalog (marketplace yok; kör auto-apply yok)
app.MapGet("/_zest/recipes", (IZestRecipeCatalog catalog) =>
{
    return Results.Json(new
    {
        recipes = catalog.Recipes.Select(r => new
        {
            name = r.Manifest.Name,
            displayName = r.Manifest.DisplayName,
            version = r.Manifest.Version,
            description = r.Manifest.Description,
            steps = r.Manifest.Steps.Select(s => new
            {
                name = s.Name,
                themeId = s.ThemeId,
                ensureHome = s.EnsureHome,
                assignmentCount = s.Assignments?.Count ?? 0,
                pageCount = s.Pages?.Count ?? 0
            })
        })
    });
});

app.MapPost("/_zest/recipes/{name}/run", async (
    string name,
    IZestRecipeExecutor executor,
    CancellationToken cancellationToken) =>
{
    var result = await executor.ExecuteAsync(name, cancellationToken).ConfigureAwait(false);
    return result.Succeeded
        ? Results.Json(result)
        : Results.Json(result, statusCode: StatusCodes.Status400BadRequest);
});

// Teşhis — site + culture context (multi-tenant shell / i18n marketplace yok)
app.MapGet("/_zest/context", (
    IZestSiteContext siteContext,
    IZestCultureContext cultureContext,
    IZestSiteCatalog sites,
    IZestCultureCatalog cultures,
    IZestContentCultureAssociationStore associations) =>
{
    var site = siteContext.Current;
    var culture = cultureContext.Current;
    var contentCulture = cultureContext.ContentCultureName;
    return Results.Json(new
    {
        site = new
        {
            id = site.Id,
            name = site.Name,
            hostName = site.HostName,
            defaultCultureName = site.DefaultCultureName,
            isDefault = site.IsDefault
        },
        culture = new
        {
            name = culture.Name,
            displayName = culture.DisplayName,
            uiCultureName = cultureContext.UiCultureName,
            contentCultureName = contentCulture,
            isUiCulture = culture.IsUiCulture,
            isContentCulture = culture.IsContentCulture
        },
        contentAssociations = new
        {
            count = associations.All.Count,
            forContentCulture = associations.ListByCulture(contentCulture)
                .Select(a => new
                {
                    key = a.AssociationKey,
                    contentType = a.ContentTypeAlias,
                    culture = a.CultureName,
                    slug = a.Slug,
                    lookupSlug = a.LookupSlug
                })
        },
        sites = sites.Sites.Select(s => new { id = s.Id, hostName = s.HostName, isDefault = s.IsDefault }),
        cultures = cultures.Cultures.Select(c => new
        {
            name = c.Name,
            displayName = c.DisplayName,
            isUiCulture = c.IsUiCulture,
            isContentCulture = c.IsContentCulture
        })
    });
});

// Content API ≠ Admin API — yalnızca yayınlanmış içerik (JSON)
app.MapZestContentApi();

// SEO — robots.txt + sitemap.xml (marketplace yok)
app.MapGet("/robots.txt", (HttpRequest request, IZestPublicSeoComposer seo) =>
{
    var body = seo.BuildRobotsTxt(ZestPublicUrl.GetPublicBaseUrl(request));
    return Results.Text(body, "text/plain; charset=utf-8");
});

app.MapGet("/sitemap.xml", async (
    HttpRequest request,
    IZestSitemapBuilder sitemap,
    CancellationToken cancellationToken) =>
{
    var xml = await sitemap
        .BuildXmlAsync(ZestPublicUrl.GetPublicBaseUrl(request), cancellationToken)
        .ConfigureAwait(false);
    return Results.Content(xml, "application/xml; charset=utf-8");
});

// Teklif formu + KVKK aydınlatma kancası (quote-form widget; cart OUT)
app.MapGet("/teklif", async (
    HttpRequest request,
    string? urun,
    ICatalogStore catalog,
    QuoteFormPublicHtmlRenderer quoteHtml,
    IZestTheme theme,
    IZestPublicSeoComposer seoComposer,
    IZestSiteContext siteContext,
    CancellationToken cancellationToken) =>
{
    string? productTitle = null;
    if (!string.IsNullOrWhiteSpace(urun))
    {
        var product = await catalog
            .GetBySlugAsync(ZestCatalogAliases.Product, urun, publishedOnly: true, cancellationToken)
            .ConfigureAwait(false);
        productTitle = product?.Title;
    }

    var path = string.IsNullOrWhiteSpace(urun) ? "/teklif" : "/teklif?urun=" + Uri.EscapeDataString(urun);
    var seo = seoComposer.ForSimple(
        theme,
        ZestPublicUrl.GetPublicBaseUrl(request),
        path,
        "Teklif Al",
        description: "Ürün teklif formu — sepet yok.",
        siteName: siteContext.Current.Name);
    var html = await quoteHtml
        .RenderQuotePageAsync(
            theme,
            urun,
            productTitle,
            showSuccess: false,
            seo: seo,
            cancellationToken: cancellationToken)
        .ConfigureAwait(false);
    return Results.Content(html, "text/html; charset=utf-8");
});

app.MapPost("/teklif", async (
    HttpRequest request,
    IFormRuntime forms,
    ICatalogStore catalog,
    QuoteFormPublicHtmlRenderer quoteHtml,
    IZestTheme theme,
    IZestPublicSeoComposer seoComposer,
    IZestSiteContext siteContext,
    CancellationToken cancellationToken) =>
{
    var form = await request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
    var values = form
        .Where(kv => !string.Equals(kv.Key, "__RequestVerificationToken", StringComparison.OrdinalIgnoreCase)
                     && !string.Equals(kv.Key, "formSlug", StringComparison.OrdinalIgnoreCase))
        .ToDictionary(kv => kv.Key, kv => (string?)kv.Value.ToString(), StringComparer.OrdinalIgnoreCase);

    var slug = form.TryGetValue("formSlug", out var slugValues) && !string.IsNullOrWhiteSpace(slugValues.ToString())
        ? slugValues.ToString()!
        : ZestFormSeeds.QuoteSlug;

    var baseUrl = ZestPublicUrl.GetPublicBaseUrl(request);
    var siteName = siteContext.Current.Name;
    var result = await forms.SubmitAsync(slug, values, cancellationToken).ConfigureAwait(false);
    if (!result.Succeeded)
    {
        values.TryGetValue("product", out var productRaw);
        var productSlug = productRaw;
        string? productTitle = null;
        if (!string.IsNullOrWhiteSpace(productSlug))
        {
            var product = await catalog
                .GetBySlugAsync(ZestCatalogAliases.Product, productSlug, publishedOnly: true, cancellationToken)
                .ConfigureAwait(false);
            productTitle = product?.Title ?? productSlug;
        }

        var error = string.Join(" ", result.Errors.Values);
        var failSeo = seoComposer.ForSimple(
            theme,
            baseUrl,
            "/teklif",
            "Teklif Al",
            description: "Ürün teklif formu — sepet yok.",
            siteName: siteName);
        var failHtml = await quoteHtml
            .RenderQuotePageAsync(
                theme,
                productSlug,
                productTitle,
                showSuccess: false,
                errorMessage: string.IsNullOrWhiteSpace(error) ? "Gönderim doğrulanamadı." : error,
                seo: failSeo,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
        return Results.Content(failHtml, "text/html; charset=utf-8");
    }

    var okSeo = seoComposer.ForSimple(
        theme,
        baseUrl,
        "/teklif",
        "Teklif Al",
        description: "Teklif talebiniz alındı.",
        siteName: siteName);
    var okHtml = await quoteHtml
        .RenderQuotePageAsync(theme, showSuccess: true, seo: okSeo, cancellationToken: cancellationToken)
        .ConfigureAwait(false);
    return Results.Content(okHtml, "text/html; charset=utf-8");
});

// İkincil form seed — partner; quote-form widget ile coexist
app.MapGet("/partner", async (
    HttpRequest request,
    IFormRuntime forms,
    SecondaryFormPublicHtmlRenderer secondaryHtml,
    IZestTheme theme,
    IZestPublicSeoComposer seoComposer,
    IZestSiteContext siteContext,
    CancellationToken cancellationToken) =>
{
    var definition = await forms
        .GetPublishedDefinitionBySlugAsync(ZestFormSeeds.PartnerSlug, cancellationToken)
        .ConfigureAwait(false);
    if (definition is null)
        return Results.NotFound();

    var seo = seoComposer.ForSimple(
        theme,
        ZestPublicUrl.GetPublicBaseUrl(request),
        "/partner",
        definition.Name,
        description: definition.Description ?? "İşbirliği / genel iletişim formu.",
        siteName: siteContext.Current.Name);
    var html = await secondaryHtml
        .RenderAsync(
            theme,
            definition,
            submitAction: "/partner",
            documentTitle: definition.Name,
            lead: "Markasız ikincil form şablonu — teklif kanalından bağımsız.",
            seo: seo,
            cancellationToken: cancellationToken)
        .ConfigureAwait(false);
    return Results.Content(html, "text/html; charset=utf-8");
});

app.MapPost("/partner", async (
    HttpRequest request,
    IFormRuntime forms,
    SecondaryFormPublicHtmlRenderer secondaryHtml,
    IZestTheme theme,
    IZestPublicSeoComposer seoComposer,
    IZestSiteContext siteContext,
    CancellationToken cancellationToken) =>
{
    var definition = await forms
        .GetPublishedDefinitionBySlugAsync(ZestFormSeeds.PartnerSlug, cancellationToken)
        .ConfigureAwait(false);
    if (definition is null)
        return Results.NotFound();

    var form = await request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
    var values = form
        .Where(kv => !string.Equals(kv.Key, "__RequestVerificationToken", StringComparison.OrdinalIgnoreCase)
                     && !string.Equals(kv.Key, "formSlug", StringComparison.OrdinalIgnoreCase))
        .ToDictionary(kv => kv.Key, kv => (string?)kv.Value.ToString(), StringComparer.OrdinalIgnoreCase);

    var baseUrl = ZestPublicUrl.GetPublicBaseUrl(request);
    var siteName = siteContext.Current.Name;
    var result = await forms.SubmitAsync(ZestFormSeeds.PartnerSlug, values, cancellationToken)
        .ConfigureAwait(false);

    if (!result.Succeeded)
    {
        var error = string.Join(" ", result.Errors.Values);
        var failSeo = seoComposer.ForSimple(
            theme,
            baseUrl,
            "/partner",
            definition.Name,
            description: definition.Description ?? "İşbirliği / genel iletişim formu.",
            siteName: siteName);
        var failHtml = await secondaryHtml
            .RenderAsync(
                theme,
                definition,
                submitAction: "/partner",
                documentTitle: definition.Name,
                lead: "Markasız ikincil form şablonu — teklif kanalından bağımsız.",
                showSuccess: false,
                errorMessage: string.IsNullOrWhiteSpace(error) ? "Gönderim doğrulanamadı." : error,
                seo: failSeo,
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
        return Results.Content(failHtml, "text/html; charset=utf-8");
    }

    var okSeo = seoComposer.ForSimple(
        theme,
        baseUrl,
        "/partner",
        definition.Name,
        description: "Talebiniz alındı.",
        siteName: siteName);
    var okHtml = await secondaryHtml
        .RenderAsync(
            theme,
            definition,
            submitAction: "/partner",
            documentTitle: definition.Name,
            showSuccess: true,
            seo: okSeo,
            cancellationToken: cancellationToken)
        .ConfigureAwait(false);
    return Results.Content(okHtml, "text/html; charset=utf-8");
});

app.MapGet("/kvkk", async (
    HttpRequest request,
    IPagePublisher publisher,
    IPublicLivePageRenderer pageRenderer,
    QuoteFormPublicHtmlRenderer quoteHtml,
    IZestTheme theme,
    IZestPublicSeoComposer seoComposer,
    IZestSiteContext siteContext,
    IZestCultureContext cultureContext,
    IZestContentCultureAssociationStore associations,
    CancellationToken cancellationToken) =>
{
    var baseUrl = ZestPublicUrl.GetPublicBaseUrl(request);
    var siteName = siteContext.Current.Name;

    // Association: content-culture=en-US + /kvkk → lookup kvkk (EN alias privacy ayrı route)
    var lookup = associations.ResolveLookup(
        ZestContentCultureKinds.Page, "kvkk", cultureContext.ContentCultureName);
    var live = await publisher.GetLiveBySlugAsync(lookup.LookupSlug, cancellationToken).ConfigureAwait(false);
    if (live is not null)
    {
        var pageSeo = seoComposer.ForLivePage(live, theme, baseUrl, "/kvkk", siteName);
        var pageHtml = await pageRenderer
            .RenderAsync(live, theme, pageSeo, cancellationToken)
            .ConfigureAwait(false);
        return Results.Content(pageHtml, "text/html; charset=utf-8");
    }

    var seo = seoComposer.ForSimple(
        theme,
        baseUrl,
        "/kvkk",
        "KVKK Aydınlatma",
        description: "Kişisel verilerinizin teklif sürecinde işlenmesine ilişkin aydınlatma.",
        siteName: siteName);
    var html = await quoteHtml
        .RenderKvkkPageAsync(theme, seo, cancellationToken)
        .ConfigureAwait(false);
    return Results.Content(html, "text/html; charset=utf-8");
});

// Katalog — product list/detail (SSR arama/filtre/sıralama; cart OUT)
app.MapGet("/urunler", async (
    HttpRequest request,
    string? kategori,
    string? q,
    string? sirala,
    ICatalogStore catalog,
    CatalogPublicHtmlRenderer catalogHtml,
    IZestTheme theme,
    IZestPublicSeoComposer seoComposer,
    IZestSiteContext siteContext,
    CancellationToken cancellationToken) =>
{
    var products = await catalog
        .ListAsync(ZestCatalogAliases.Product, publishedOnly: true, cancellationToken)
        .ConfigureAwait(false);
    var categories = await catalog
        .ListAsync(ZestCatalogAliases.ProductCategory, publishedOnly: true, cancellationToken)
        .ConfigureAwait(false);

    var activeCategory = string.IsNullOrWhiteSpace(kategori)
        ? null
        : categories.FirstOrDefault(c =>
            string.Equals(c.Slug, kategori, StringComparison.OrdinalIgnoreCase));
    var title = activeCategory?.Title ?? "Ürünler";
    // Canonical: kategori korunur; q/sirala canonical’a girmez (temiz liste URL).
    var path = CatalogProductQuery.BuildListPath(kategori, forCanonical: true);
    var description = activeCategory is null
        ? null
        : (activeCategory.Values.TryGetValue(ZestCatalogFieldKeys.SeoDescription, out var seoDesc)
            ? seoDesc
            : activeCategory.Values.TryGetValue(ZestCatalogFieldKeys.Summary, out var summary) ? summary : null);
    var categoryPath = string.IsNullOrWhiteSpace(kategori)
        ? null
        : CatalogProductQuery.BuildListPath(kategori, forCanonical: true);
    var seo = seoComposer.ForCatalogList(
        theme,
        ZestPublicUrl.GetPublicBaseUrl(request),
        path,
        title,
        description,
        siteName: siteContext.Current.Name,
        categoryTitle: activeCategory?.Title,
        categoryPath: categoryPath);

    var html = await catalogHtml
        .RenderListAsync(
            products,
            categories,
            theme,
            kategori,
            seo,
            cancellationToken,
            search: q,
            sort: sirala)
        .ConfigureAwait(false);
    return Results.Content(html, "text/html; charset=utf-8");
});

app.MapGet("/urunler/{slug}", async (
    HttpRequest request,
    string slug,
    ICatalogStore catalog,
    CatalogPublicHtmlRenderer catalogHtml,
    IZestTheme theme,
    IZestPublicSeoComposer seoComposer,
    IZestSiteContext siteContext,
    IZestCultureContext cultureContext,
    IZestContentCultureAssociationStore associations,
    CancellationToken cancellationToken) =>
{
    var lookup = associations.ResolveLookup(
        ZestContentCultureKinds.Product, slug, cultureContext.ContentCultureName);
    var product = await catalog
        .GetBySlugAsync(ZestCatalogAliases.Product, lookup.LookupSlug, publishedOnly: true, cancellationToken)
        .ConfigureAwait(false);
    if (product is null)
        return Results.NotFound();

    var relatedSlugs = CatalogPublicHtmlRenderer.ParseRelatedSlugs(
        product.Values.TryGetValue(ZestCatalogFieldKeys.RelatedProductSlugs, out var raw) ? raw : null);
    var related = new List<CatalogEntryDocument>();
    foreach (var relatedSlug in relatedSlugs)
    {
        if (string.Equals(relatedSlug, product.Slug, StringComparison.OrdinalIgnoreCase))
            continue;
        var item = await catalog
            .GetBySlugAsync(ZestCatalogAliases.Product, relatedSlug, publishedOnly: true, cancellationToken)
            .ConfigureAwait(false);
        if (item is not null)
            related.Add(item);
    }

    var categorySlug = product.Values.TryGetValue(ZestCatalogFieldKeys.CategorySlug, out var catSlug)
        ? catSlug
        : null;
    string? categoryTitle = null;
    string? categoryPath = null;
    if (!string.IsNullOrWhiteSpace(categorySlug))
    {
        var category = await catalog
            .GetBySlugAsync(ZestCatalogAliases.ProductCategory, categorySlug, publishedOnly: true, cancellationToken)
            .ConfigureAwait(false);
        categoryTitle = category?.Title ?? categorySlug;
        categoryPath = "/urunler?kategori=" + Uri.EscapeDataString(categorySlug);
    }

    var seo = seoComposer.ForCatalogProduct(
        product,
        theme,
        ZestPublicUrl.GetPublicBaseUrl(request),
        "/urunler/" + product.Slug,
        siteContext.Current.Name,
        categoryTitle,
        categoryPath);
    var html = await catalogHtml
        .RenderDetailAsync(product, related, theme, seo, cancellationToken)
        .ConfigureAwait(false);
    return Results.Content(html, "text/html; charset=utf-8");
});

// Projeler — project CT liste/detay (galeri/PDF; sepet yok)
app.MapGet("/projeler", async (
    HttpRequest request,
    ICatalogStore catalog,
    ProjectPublicHtmlRenderer projectHtml,
    IZestTheme theme,
    IZestPublicSeoComposer seoComposer,
    IZestSiteContext siteContext,
    CancellationToken cancellationToken) =>
{
    var projects = await catalog
        .ListAsync(ZestCatalogAliases.Project, publishedOnly: true, cancellationToken)
        .ConfigureAwait(false);
    var seo = seoComposer.ForProjectList(
        theme,
        ZestPublicUrl.GetPublicBaseUrl(request),
        siteName: siteContext.Current.Name);
    var html = await projectHtml
        .RenderListAsync(projects, theme, seo, cancellationToken)
        .ConfigureAwait(false);
    return Results.Content(html, "text/html; charset=utf-8");
});

app.MapGet("/projeler/{slug}", async (
    HttpRequest request,
    string slug,
    ICatalogStore catalog,
    ProjectPublicHtmlRenderer projectHtml,
    IZestTheme theme,
    IZestPublicSeoComposer seoComposer,
    IZestSiteContext siteContext,
    CancellationToken cancellationToken) =>
{
    var project = await catalog
        .GetBySlugAsync(ZestCatalogAliases.Project, slug, publishedOnly: true, cancellationToken)
        .ConfigureAwait(false);
    if (project is null)
        return Results.NotFound();

    var seo = seoComposer.ForProjectDetail(
        project,
        theme,
        ZestPublicUrl.GetPublicBaseUrl(request),
        siteName: siteContext.Current.Name);
    var html = await projectHtml
        .RenderDetailAsync(project, theme, seo, cancellationToken)
        .ConfigureAwait(false);
    return Results.Content(html, "text/html; charset=utf-8");
});

// Yazılar — article CT liste/detay (full CPT yok; /{slug} DynamicPage ayrı kalır)
app.MapGet("/yazi", async (
    HttpRequest request,
    ICatalogStore catalog,
    ArticlePublicHtmlRenderer articleHtml,
    IZestTheme theme,
    IZestPublicSeoComposer seoComposer,
    IZestSiteContext siteContext,
    CancellationToken cancellationToken) =>
{
    var articles = await catalog
        .ListAsync(ZestCatalogAliases.Article, publishedOnly: true, cancellationToken)
        .ConfigureAwait(false);
    var seo = seoComposer.ForArticleList(
        theme,
        ZestPublicUrl.GetPublicBaseUrl(request),
        siteName: siteContext.Current.Name);
    var html = await articleHtml
        .RenderListAsync(articles, theme, seo, cancellationToken)
        .ConfigureAwait(false);
    return Results.Content(html, "text/html; charset=utf-8");
});

app.MapGet("/yazi/{slug}", async (
    HttpRequest request,
    string slug,
    ICatalogStore catalog,
    ArticlePublicHtmlRenderer articleHtml,
    IZestTheme theme,
    IZestPublicSeoComposer seoComposer,
    IZestSiteContext siteContext,
    CancellationToken cancellationToken) =>
{
    var article = await catalog
        .GetBySlugAsync(ZestCatalogAliases.Article, slug, publishedOnly: true, cancellationToken)
        .ConfigureAwait(false);
    if (article is null)
        return Results.NotFound();

    var seo = seoComposer.ForArticleDetail(
        article,
        theme,
        ZestPublicUrl.GetPublicBaseUrl(request),
        siteName: siteContext.Current.Name);
    var html = await articleHtml
        .RenderDetailAsync(article, theme, seo, cancellationToken)
        .ConfigureAwait(false);
    return Results.Content(html, "text/html; charset=utf-8");
});

// Live DynamicPage + tema zone HTML + pane assignment.
// Editör oturumu: Edit/Studio şeridi + opsiyonel ?zest_draft=1 taslak (Save ≠ Publish).
app.MapGet("/", async (
    HttpRequest request,
    IPagePublisher publisher,
    IPageDraftEditor drafts,
    IPublicLivePageRenderer pageRenderer,
    PublicEditorDraftRenderer draftRenderer,
    IZestTheme theme,
    IZestFeatureRegistry features,
    IThemePageRenderer themeRenderer,
    IPaneRegionAssignmentStore panes,
    IZestPublicSeoComposer seoComposer,
    IZestSiteContext siteContext,
    IPublicEditorSessionService editorSessions,
    IOptions<ZestHostOptions> hosts,
    CancellationToken cancellationToken) =>
{
    var baseUrl = ZestPublicUrl.GetPublicBaseUrl(request);
    var siteName = siteContext.Current.Name;
    var editor = PublicEditorEndpoints.TryGetEditorSession(request, editorSessions, out _);
    var wantDraft = editor && PublicEditorEndpoints.WantsDraft(request);

    if (wantDraft)
    {
        var draft = await PublicEditorEndpoints
            .FindDraftBySlugAsync(drafts, ContentsSeed.HomeSlug, cancellationToken)
            .ConfigureAwait(false);
        if (draft is not null)
        {
            var seo = seoComposer.ForLivePage(draft, theme, baseUrl, "/", siteName);
            var html = await draftRenderer
                .RenderDraftAsync(draft, theme, seo, cancellationToken)
                .ConfigureAwait(false);
            html = PublicEditorEndpoints.InjectChromeIfEditor(
                html, request, draft, showingDraft: true, hosts, features, editorActive: true);
            return Results.Content(html, "text/html; charset=utf-8");
        }
    }

    var live = await publisher.GetLiveBySlugAsync(ContentsSeed.HomeSlug, cancellationToken)
        .ConfigureAwait(false);
    if (live is not null)
    {
        var seo = seoComposer.ForLivePage(live, theme, baseUrl, "/", siteName);
        var html = await pageRenderer
            .RenderAsync(live, theme, seo, cancellationToken)
            .ConfigureAwait(false);
        html = PublicEditorEndpoints.InjectChromeIfEditor(
            html, request, live, showingDraft: false, hosts, features, editor);
        return Results.Content(html, "text/html; charset=utf-8");
    }

    if (editor)
    {
        var draftOnly = await PublicEditorEndpoints
            .FindDraftBySlugAsync(drafts, ContentsSeed.HomeSlug, cancellationToken)
            .ConfigureAwait(false);
        if (draftOnly is not null)
        {
            var seo = seoComposer.ForLivePage(draftOnly, theme, baseUrl, "/", siteName);
            var html = await draftRenderer
                .RenderDraftAsync(draftOnly, theme, seo, cancellationToken)
                .ConfigureAwait(false);
            html = PublicEditorEndpoints.InjectChromeIfEditor(
                html, request, draftOnly, showingDraft: true, hosts, features, editorActive: true);
            return Results.Content(html, "text/html; charset=utf-8");
        }
    }

    // Seed yoksa tema stub (smoke / boş DB) + atanmış pane'ler
    var assigned = await panes.RenderAssignedZonesAsync(theme, cancellationToken).ConfigureAwait(false);
    var zones = DefaultThemeZoneContent.Build(theme, features, assignedZoneHtml: assigned);
    var stubSeo = seoComposer.ForSimple(
        theme,
        baseUrl,
        "/",
        theme.Manifest.Name,
        theme.Manifest.Description,
        siteName: siteName);
    return Results.Content(themeRenderer.Render(theme, zones, seo: stubSeo), "text/html; charset=utf-8");
});

app.MapGet("/{slug}", async (
    HttpRequest request,
    string slug,
    IPagePublisher publisher,
    IPageDraftEditor drafts,
    IPublicLivePageRenderer pageRenderer,
    PublicEditorDraftRenderer draftRenderer,
    IZestTheme theme,
    IZestPublicSeoComposer seoComposer,
    IZestSiteContext siteContext,
    IZestCultureContext cultureContext,
    IZestContentCultureAssociationStore associations,
    IZestFeatureRegistry features,
    IPublicEditorSessionService editorSessions,
    IOptions<ZestHostOptions> hosts,
    CancellationToken cancellationToken) =>
{
    if (IsReservedPublicPath(slug))
        return Results.NotFound();

    var lookup = associations.ResolveLookup(
        ZestContentCultureKinds.Page, slug, cultureContext.ContentCultureName);
    var editor = PublicEditorEndpoints.TryGetEditorSession(request, editorSessions, out _);
    var wantDraft = editor && PublicEditorEndpoints.WantsDraft(request);
    var baseUrl = ZestPublicUrl.GetPublicBaseUrl(request);
    var siteName = siteContext.Current.Name;
    var path = "/" + slug;

    if (wantDraft)
    {
        var draft = await PublicEditorEndpoints
            .FindDraftBySlugAsync(drafts, lookup.LookupSlug, cancellationToken)
            .ConfigureAwait(false);
        if (draft is not null)
        {
            var seo = seoComposer.ForLivePage(draft, theme, baseUrl, path, siteName);
            var html = await draftRenderer
                .RenderDraftAsync(draft, theme, seo, cancellationToken)
                .ConfigureAwait(false);
            html = PublicEditorEndpoints.InjectChromeIfEditor(
                html, request, draft, showingDraft: true, hosts, features, editorActive: true);
            return Results.Content(html, "text/html; charset=utf-8");
        }
    }

    var live = await publisher.GetLiveBySlugAsync(lookup.LookupSlug, cancellationToken).ConfigureAwait(false);
    if (live is not null)
    {
        var seo = seoComposer.ForLivePage(live, theme, baseUrl, path, siteName);
        var html = await pageRenderer
            .RenderAsync(live, theme, seo, cancellationToken)
            .ConfigureAwait(false);
        html = PublicEditorEndpoints.InjectChromeIfEditor(
            html, request, live, showingDraft: false, hosts, features, editor);
        return Results.Content(html, "text/html; charset=utf-8");
    }

    if (editor)
    {
        var draftOnly = await PublicEditorEndpoints
            .FindDraftBySlugAsync(drafts, lookup.LookupSlug, cancellationToken)
            .ConfigureAwait(false);
        if (draftOnly is not null)
        {
            var seo = seoComposer.ForLivePage(draftOnly, theme, baseUrl, path, siteName);
            var html = await draftRenderer
                .RenderDraftAsync(draftOnly, theme, seo, cancellationToken)
                .ConfigureAwait(false);
            html = PublicEditorEndpoints.InjectChromeIfEditor(
                html, request, draftOnly, showingDraft: true, hosts, features, editorActive: true);
            return Results.Content(html, "text/html; charset=utf-8");
        }
    }

    return Results.NotFound();
});

// RCL Static Web Assets (P2) — host wwwroot UseStaticFiles yanında
app.MapZestStaticAssets();

app.Run();

static bool IsReservedPublicPath(string slug) =>
    slug.StartsWith('_') ||
    string.Equals(slug, "api", StringComparison.OrdinalIgnoreCase) ||
    string.Equals(slug, "themes", StringComparison.OrdinalIgnoreCase) ||
    string.Equals(slug, "_content", StringComparison.OrdinalIgnoreCase) ||
    string.Equals(slug, "hubs", StringComparison.OrdinalIgnoreCase) ||
    string.Equals(slug, "urunler", StringComparison.OrdinalIgnoreCase) ||
    string.Equals(slug, "projeler", StringComparison.OrdinalIgnoreCase) ||
    string.Equals(slug, "yazi", StringComparison.OrdinalIgnoreCase) ||
    string.Equals(slug, "teklif", StringComparison.OrdinalIgnoreCase) ||
    string.Equals(slug, "partner", StringComparison.OrdinalIgnoreCase) ||
    string.Equals(slug, "kvkk", StringComparison.OrdinalIgnoreCase) ||
    string.Equals(slug, "robots.txt", StringComparison.OrdinalIgnoreCase) ||
    string.Equals(slug, "sitemap.xml", StringComparison.OrdinalIgnoreCase);
// `_zest/*` MapGet’ler slug rotasından önce bağlanır; reserved list `_` ile de korunur.
