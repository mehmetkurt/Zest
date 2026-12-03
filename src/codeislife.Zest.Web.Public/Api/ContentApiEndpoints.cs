using codeislife.Zest.Core.Api;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Forms;
using codeislife.Zest.Core.Localization;
using codeislife.Zest.Infrastructure.ContentTypes;

namespace codeislife.Zest.Web.Public.Api;

/// <summary>
/// Content API Minimal endpoints — <see cref="ZestApiSurfaces.ContentPrefix"/>.
/// Yalnızca yayınlanmış içerik (+ public form submit); Admin/draft karışmaz.
/// </summary>
public static class ContentApiEndpoints
{
    public static IEndpointRouteBuilder MapZestContentApi(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup(ZestApiSurfaces.ContentPrefix);

        MapPages(api);
        MapForms(api);
        MapCatalog(api);

        return app;
    }

    private static void MapPages(RouteGroupBuilder api)
    {
        api.MapGet("/pages/{slug}", async (
            string slug,
            IPagePublisher publisher,
            IZestCultureContext cultureContext,
            IZestContentCultureAssociationStore associations,
            CancellationToken cancellationToken) =>
        {
            var lookup = associations.ResolveLookup(
                ZestContentCultureKinds.Page, slug, cultureContext.ContentCultureName);
            var page = await publisher.GetLiveBySlugAsync(lookup.LookupSlug, cancellationToken)
                .ConfigureAwait(false);
            if (page is null)
                return Results.NotFound();

            // Content yüzeyi: draftRows / hasUnpublishedChanges yok
            return Results.Json(new
            {
                id = page.Id,
                title = page.Title,
                slug = page.Slug,
                requestSlug = lookup.RequestSlug,
                lookupSlug = lookup.LookupSlug,
                contentCultureName = lookup.ContentCultureName,
                associationKey = lookup.AssociationKey,
                alternates = lookup.Alternates.Select(a => new
                {
                    culture = a.CultureName,
                    slug = a.Slug,
                    lookupSlug = a.LookupSlug
                }),
                status = page.Status.ToString(),
                rows = page.LiveRows ?? [],
                latestRevisionNumber = page.LatestRevisionNumber,
                publishedAtUtc = page.PublishedAtUtc
            });
        });
    }

    private static void MapForms(RouteGroupBuilder api)
    {
        api.MapGet("/forms/{slug}", async (string slug, IFormRuntime forms, CancellationToken cancellationToken) =>
        {
            var definition = await forms.GetPublishedDefinitionBySlugAsync(slug, cancellationToken).ConfigureAwait(false);
            if (definition is null)
                return Results.NotFound();

            return Results.Json(new
            {
                id = definition.Id,
                name = definition.Name,
                slug = definition.Slug,
                description = definition.Description,
                steps = definition.Steps.Select(s => new
                {
                    key = s.Key,
                    title = s.Title,
                    sortOrder = s.SortOrder
                }),
                fields = definition.Fields.Select(f => new
                {
                    key = f.Key,
                    label = f.Label,
                    fieldType = f.FieldType.ToString(),
                    required = f.Required,
                    placeholder = f.Placeholder,
                    options = f.Options,
                    sortOrder = f.SortOrder,
                    stepKey = f.StepKey,
                    visibleWhenFieldKey = f.VisibleWhenFieldKey,
                    visibleWhenEquals = f.VisibleWhenEquals
                })
            });
        });

        api.MapPost("/forms/{slug}/submit", async (
            string slug,
            HttpRequest request,
            IFormRuntime forms,
            CancellationToken cancellationToken) =>
        {
            IReadOnlyDictionary<string, string?> values;
            if (request.HasFormContentType)
            {
                var form = await request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
                values = form
                    .Where(kv => !string.Equals(kv.Key, "__RequestVerificationToken", StringComparison.OrdinalIgnoreCase))
                    .ToDictionary(kv => kv.Key, kv => (string?)kv.Value.ToString(), StringComparer.OrdinalIgnoreCase);
            }
            else
            {
                var body = await request.ReadFromJsonAsync<Dictionary<string, string?>>(cancellationToken: cancellationToken)
                    .ConfigureAwait(false);
                if (body is null)
                    return Results.BadRequest(new { error = "JSON veya form-urlencoded body bekleniyor." });
                values = body;
            }

            var result = await forms.SubmitAsync(slug, values, cancellationToken).ConfigureAwait(false);
            if (!result.Succeeded)
                return Results.ValidationProblem(result.Errors.ToDictionary(kv => kv.Key, kv => new[] { kv.Value }));

            return Results.Created($"{ZestApiSurfaces.ContentPrefix}/forms/{slug}/submissions/{result.Submission!.Id}", new
            {
                id = result.Submission.Id,
                formId = result.Submission.FormId,
                formSlug = result.Submission.FormSlug,
                submittedAtUtc = result.Submission.SubmittedAtUtc
            });
        });
    }

    private static void MapCatalog(RouteGroupBuilder api)
    {
        api.MapGet("/products", async (
            string? kategori,
            string? q,
            string? sirala,
            ICatalogStore catalog,
            CancellationToken cancellationToken) =>
        {
            var products = await catalog
                .ListAsync(ZestCatalogAliases.Product, publishedOnly: true, cancellationToken)
                .ConfigureAwait(false);
            products = CatalogProductQuery.Apply(products, kategori, q, sirala);
            return Results.Json(products.Select(ToCatalogApi));
        });

        api.MapGet("/products/{slug}", async (
            string slug,
            ICatalogStore catalog,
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
            var related = new List<object>();
            foreach (var relatedSlug in relatedSlugs)
            {
                if (string.Equals(relatedSlug, product.Slug, StringComparison.OrdinalIgnoreCase))
                    continue;
                var item = await catalog
                    .GetBySlugAsync(ZestCatalogAliases.Product, relatedSlug, publishedOnly: true, cancellationToken)
                    .ConfigureAwait(false);
                if (item is not null)
                    related.Add(ToCatalogApi(item));
            }

            return Results.Json(new
            {
                product = ToCatalogApi(product),
                requestSlug = lookup.RequestSlug,
                lookupSlug = lookup.LookupSlug,
                contentCultureName = lookup.ContentCultureName,
                associationKey = lookup.AssociationKey,
                alternates = lookup.Alternates.Select(a => new
                {
                    culture = a.CultureName,
                    slug = a.Slug,
                    lookupSlug = a.LookupSlug
                }),
                related
            });
        });

        api.MapGet("/product-categories", async (
            ICatalogStore catalog,
            CancellationToken cancellationToken) =>
        {
            var categories = await catalog
                .ListAsync(ZestCatalogAliases.ProductCategory, publishedOnly: true, cancellationToken)
                .ConfigureAwait(false);
            return Results.Json(categories.Select(ToCatalogApi));
        });

        api.MapGet("/projects", async (
            ICatalogStore catalog,
            CancellationToken cancellationToken) =>
        {
            var projects = await catalog
                .ListAsync(ZestCatalogAliases.Project, publishedOnly: true, cancellationToken)
                .ConfigureAwait(false);
            return Results.Json(projects.Select(ToCatalogApi));
        });

        api.MapGet("/projects/{slug}", async (
            string slug,
            ICatalogStore catalog,
            CancellationToken cancellationToken) =>
        {
            var project = await catalog
                .GetBySlugAsync(ZestCatalogAliases.Project, slug, publishedOnly: true, cancellationToken)
                .ConfigureAwait(false);
            if (project is null)
                return Results.NotFound();

            var gallery = ProjectGalleryJson.Parse(
                project.Values.TryGetValue(ZestCatalogFieldKeys.GalleryJson, out var raw) ? raw : null);
            return Results.Json(new
            {
                project = ToCatalogApi(project),
                gallery = gallery.Select(g => new
                {
                    title = g.Title,
                    caption = g.Caption,
                    imageSrc = g.ImageSrc,
                    imageAlt = g.ImageAlt,
                    href = g.Href
                })
            });
        });

        api.MapGet("/articles", async (
            ICatalogStore catalog,
            CancellationToken cancellationToken) =>
        {
            var articles = await catalog
                .ListAsync(ZestCatalogAliases.Article, publishedOnly: true, cancellationToken)
                .ConfigureAwait(false);
            return Results.Json(articles.Select(ToCatalogApi));
        });

        api.MapGet("/articles/{slug}", async (
            string slug,
            ICatalogStore catalog,
            CancellationToken cancellationToken) =>
        {
            var article = await catalog
                .GetBySlugAsync(ZestCatalogAliases.Article, slug, publishedOnly: true, cancellationToken)
                .ConfigureAwait(false);
            if (article is null)
                return Results.NotFound();

            return Results.Json(new { article = ToCatalogApi(article) });
        });
    }

    private static object ToCatalogApi(CatalogEntryDocument entry) => new
    {
        id = entry.Id,
        contentTypeAlias = entry.ContentTypeAlias,
        title = entry.Title,
        slug = entry.Slug,
        values = entry.Values,
        updatedAtUtc = entry.UpdatedAtUtc
    };
}
