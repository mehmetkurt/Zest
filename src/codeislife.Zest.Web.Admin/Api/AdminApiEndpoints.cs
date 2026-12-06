using System.Security.Claims;
using codeislife.Zest.Core.Api;
using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Forms;
using codeislife.Zest.Core.Installation;
using codeislife.Zest.Core.Localization;
using codeislife.Zest.Core.Media;
using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Sites;
using codeislife.Zest.Core.Studio;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Updates;
using codeislife.Zest.Core.Widgets;
using codeislife.Zest.Infrastructure.Installation;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Web.Admin.Api;

/// <summary>
/// Admin API Minimal endpoints — <see cref="ZestApiSurfaces.AdminPrefix"/>.
/// Kimlikli yönetim; draft (edit) ≠ publish yetkisi; Content API ile karıştırılmaz.
/// </summary>
public static class AdminApiEndpoints
{
    public static IEndpointRouteBuilder MapZestAdminApi(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup(ZestApiSurfaces.AdminPrefix)
            .RequireAuthorization();

        MapMe(api);
        MapFeatures(api);
        MapPages(api);
        MapStudio(api);
        MapMedia(api);
        MapForms(api);
        MapContentTypes(api);
        MapCatalog(api);
        MapPanes(api);
        MapUpdates(api);
        MapSettings(api);
        MapUsers(api);

        return app;
    }

    private static void MapStudio(RouteGroupBuilder api)
    {
        var studio = api.MapGroup("/studio")
            .RequireAuthorization(ZestAuthPolicies.CanEdit);

        studio.MapGet("/pages/{pageId:guid}/descriptor", async (
            Guid pageId,
            IZestStudioDocumentComposer composer,
            CancellationToken cancellationToken) =>
        {
            var doc = await composer.ComposeAsync(pageId, cancellationToken).ConfigureAwait(false);
            return doc is null ? Results.NotFound() : Results.Json(doc);
        });

        // A5 — Relation picker lookup (CanEdit; katalog CT yetkisi gerekmez)
        studio.MapGet("/relations", async (
            string? target,
            IPageDraftEditor drafts,
            ICatalogStore catalog,
            CancellationToken cancellationToken) =>
        {
            var relation = string.IsNullOrWhiteSpace(target) ? "catalog" : target.Trim();
            if (StudioRelationLookup.IsPageTarget(relation))
            {
                var pages = await drafts.ListDraftsAsync(cancellationToken).ConfigureAwait(false);
                var pageItems = pages.Select(p => new StudioRelationLookupItemDocument
                {
                    Id = p.Id.ToString("D"),
                    Label = p.Title,
                    Value = p.Slug,
                    Secondary = p.Status.ToString(),
                    Kind = StudioRelationLookup.TargetPage
                });
                return Results.Json(new { target = StudioRelationLookup.TargetPage, items = pageItems });
            }

            var typeFilter = StudioRelationLookup.CatalogTypeFilter(relation);
            var entries = await catalog.ListAsync(typeFilter, publishedOnly: false, cancellationToken)
                .ConfigureAwait(false);
            var items = entries.Select(e => new StudioRelationLookupItemDocument
            {
                Id = e.Id.ToString("D"),
                Label = e.Title,
                Value = e.Slug,
                Secondary = e.ContentTypeAlias,
                Kind = "catalog"
            });
            return Results.Json(new
            {
                target = typeFilter ?? StudioRelationLookup.TargetCatalog,
                items
            });
        });

        studio.MapGet("/relations/paths", (string? target) =>
        {
            var relation = string.IsNullOrWhiteSpace(target) ? "product" : target.Trim();
            return Results.Json(new
            {
                target = relation,
                paths = StudioRelationLookup.RelatedPathSuggestions(relation)
            });
        });
    }

    private static void MapMe(RouteGroupBuilder api)
    {
        api.MapGet("/me", (
            ClaimsPrincipal user,
            IZestSiteContext siteContext,
            IZestCultureContext cultureContext,
            IZestContentCultureAssociationStore associations,
            IOptions<ZestAuthOptions> authOptions) =>
        {
            var permissions = user.GetZestPermissions();
            var site = siteContext.Current;
            var culture = cultureContext.Current;
            var mode = authOptions.Value.Mode;
            var contentCulture = cultureContext.ContentCultureName;

            return Results.Json(new
            {
                userName = user.Identity?.Name,
                displayName = user.GetZestDisplayName(),
                authMode = mode.ToString(),
                permissions,
                canEdit = user.CanEdit(),
                canPublish = user.CanPublish(),
                canManageMedia = user.CanManageMedia(),
                canManageForms = user.CanManageForms(),
                canManageContentTypes = user.CanManageContentTypes(),
                canManagePanes = user.CanManagePanes(),
                canRunUpdates = user.CanRunUpdates(),
                canManageSettings = user.CanManageSettings(),
                canManageUsers = user.CanManageUsers(),
                site = new
                {
                    id = site.Id,
                    name = site.Name,
                    hostName = site.HostName,
                    defaultCultureName = site.DefaultCultureName
                },
                culture = new
                {
                    name = culture.Name,
                    uiCultureName = cultureContext.UiCultureName,
                    contentCultureName = contentCulture
                },
                contentAssociations = new
                {
                    count = associations.All.Count,
                    forContentCulture = associations.ListByCulture(contentCulture).Count
                }
            });
        });
    }

    private static void MapFeatures(RouteGroupBuilder api)
    {
        api.MapGet("/features", (IZestFeatureRegistry registry) =>
            Results.Json(registry.Features.Select(f => new
            {
                id = f.Manifest.Id,
                name = f.Manifest.Name,
                version = f.Manifest.Version,
                kind = f.Manifest.Kind,
                state = registry.GetState(f.Manifest.Id).ToString()
            })));
    }

    private static void MapPages(RouteGroupBuilder api)
    {
        var pages = api.MapGroup("/pages")
            .RequireAuthorization(ZestAuthPolicies.CanEdit);

        pages.MapGet("", async (IPageDraftEditor drafts, CancellationToken cancellationToken) =>
        {
            var list = await drafts.ListDraftsAsync(cancellationToken).ConfigureAwait(false);
            return Results.Json(list.Select(ToAdminPageSummary));
        });

        pages.MapGet("/{id:guid}", async (Guid id, IPageDraftEditor drafts, CancellationToken cancellationToken) =>
        {
            var page = await drafts.GetDraftAsync(id, cancellationToken).ConfigureAwait(false);
            return page is null ? Results.NotFound() : Results.Json(ToAdminPage(page));
        });

        pages.MapPost("", async (CreatePageRequest? request, IPageDraftEditor drafts, CancellationToken cancellationToken) =>
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Title))
                return Results.BadRequest(new { error = "title gerekli." });

            try
            {
                var created = await drafts.CreateAsync(request.Title, request.Slug, cancellationToken)
                    .ConfigureAwait(false);
                return Results.Created($"{ZestApiSurfaces.AdminPrefix}/pages/{created.Id}", ToAdminPage(created));
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        pages.MapPut("/{id:guid}/draft", async (
            Guid id,
            SaveDraftRequest? request,
            IPageDraftEditor drafts,
            CancellationToken cancellationToken) =>
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Slug))
                return Results.BadRequest(new { error = "title ve slug gerekli." });

            try
            {
                var saved = await drafts.SaveDraftAsync(
                        id,
                        request.Title,
                        request.Slug,
                        request.Rows ?? [],
                        cancellationToken)
                    .ConfigureAwait(false);
                return Results.Json(ToAdminPage(saved));
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        pages.MapGet("/{id:guid}/revisions", async (
            Guid id,
            IPageDraftEditor drafts,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var revisions = await drafts.ListRevisionsAsync(id, cancellationToken).ConfigureAwait(false);
                return Results.Json(revisions.Select(ToAdminRevisionSummary));
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
        });

        pages.MapPost("/{id:guid}/revisions/{revisionId:guid}/restore", async (
            Guid id,
            Guid revisionId,
            IPageDraftEditor drafts,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var restored = await drafts.RestoreRevisionAsync(id, revisionId, cancellationToken)
                    .ConfigureAwait(false);
                return Results.Json(ToAdminPage(restored));
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        pages.MapPost("/{id:guid}/publish", async (
            Guid id,
            PublishPageRequest? request,
            IPagePublisher publisher,
            CancellationToken cancellationToken) =>
        {
            try
            {
                var revision = await publisher.PublishAsync(id, request?.Note, cancellationToken)
                    .ConfigureAwait(false);
                return Results.Json(new
                {
                    id = revision.Id,
                    pageId = revision.PageId,
                    number = revision.Number,
                    title = revision.Title,
                    slug = revision.Slug,
                    note = revision.Note,
                    createdAtUtc = revision.CreatedAtUtc
                });
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        }).RequireAuthorization(ZestAuthPolicies.CanPublish);

        pages.MapPost("/{id:guid}/unpublish", async (
            Guid id,
            IPagePublisher publisher,
            CancellationToken cancellationToken) =>
        {
            try
            {
                await publisher.UnpublishAsync(id, cancellationToken).ConfigureAwait(false);
                return Results.NoContent();
            }
            catch (KeyNotFoundException)
            {
                return Results.NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        }).RequireAuthorization(ZestAuthPolicies.CanPublish);
    }

    private static void MapMedia(RouteGroupBuilder api)
    {
        var media = api.MapGroup("/media")
            .RequireAuthorization(ZestAuthPolicies.CanManageMedia);

        media.MapGet("", async (
            bool? altMissing,
            IMediaLibrary library,
            IMediaAltInventory altInventory,
            CancellationToken cancellationToken) =>
        {
            if (altMissing == true)
            {
                var missing = await altInventory.ListMissingAltAsync(cancellationToken).ConfigureAwait(false);
                return Results.Json(missing.Select(a => ToMediaApi(a)));
            }

            var assets = await library.ListAsync(cancellationToken).ConfigureAwait(false);
            return Results.Json(assets.Select(a => ToMediaApi(a)));
        });

        media.MapGet("/alt-missing", async (
            IMediaAltInventory altInventory,
            CancellationToken cancellationToken) =>
        {
            var missing = await altInventory.ListMissingAltAsync(cancellationToken).ConfigureAwait(false);
            return Results.Json(new
            {
                count = missing.Count,
                inventoryPath = "/admin/media?altMissing=1",
                items = missing.Select(a => ToMediaApi(a))
            });
        });

        media.MapGet("/{id:guid}", async (Guid id, IMediaLibrary library, CancellationToken cancellationToken) =>
        {
            var asset = await library.GetAsync(id, cancellationToken).ConfigureAwait(false);
            return asset is null ? Results.NotFound() : Results.Json(ToMediaApi(asset));
        });

        media.MapGet("/{id:guid}/content", async (
            Guid id,
            string? variant,
            IMediaLibrary library,
            CancellationToken cancellationToken) =>
        {
            var asset = await library.GetAsync(id, cancellationToken).ConfigureAwait(false);
            if (asset is null)
                return Results.NotFound();

            var stream = await library.OpenContentAsync(id, variant, cancellationToken).ConfigureAwait(false);
            if (stream is null)
                return Results.NotFound();

            var isOriginal = MediaVariants.IsOriginal(variant);
            var contentType = isOriginal
                ? asset.ContentType
                : asset.Variants.FirstOrDefault(v =>
                      string.Equals(v.Name, MediaVariants.Normalize(variant!), StringComparison.OrdinalIgnoreCase))
                  ?.ContentType
                  ?? MediaVariants.DeliveryContentType;

            var ext = isOriginal
                ? Path.GetExtension(asset.FileName)
                : (contentType.Equals(MediaVariants.LegacyJpegContentType, StringComparison.OrdinalIgnoreCase)
                    ? MediaVariants.LegacyJpegExtension
                    : MediaVariants.DeliveryExtension);
            var downloadName = isOriginal
                ? asset.FileName
                : $"{Path.GetFileNameWithoutExtension(asset.FileName)}-{MediaVariants.Normalize(variant!)}{ext}";

            return Results.File(stream, contentType, fileDownloadName: downloadName, enableRangeProcessing: true);
        });

        media.MapPost("", async (
            HttpRequest request,
            IMediaLibrary library,
            IOptions<ZestMediaOptions> mediaOptions,
            CancellationToken cancellationToken) =>
        {
            if (!request.HasFormContentType)
                return Results.BadRequest(new { error = "multipart/form-data bekleniyor." });

            var form = await request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
            var file = form.Files.GetFile("file") ?? form.Files.FirstOrDefault();
            if (file is null || file.Length == 0)
                return Results.BadRequest(new { error = "Dosya gerekli." });

            var altText = form["altText"].FirstOrDefault();
            var title = form["title"].FirstOrDefault();

            var contentType = string.IsNullOrWhiteSpace(file.ContentType)
                ? "application/octet-stream"
                : file.ContentType;

            try
            {
                MediaAltRules.EnsureAltOrThrow(contentType, altText, mediaOptions.Value.RequireAlt);
            }
            catch (MediaAltRequiredException ex)
            {
                return Results.BadRequest(new
                {
                    error = ex.Message,
                    code = MediaAltRules.MissingAltRequiredCode,
                    requireAlt = true
                });
            }

            await using var stream = file.OpenReadStream();
            var asset = await library.UploadAsync(
                    file.FileName,
                    contentType,
                    stream,
                    title,
                    altText,
                    cancellationToken)
                .ConfigureAwait(false);

            var warnings = mediaOptions.Value.RequireAlt
                ? Array.Empty<string>()
                : MediaAltRules.CollectUploadWarnings(contentType, altText);
            return Results.Created(
                $"{ZestApiSurfaces.AdminPrefix}/media/{asset.Id}",
                ToMediaApi(asset, warnings));
        });

        media.MapPost("/{id:guid}/regenerate", async (
            Guid id,
            bool? force,
            IMediaLibrary library,
            CancellationToken cancellationToken) =>
        {
            var asset = await library
                .RegenerateVariantsAsync(id, force ?? false, cancellationToken)
                .ConfigureAwait(false);
            return asset is null ? Results.NotFound() : Results.Json(ToMediaApi(asset));
        });

        media.MapDelete("/{id:guid}", async (Guid id, IMediaLibrary library, CancellationToken cancellationToken) =>
        {
            var deleted = await library.DeleteAsync(id, cancellationToken).ConfigureAwait(false);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }

    private static void MapForms(RouteGroupBuilder api)
    {
        var formsGroup = api.MapGroup("/forms")
            .RequireAuthorization(ZestAuthPolicies.CanManageForms);

        formsGroup.MapGet("", async (IFormRuntime forms, CancellationToken cancellationToken) =>
        {
            var definitions = await forms.ListDefinitionsAsync(cancellationToken).ConfigureAwait(false);
            return Results.Json(definitions.Select(ToFormApi));
        });

        formsGroup.MapGet("/{id:guid}", async (Guid id, IFormRuntime forms, CancellationToken cancellationToken) =>
        {
            var definition = await forms.GetDefinitionAsync(id, cancellationToken).ConfigureAwait(false);
            return definition is null ? Results.NotFound() : Results.Json(ToFormApi(definition));
        });

        formsGroup.MapPost("", async (
            CreateFormRequest? request,
            IFormRuntime forms,
            ClaimsPrincipal user,
            CancellationToken cancellationToken) =>
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Name))
                return Results.BadRequest(new { error = "name gerekli." });

            if (request.Publish && !user.CanPublish())
                return Results.Forbid();

            var fields = (request.Fields is { Count: > 0 } ? request.Fields : DefaultContactFields())
                .Select(ToFieldInput)
                .ToList();
            var steps = (request.Steps ?? [])
                .Select(ToStepInput)
                .ToList();

            try
            {
                var created = await forms.CreateDefinitionAsync(
                        request.Name,
                        request.Slug,
                        request.Description,
                        fields,
                        request.Publish,
                        steps,
                        cancellationToken)
                    .ConfigureAwait(false);
                return Results.Created($"{ZestApiSurfaces.AdminPrefix}/forms/{created.Id}", ToFormApi(created));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        formsGroup.MapPut("/{id:guid}", async (
            Guid id,
            UpdateFormRequest? request,
            IFormRuntime forms,
            ClaimsPrincipal user,
            CancellationToken cancellationToken) =>
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Name))
                return Results.BadRequest(new { error = "name gerekli." });
            if (request.Fields is null || request.Fields.Count == 0)
                return Results.BadRequest(new { error = "fields gerekli." });

            if (request.Publish == true && !user.CanPublish())
                return Results.Forbid();

            try
            {
                var updated = await forms.UpdateDefinitionAsync(
                        id,
                        request.Name,
                        request.Slug,
                        request.Description,
                        request.Fields.Select(ToFieldInput).ToList(),
                        request.Publish,
                        (request.Steps ?? []).Select(ToStepInput).ToList(),
                        cancellationToken)
                    .ConfigureAwait(false);
                return updated is null ? Results.NotFound() : Results.Json(ToFormApi(updated));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        formsGroup.MapDelete("/{id:guid}", async (Guid id, IFormRuntime forms, CancellationToken cancellationToken) =>
        {
            var deleted = await forms.DeleteDefinitionAsync(id, cancellationToken).ConfigureAwait(false);
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        formsGroup.MapGet("/{id:guid}/submissions", async (Guid id, IFormRuntime forms, CancellationToken cancellationToken) =>
        {
            var definition = await forms.GetDefinitionAsync(id, cancellationToken).ConfigureAwait(false);
            if (definition is null)
                return Results.NotFound();

            var submissions = await forms.ListSubmissionsAsync(id, cancellationToken).ConfigureAwait(false);
            return Results.Json(submissions.Select(ToSubmissionApi));
        });

        // Admin smoke — Content submit Public Content API’de
        formsGroup.MapPost("/{slug}/submit", async (
            string slug,
            HttpRequest request,
            IFormRuntime forms,
            CancellationToken cancellationToken) =>
        {
            IReadOnlyDictionary<string, string?> values;
            if (request.HasFormContentType)
            {
                var form = await request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
                values = form.ToDictionary(
                    kv => kv.Key,
                    kv => (string?)kv.Value.ToString(),
                    StringComparer.OrdinalIgnoreCase);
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

            return Results.Created(
                $"{ZestApiSurfaces.AdminPrefix}/forms/{result.Submission!.FormId}/submissions",
                ToSubmissionApi(result.Submission));
        });
    }

    private static void MapContentTypes(RouteGroupBuilder api)
    {
        var contentTypes = api.MapGroup("/content-types")
            .RequireAuthorization(ZestAuthPolicies.CanManageContentTypes);

        contentTypes.MapGet("", async (IContentTypeRegistry registry, CancellationToken cancellationToken) =>
        {
            var types = await registry.ListAsync(cancellationToken).ConfigureAwait(false);
            return Results.Json(types.Select(ToContentTypeApi));
        });

        contentTypes.MapGet("/{alias}", async (
            string alias,
            IContentTypeRegistry registry,
            CancellationToken cancellationToken) =>
        {
            var type = await registry.GetByAliasAsync(alias, cancellationToken).ConfigureAwait(false);
            return type is null ? Results.NotFound() : Results.Json(ToContentTypeApi(type));
        });

        contentTypes.MapPost("", async (
            RegisterContentTypeRequest? request,
            IContentTypeRegistry registry,
            CancellationToken cancellationToken) =>
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Alias) || string.IsNullOrWhiteSpace(request.Name))
                return Results.BadRequest(new { error = "alias ve name gerekli." });

            try
            {
                var fields = (request.Fields ?? [])
                    .Select(f => new ContentTypeFieldInput
                    {
                        Key = f.Key,
                        Label = f.Label,
                        FieldKind = Enum.TryParse<ContentTypeFieldKind>(f.FieldKind, ignoreCase: true, out var kind)
                            ? kind
                            : ContentTypeFieldKind.Text,
                        Required = f.Required,
                        SortOrder = f.SortOrder
                    })
                    .ToList();

                var created = await registry.RegisterAsync(
                        request.Alias,
                        request.Name,
                        request.Description,
                        request.UsesCanvas,
                        fields,
                        cancellationToken)
                    .ConfigureAwait(false);

                return Results.Created(
                    $"{ZestApiSurfaces.AdminPrefix}/content-types/{created.Alias}",
                    ToContentTypeApi(created));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });
    }

    private static void MapCatalog(RouteGroupBuilder api)
    {
        var catalog = api.MapGroup("/catalog")
            .RequireAuthorization(ZestAuthPolicies.CanManageContentTypes);

        catalog.MapGet("", async (
            string? type,
            ICatalogStore store,
            CancellationToken cancellationToken) =>
        {
            var items = await store.ListAsync(type, publishedOnly: false, cancellationToken).ConfigureAwait(false);
            return Results.Json(items.Select(ToCatalogApi));
        });

        catalog.MapGet("/{id:guid}", async (
            Guid id,
            ICatalogStore store,
            CancellationToken cancellationToken) =>
        {
            var item = await store.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            return item is null ? Results.NotFound() : Results.Json(ToCatalogApi(item));
        });

        catalog.MapPost("", async (
            CatalogUpsertRequest? request,
            ClaimsPrincipal user,
            ICatalogStore store,
            CancellationToken cancellationToken) =>
        {
            if (request is null
                || string.IsNullOrWhiteSpace(request.ContentTypeAlias)
                || string.IsNullOrWhiteSpace(request.Title))
                return Results.BadRequest(new { error = "contentTypeAlias ve title gerekli." });

            if (request.Publish == true && !user.CanPublish())
                return Results.Forbid();

            try
            {
                var created = await store.CreateAsync(
                        new CatalogEntryInput
                        {
                            ContentTypeAlias = request.ContentTypeAlias,
                            Title = request.Title,
                            Slug = request.Slug,
                            Publish = request.Publish == true && user.CanPublish(),
                            Values = request.Values
                        },
                        cancellationToken)
                    .ConfigureAwait(false);
                return Results.Created(
                    $"{ZestApiSurfaces.AdminPrefix}/catalog/{created.Id}",
                    ToCatalogApi(created));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        catalog.MapPut("/{id:guid}", async (
            Guid id,
            CatalogUpsertRequest? request,
            ClaimsPrincipal user,
            ICatalogStore store,
            CancellationToken cancellationToken) =>
        {
            if (request is null || string.IsNullOrWhiteSpace(request.Title))
                return Results.BadRequest(new { error = "title gerekli." });

            if (request.Publish == true && !user.CanPublish())
                return Results.Forbid();

            try
            {
                var updated = await store.UpdateAsync(
                        id,
                        new CatalogEntryInput
                        {
                            ContentTypeAlias = request.ContentTypeAlias ?? ZestCatalogAliases.Product,
                            Title = request.Title,
                            Slug = request.Slug,
                            Publish = user.CanPublish() ? request.Publish : null,
                            Values = request.Values
                        },
                        cancellationToken)
                    .ConfigureAwait(false);
                return updated is null ? Results.NotFound() : Results.Json(ToCatalogApi(updated));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        catalog.MapDelete("/{id:guid}", async (
            Guid id,
            ICatalogStore store,
            CancellationToken cancellationToken) =>
        {
            var deleted = await store.DeleteAsync(id, cancellationToken).ConfigureAwait(false);
            return deleted ? Results.NoContent() : Results.NotFound();
        });
    }

    private static void MapPanes(RouteGroupBuilder api)
    {
        var panes = api.MapGroup("/panes")
            .RequireAuthorization(ZestAuthPolicies.CanManagePanes);

        panes.MapGet("", async (IPaneRegionAssignmentStore store, CancellationToken cancellationToken) =>
        {
            var items = await store.ListAsync(cancellationToken).ConfigureAwait(false);
            return Results.Json(items.Select(ToPaneAssignmentApi));
        });

        panes.MapGet("/{id:guid}", async (
            Guid id,
            IPaneRegionAssignmentStore store,
            CancellationToken cancellationToken) =>
        {
            var item = await store.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            return item is null ? Results.NotFound() : Results.Json(ToPaneAssignmentApi(item));
        });

        panes.MapPost("", async (
            AssignPaneRequest? request,
            IPaneRegionAssignmentStore store,
            CancellationToken cancellationToken) =>
        {
            if (request is null || string.IsNullOrWhiteSpace(request.ZoneId) || string.IsNullOrWhiteSpace(request.WidgetType))
                return Results.BadRequest(new { error = "zoneId ve widgetType gerekli." });

            try
            {
                var created = await store.AssignAsync(
                        new PaneAssignmentInput
                        {
                            ZoneId = request.ZoneId,
                            WidgetType = request.WidgetType,
                            ConfigJson = request.ConfigJson,
                            SortOrder = request.SortOrder
                        },
                        cancellationToken)
                    .ConfigureAwait(false);

                return Results.Created(
                    $"{ZestApiSurfaces.AdminPrefix}/panes/{created.Id:D}",
                    ToPaneAssignmentApi(created));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        panes.MapDelete("/{id:guid}", async (
            Guid id,
            IPaneRegionAssignmentStore store,
            CancellationToken cancellationToken) =>
        {
            await store.RemoveAsync(id, cancellationToken).ConfigureAwait(false);
            return Results.NoContent();
        });
    }

    private static void MapUpdates(RouteGroupBuilder api)
    {
        var updates = api.MapGroup("/updates")
            .RequireAuthorization(ZestAuthPolicies.CanRunUpdates);

        updates.MapGet("/status", async (IUpdatePipeline pipeline, CancellationToken cancellationToken) =>
        {
            var status = await pipeline.GetStatusAsync(cancellationToken).ConfigureAwait(false);
            return Results.Json(ToUpdateStatusApi(status));
        });

        updates.MapPost("/run", async (IUpdatePipeline pipeline, CancellationToken cancellationToken) =>
        {
            var result = await pipeline.RunAsync(new UpdatePipelineRequest(), cancellationToken).ConfigureAwait(false);
            return result.Succeeded
                ? Results.Json(ToUpdateResultApi(result))
                : Results.Json(ToUpdateResultApi(result), statusCode: StatusCodes.Status409Conflict);
        });

        updates.MapPost("/quarantine/clear", async (IUpdateQuarantine quarantine, CancellationToken cancellationToken) =>
        {
            await quarantine.ClearAsync(cancellationToken).ConfigureAwait(false);
            return Results.NoContent();
        });
    }

    private static void MapSettings(RouteGroupBuilder api)
    {
        var settings = api.MapGroup("/settings")
            .RequireAuthorization(ZestAuthPolicies.CanManageSettings);

        settings.MapGet("/auth", (IOptions<ZestAuthOptions> authOptions) =>
        {
            var auth = authOptions.Value;
            var oidc = auth.OpenIdConnect;
            return Results.Json(new
            {
                mode = auth.Mode.ToString(),
                identityStore = auth.IdentityStore.ToString(),
                usersWritable = auth.Mode is ZestAuthMode.CookieStub or ZestAuthMode.AspNetIdentity,
                openIdConnect = new
                {
                    authority = oidc.Authority,
                    clientId = oidc.ClientId,
                    hasClientSecret = !string.IsNullOrWhiteSpace(oidc.ClientSecret),
                    callbackPath = oidc.CallbackPath,
                    roleClaimType = oidc.RoleClaimType,
                    nameClaimType = oidc.NameClaimType,
                    scopes = oidc.Scopes
                },
                aspNetIdentity = new
                {
                    hostWiringComplete = auth.AspNetIdentity.HostWiringComplete,
                    provider = auth.AspNetIdentity.Provider?.ToString(),
                    connectionStringName = auth.AspNetIdentity.ConnectionStringName
                },
                claimMappings = auth.ClaimMappings.Select(r => new
                {
                    sourceClaimType = r.SourceClaimType,
                    sourceValue = r.SourceValue,
                    permission = r.Permission
                }),
                exampleMappingCount = ZestClaimMappingExamples.RecommendedRoleMappings.Count,
                probeNote = "POST /admin/settings/auth/probe (Razor) veya unit smoke; API dry-run yok."
            });
        });

        settings.MapGet("/installation", async (
            IOptions<ZestAuthOptions> authOptions,
            IOptions<ZestPersistenceOptions> persistenceOptions,
            IOptions<ZestInstallationOptions> installationOptions,
            IZestInstallationState installationState,
            IZestInstallationConfigWriter installationWriter,
            CancellationToken cancellationToken) =>
        {
            var auth = authOptions.Value;
            var persistence = persistenceOptions.Value;
            var install = installationOptions.Value;
            var marker = await installationState.ReadAsync(cancellationToken).ConfigureAwait(false);
            var installed = marker?.IsCompleted == true;
            var pendingRestart = string.Equals(
                marker?.Status,
                ZestInstallationStatuses.PendingRestart,
                StringComparison.OrdinalIgnoreCase);
            return Results.Json(new
            {
                wizardStatus = pendingRestart ? "pending-restart" : (installed ? "completed" : "stub"),
                note = pendingRestart
                    ? "Overlay yazıldı — process’i yeniden başlatın (self-restart yok). Restart sonrası marker completed."
                    : installed
                        ? "Kurulum tamam — teşhis salt okuma. Wizard: /admin/setup."
                        : "First-run wizard /admin/setup; overlay POST + probe; PendingRecipe → recipe hook.",
                mode = install.Mode.ToString(),
                installed,
                pendingRestart,
                restartRequired = pendingRestart,
                source = marker?.Source,
                allowReconfigure = install.AllowReconfigure,
                statePath = installationState.ResolvedPath,
                overlayPath = installationWriter.OverlayPath,
                dataDir = install.DataDir,
                hasSetupSecret = !string.IsNullOrWhiteSpace(install.SetupSecret),
                persistenceProvider = persistence.Provider.ToString(),
                authMode = auth.Mode.ToString(),
                identityStore = auth.IdentityStore.ToString(),
                identityStoreChoices = new[] { "Relational", "Mongo" },
                persistenceProviderChoices = new[] { "Sqlite", "PostgreSql", "MongoDb" },
                wizardUrl = "/admin/setup",
                exportUrl = "/admin/api/settings/installation/export",
                dataMigrationNote =
                    "Provider değişiminde otomatik data migration tooling yok; yeni kurulum varsayımı.",
                marker = marker is null
                    ? null
                    : new
                    {
                        version = marker.Version,
                        status = marker.Status,
                        completedUtc = marker.CompletedUtc,
                        persistenceProvider = marker.PersistenceProvider,
                        identityStore = marker.IdentityStore,
                        authMode = marker.AuthMode,
                        recipeApplied = marker.RecipeApplied,
                        pendingRecipe = marker.PendingRecipe,
                        source = marker.Source
                    }
            });
        });

        settings.MapGet("/installation/export", async (
            ZestInstallationConfigExporter exporter,
            CancellationToken cancellationToken) =>
        {
            var document = await exporter.ExportAsync(cancellationToken).ConfigureAwait(false);
            var json = exporter.Serialize(document);
            return Results.Text(json, "application/json; charset=utf-8");
        });

        // SetupSecret ile anonim yazma: grup auth’undan ayrı; içeride zest.settings VEYA secret.
        api.MapPost("/settings/installation", async (
            HttpRequest http,
            ZestInstallationWriteRequest? body,
            IOptions<ZestInstallationOptions> installationOptions,
            IZestInstallationState installationState,
            IZestInstallationConfigWriter writer,
            CancellationToken cancellationToken) =>
        {
            var install = installationOptions.Value;
            var hasSettings = http.HttpContext.User.CanManageSettings();
            var headerSecret = http.Headers["X-Zest-Setup-Secret"].FirstOrDefault();
            var secretOk = !string.IsNullOrWhiteSpace(install.SetupSecret)
                && !string.IsNullOrWhiteSpace(headerSecret)
                && string.Equals(headerSecret, install.SetupSecret, StringComparison.Ordinal);

            if (!hasSettings && !secretOk)
            {
                return Results.Json(
                    new { error = "zest.settings yetkisi veya X-Zest-Setup-Secret gerekli." },
                    statusCode: StatusCodes.Status401Unauthorized);
            }

            if (body is null)
                return Results.BadRequest(new { error = "İstek gövdesi gerekli." });

            var existing = await installationState.ReadAsync(cancellationToken).ConfigureAwait(false);
            if (existing?.IsCompleted == true && !install.AllowReconfigure)
            {
                return Results.Conflict(new
                {
                    error = "Kurulum tamamlanmış; AllowReconfigure=false. Yeniden yapılandırma kapalı."
                });
            }

            try
            {
                var previousProvider = existing?.PersistenceProvider;
                var marker = await writer.WritePendingRestartAsync(body, cancellationToken)
                    .ConfigureAwait(false);
                var providerWarning = ZestInstallationSecretMasker.ProviderChangeWarning(
                    previousProvider,
                    marker.PersistenceProvider);
                return Results.Json(new
                {
                    ok = true,
                    restartRequired = true,
                    reconfigure = existing?.IsCompleted == true && install.AllowReconfigure,
                    note = "appsettings.Installation.json yazıldı. Process’i yeniden başlatın (self-restart yok).",
                    providerChangeWarning = providerWarning,
                    dataMigrationNote = providerWarning is null
                        ? null
                        : "Otomatik Sqlite→Postgres/Mongo taşıma yok.",
                    overlayPath = writer.OverlayPath,
                    statePath = installationState.ResolvedPath,
                    marker = new
                    {
                        version = marker.Version,
                        status = marker.Status,
                        persistenceProvider = marker.PersistenceProvider,
                        identityStore = marker.IdentityStore,
                        authMode = marker.AuthMode,
                        pendingRecipe = marker.PendingRecipe,
                        source = marker.Source
                    }
                });
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        }).AllowAnonymous();

        api.MapPost("/settings/installation/probe", async (
            HttpRequest http,
            ZestInstallationProbeRequest? body,
            IOptions<ZestInstallationOptions> installationOptions,
            IZestInstallationConnectionProbe probe,
            CancellationToken cancellationToken) =>
        {
            var install = installationOptions.Value;
            var hasSettings = http.HttpContext.User.CanManageSettings();
            var headerSecret = http.Headers["X-Zest-Setup-Secret"].FirstOrDefault();
            var secretOk = !string.IsNullOrWhiteSpace(install.SetupSecret)
                && !string.IsNullOrWhiteSpace(headerSecret)
                && string.Equals(headerSecret, install.SetupSecret, StringComparison.Ordinal);
            // First-run: SetupSecret boşsa anonim probe (gate / setup UI).
            var anonymousSetup = string.IsNullOrWhiteSpace(install.SetupSecret);

            if (!hasSettings && !secretOk && !anonymousSetup)
            {
                return Results.Json(
                    new { error = "zest.settings yetkisi veya X-Zest-Setup-Secret gerekli." },
                    statusCode: StatusCodes.Status401Unauthorized);
            }

            if (body is null)
                return Results.BadRequest(new { error = "İstek gövdesi gerekli." });

            var result = await probe.ProbeAsync(body, cancellationToken).ConfigureAwait(false);
            return Results.Json(result);
        }).AllowAnonymous();

        settings.MapPost("/auth/probe", (
            AuthClaimProbeRequest? request,
            IOptions<ZestAuthOptions> authOptions,
            IZestPermissionClaimMapper mapper) =>
        {
            if (request is null || string.IsNullOrWhiteSpace(request.ClaimValue))
                return Results.BadRequest(new { error = "claimValue gerekli." });

            var type = string.IsNullOrWhiteSpace(request.ClaimType)
                ? authOptions.Value.OpenIdConnect.RoleClaimType
                : request.ClaimType.Trim();
            var principal = new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(type, request.ClaimValue.Trim()), new Claim(ClaimTypes.Name, "probe")],
                "oidc-probe"));
            var mapped = mapper.MapPermissions(principal);
            return Results.Json(new
            {
                claimType = type,
                claimValue = request.ClaimValue.Trim(),
                permissions = mapped
            });
        });

        settings.MapGet("/sites", (
            IZestSiteCatalog catalog,
            IZestSiteContext siteContext,
            IZestCultureCatalog cultures) =>
        {
            return Results.Json(new
            {
                resolvedSiteId = siteContext.Current.Id,
                note = "Hostname→site stub; Orchard Shell / tek DB çok müşteri OUT.",
                cultures = cultures.Cultures.Select(c => new { name = c.Name, displayName = c.DisplayName }),
                sites = catalog.Sites.Select(ToAdminSiteApi)
            });
        });

        settings.MapPut("/sites/{id}", (
            string id,
            SiteCatalogPutRequest? request,
            IZestSiteCatalog catalog,
            IZestCultureCatalog cultures) =>
        {
            if (request is null)
                return Results.BadRequest(new { error = "body gerekli." });

            if (!string.IsNullOrWhiteSpace(request.DefaultCultureName)
                && cultures.Find(request.DefaultCultureName) is null)
            {
                return Results.BadRequest(new { error = $"Bilinmeyen kültür: {request.DefaultCultureName}" });
            }

            try
            {
                var ok = catalog.TryUpdate(id, new ZestSiteUpdateInput
                {
                    Name = request.Name,
                    HostName = request.HostName,
                    DefaultCultureName = request.DefaultCultureName
                });
                if (!ok)
                    return Results.NotFound();

                var updated = catalog.FindById(id);
                return updated is null ? Results.NotFound() : Results.Json(ToAdminSiteApi(updated));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        settings.MapGet("/themes", (IZestThemeRegistry themes) =>
        {
            var activeId = themes.ActiveThemeId;
            return Results.Json(new
            {
                activeThemeId = activeId,
                themes = themes.Themes
                    .OrderBy(t => t.Manifest.Id, StringComparer.OrdinalIgnoreCase)
                    .Select(t => new
                    {
                        id = t.Manifest.Id,
                        name = t.Manifest.Name,
                        version = t.Manifest.Version,
                        description = t.Manifest.Description,
                        zoneCount = t.Manifest.Zones.Count,
                        isActive = string.Equals(t.Manifest.Id, activeId, StringComparison.OrdinalIgnoreCase)
                    })
            });
        });

        settings.MapPost("/themes/activate", (ActivateThemeRequest? request, IZestThemeRegistry themes) =>
        {
            if (request is null || string.IsNullOrWhiteSpace(request.ThemeId))
                return Results.BadRequest(new { error = "themeId gerekli." });

            try
            {
                themes.SetActive(request.ThemeId.Trim());
                return Results.Json(new { activeThemeId = themes.ActiveThemeId });
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        settings.MapGet("/widgets", (IWidgetStrategyRegistry widgets, IWidgetEnablementStore enablement) =>
            Results.Json(widgets.Strategies
                .OrderBy(s => s.WidgetType, StringComparer.OrdinalIgnoreCase)
                .Select(s => new
                {
                    type = s.WidgetType,
                    label = s.Manifest.Label,
                    version = s.Manifest.Version,
                    description = s.Manifest.Description,
                    fieldCount = s.Manifest.Fields.Count,
                    fields = s.Manifest.Fields.Select(f => new
                    {
                        key = f.Key,
                        label = f.Label,
                        kind = f.Kind.ToString().ToLowerInvariant(),
                        options = f.Options,
                        group = f.Group,
                        resetLabel = f.ResetLabel,
                        hint = f.Hint,
                        relation = f.Relation
                    }),
                    defaultConfig = s.Manifest.DefaultConfig,
                    enabled = enablement.IsEnabled(s.WidgetType),
                    allowedParents = s.Manifest.AllowedParents,
                    allowInAreas = s.Manifest.AllowInAreas
                })));

        settings.MapGet("/canvas-patterns", (IZestCanvasPatternCatalog patterns) =>
            Results.Json(new
            {
                note = "FE registerCanvasPattern; host mirror. Marketplace OUT.",
                patterns = patterns.Patterns.Select(p => new
                {
                    id = p.Id,
                    label = p.Label,
                    description = p.Description,
                    source = p.Source
                })
            }));

        settings.MapPost("/widgets/enablement", (
            WidgetEnablementRequest? request,
            IWidgetStrategyRegistry widgets,
            IWidgetEnablementStore enablement) =>
        {
            if (request is null || string.IsNullOrWhiteSpace(request.WidgetType))
                return Results.BadRequest(new { error = "widgetType gerekli." });

            var type = request.WidgetType.Trim();
            if (widgets.GetStrategy(type) is null)
                return Results.NotFound(new { error = $"Widget kayıtlı değil: {type}" });

            enablement.SetEnabled(type, request.Enabled);
            return Results.Json(new { type, enabled = enablement.IsEnabled(type) });
        });

        settings.MapGet("/site", (IZestSettings zestSettings) =>
        {
            var org = zestSettings.GetOrganization();
            var band = zestSettings.GetDisclosureBand();
            var fab = zestSettings.GetFloatingContact();
            return Results.Json(new
            {
                brand = zestSettings.GetChromeString("brand"),
                organization = new
                {
                    name = org.Name,
                    description = org.Description,
                    telephone = org.Telephone,
                    email = org.Email,
                    logoUrl = org.LogoUrl,
                    address = org.Address is null
                        ? null
                        : new
                        {
                            streetAddress = org.Address.StreetAddress,
                            addressLocality = org.Address.AddressLocality,
                            addressRegion = org.Address.AddressRegion,
                            postalCode = org.Address.PostalCode,
                            addressCountry = org.Address.AddressCountry
                        },
                    sameAs = org.SameAs
                },
                headerNav = zestSettings.GetHeaderNav(includeDisabled: true)
                    .Select(n => new { label = n.Label, href = n.Href, enabled = n.Enabled }),
                footerNav = zestSettings.GetFooterNav(includeDisabled: true)
                    .Select(n => new { label = n.Label, href = n.Href, enabled = n.Enabled }),
                disclosureBand = new
                {
                    enabled = band.Enabled,
                    text = band.Text,
                    linkLabel = band.LinkLabel,
                    linkHref = band.LinkHref
                },
                floatingContact = new
                {
                    enabled = fab.Enabled,
                    ariaLabel = fab.AriaLabel,
                    tel = new { enabled = fab.Tel.Enabled, href = fab.Tel.Href, label = fab.Tel.Label, ariaLabel = fab.Tel.AriaLabel },
                    whatsApp = new { enabled = fab.WhatsApp.Enabled, href = fab.WhatsApp.Href, label = fab.WhatsApp.Label, ariaLabel = fab.WhatsApp.AriaLabel },
                    mailto = new { enabled = fab.Mailto.Enabled, href = fab.Mailto.Href, label = fab.Mailto.Label, ariaLabel = fab.Mailto.AriaLabel }
                }
            });
        });

        settings.MapPut("/site", (SiteSettingsPutRequest? request, IZestSiteSettingsStore store) =>
        {
            if (request is null)
                return Results.BadRequest(new { error = "body gerekli." });

            var nav = MapNavItems(request.HeaderNav);
            var footerNav = MapNavItems(request.FooterNav);

            var overlay = new ZestSiteSettingsOverlay
            {
                Brand = string.IsNullOrWhiteSpace(request.Brand) ? null : request.Brand.Trim(),
                HeaderNav = nav,
                FooterNav = footerNav,
                DisclosureBand = request.DisclosureBand is null
                    ? null
                    : new ZestDisclosureBandSettings
                    {
                        Enabled = request.DisclosureBand.Enabled,
                        Text = request.DisclosureBand.Text?.Trim()
                               ?? "Bu sitede teklif formları için kişisel veri işlenir.",
                        LinkLabel = request.DisclosureBand.LinkLabel?.Trim() ?? "KVKK aydınlatma",
                        LinkHref = request.DisclosureBand.LinkHref?.Trim() ?? "/kvkk"
                    },
                Organization = request.Organization is null
                    ? null
                    : new ZestOrganizationSettings
                    {
                        Name = EmptyToNull(request.Organization.Name),
                        Description = EmptyToNull(request.Organization.Description),
                        Telephone = EmptyToNull(request.Organization.Telephone),
                        Email = EmptyToNull(request.Organization.Email),
                        LogoUrl = EmptyToNull(request.Organization.LogoUrl),
                        Address = request.Organization.Address is null
                            ? null
                            : new ZestPostalAddressSettings
                            {
                                StreetAddress = EmptyToNull(request.Organization.Address.StreetAddress),
                                AddressLocality = EmptyToNull(request.Organization.Address.AddressLocality),
                                AddressRegion = EmptyToNull(request.Organization.Address.AddressRegion),
                                PostalCode = EmptyToNull(request.Organization.Address.PostalCode),
                                AddressCountry = EmptyToNull(request.Organization.Address.AddressCountry) ?? "TR"
                            },
                        SameAs = request.Organization.SameAs?
                                     .Where(s => !string.IsNullOrWhiteSpace(s))
                                     .Select(s => s.Trim())
                                     .ToList()
                                 ?? []
                    },
                FloatingContact = request.FloatingContact is null
                    ? null
                    : new ZestFloatingContactSettings
                    {
                        Enabled = request.FloatingContact.Enabled,
                        AriaLabel = string.IsNullOrWhiteSpace(request.FloatingContact.AriaLabel)
                            ? "Hızlı iletişim"
                            : request.FloatingContact.AriaLabel.Trim(),
                        Tel = ToFloatingSlot(request.FloatingContact.Tel, true, "tel:", "Ara", "Telefon ile ara"),
                        WhatsApp = ToFloatingSlot(request.FloatingContact.WhatsApp, true, "https://wa.me/", "WhatsApp", "WhatsApp ile yaz"),
                        Mailto = ToFloatingSlot(request.FloatingContact.Mailto, false, "mailto:", "E-posta", "E-posta gönder")
                    }
            };

            store.SaveOverlay(overlay);
            return Results.Json(new { ok = true });
        });

        settings.MapGet("/forms-notify", (
            IZestFormsNotifySettings notifySettings,
            IZestFormsNotifySettingsStore notifyStore) =>
        {
            var opts = notifySettings.GetEffective();
            return Results.Json(new
            {
                source = notifyStore.GetOverlay() is null ? "appsettings" : "overlay",
                enabled = opts.Enabled,
                webhookUrl = opts.WebhookUrl,
                webhookTimeoutSeconds = opts.WebhookTimeoutSeconds,
                email = new
                {
                    enabled = opts.Email.Enabled,
                    from = opts.Email.From,
                    to = opts.Email.To,
                    smtpHost = opts.Email.SmtpHost,
                    smtpPort = opts.Email.SmtpPort,
                    useSsl = opts.Email.UseSsl,
                    smtpUser = opts.Email.SmtpUser,
                    hasSmtpPassword = !string.IsNullOrEmpty(opts.Email.SmtpPassword)
                }
            });
        });

        settings.MapPut("/forms-notify", (
            FormsNotifyPutRequest? request,
            IZestFormsNotifySettings notifySettings,
            IZestFormsNotifySettingsStore notifyStore) =>
        {
            if (request is null)
                return Results.BadRequest(new { error = "body gerekli." });

            var current = notifySettings.GetEffective();
            var password = string.IsNullOrWhiteSpace(request.SmtpPassword)
                ? current.Email.SmtpPassword
                : request.SmtpPassword.Trim();

            var to = (request.EmailTo ?? [])
                .SelectMany(t => t.Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();

            var overlay = new ZestFormsNotifyOptions
            {
                Enabled = request.Enabled,
                WebhookUrl = EmptyToNull(request.WebhookUrl),
                WebhookTimeoutSeconds = Math.Clamp(request.WebhookTimeoutSeconds <= 0 ? 5 : request.WebhookTimeoutSeconds, 1, 60),
                Email = new ZestFormsNotifyEmailOptions
                {
                    Enabled = request.EmailEnabled,
                    From = EmptyToNull(request.EmailFrom),
                    To = to,
                    SmtpHost = EmptyToNull(request.SmtpHost),
                    SmtpPort = request.SmtpPort is > 0 and < 65536 ? request.SmtpPort : 25,
                    UseSsl = request.UseSsl,
                    SmtpUser = EmptyToNull(request.SmtpUser),
                    SmtpPassword = password
                }
            };

            notifyStore.SaveOverlay(overlay);
            return Results.Json(new { ok = true, source = "overlay" });
        });
    }

    private static ZestFloatingContactSlot ToFloatingSlot(
        SiteFloatingSlotRequest? slot,
        bool defaultEnabled,
        string defaultHref,
        string defaultLabel,
        string defaultAria) =>
        slot is null
            ? new ZestFloatingContactSlot
            {
                Enabled = defaultEnabled,
                Href = defaultHref,
                Label = defaultLabel,
                AriaLabel = defaultAria
            }
            : new ZestFloatingContactSlot
            {
                Enabled = slot.Enabled,
                Href = string.IsNullOrWhiteSpace(slot.Href) ? defaultHref : slot.Href.Trim(),
                Label = string.IsNullOrWhiteSpace(slot.Label) ? defaultLabel : slot.Label.Trim(),
                AriaLabel = string.IsNullOrWhiteSpace(slot.AriaLabel) ? defaultAria : slot.AriaLabel.Trim()
            };

    private static List<ZestChromeNavItem> MapNavItems(IReadOnlyList<SiteNavItemRequest>? items)
        => (items ?? [])
            .Where(n => !string.IsNullOrWhiteSpace(n.Label) && !string.IsNullOrWhiteSpace(n.Href))
            .Select(n => new ZestChromeNavItem
            {
                Label = n.Label!.Trim(),
                Href = n.Href!.Trim(),
                Enabled = n.Enabled
            })
            .ToList();

    private static string? EmptyToNull(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static void MapUsers(RouteGroupBuilder api)
    {
        var usersApi = api.MapGroup("/users")
            .RequireAuthorization(ZestAuthPolicies.CanManageUsers);

        usersApi.MapGet("", (IZestAdminUserStore users, IOptions<ZestAuthOptions> authOptions) =>
        {
            var mode = authOptions.Value.Mode;
            return Results.Json(new
            {
                authMode = mode.ToString(),
                canMutate = mode is ZestAuthMode.CookieStub or ZestAuthMode.AspNetIdentity,
                users = users.ListUsers().Select(ToAdminUserApi)
            });
        });

        usersApi.MapPost("", (CreateAdminUserRequest? request, IZestAdminUserStore users, IOptions<ZestAuthOptions> authOptions) =>
        {
            if (authOptions.Value.Mode is not (ZestAuthMode.CookieStub or ZestAuthMode.AspNetIdentity))
                return Results.Conflict(new { error = "Bu auth modunda kullanıcı yazma kapalı — IdP birincildir." });

            if (request is null || string.IsNullOrWhiteSpace(request.UserName) || string.IsNullOrWhiteSpace(request.Password))
                return Results.BadRequest(new { error = "userName ve password gerekli." });

            try
            {
                var created = users.CreateUser(new ZestAdminUserCreateInput
                {
                    UserName = request.UserName,
                    DisplayName = string.IsNullOrWhiteSpace(request.DisplayName) ? request.UserName : request.DisplayName,
                    Password = request.Password,
                    Permissions = request.Permissions ?? []
                });
                return Results.Created($"{ZestApiSurfaces.AdminPrefix}/users/{Uri.EscapeDataString(created.UserName)}", ToAdminUserApi(created));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        usersApi.MapPut("/{userName}", (
            string userName,
            UpdateAdminUserRequest? request,
            IZestAdminUserStore users,
            IOptions<ZestAuthOptions> authOptions) =>
        {
            if (authOptions.Value.Mode is not (ZestAuthMode.CookieStub or ZestAuthMode.AspNetIdentity))
                return Results.Conflict(new { error = "Bu auth modunda kullanıcı yazma kapalı — IdP birincildir." });

            if (request is null)
                return Results.BadRequest(new { error = "body gerekli." });

            try
            {
                var ok = users.UpdateUser(userName, new ZestAdminUserUpdateInput
                {
                    DisplayName = request.DisplayName,
                    Password = request.Password,
                    Permissions = request.Permissions
                });
                if (!ok)
                    return Results.NotFound();

                var updated = users.FindByUserName(userName);
                return updated is null ? Results.NotFound() : Results.Json(ToAdminUserApi(updated));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        usersApi.MapDelete("/{userName}", (
            string userName,
            ClaimsPrincipal principal,
            IZestAdminUserStore users,
            IOptions<ZestAuthOptions> authOptions) =>
        {
            if (authOptions.Value.Mode is not (ZestAuthMode.CookieStub or ZestAuthMode.AspNetIdentity))
                return Results.Conflict(new { error = "Bu auth modunda kullanıcı yazma kapalı — IdP birincildir." });

            if (string.Equals(principal.Identity?.Name, userName, StringComparison.OrdinalIgnoreCase))
                return Results.BadRequest(new { error = "Oturumdaki kullanıcı silinemez." });

            try
            {
                return users.DeleteUser(userName) ? Results.NoContent() : Results.NotFound();
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });

        usersApi.MapPost("/{userName}/enabled", (
            string userName,
            SetUserEnabledRequest? request,
            ClaimsPrincipal principal,
            IZestAdminUserStore users,
            IOptions<ZestAuthOptions> authOptions) =>
        {
            if (authOptions.Value.Mode is not (ZestAuthMode.CookieStub or ZestAuthMode.AspNetIdentity))
                return Results.Conflict(new { error = "Bu auth modunda kullanıcı yazma kapalı — IdP birincildir." });

            if (request is null)
                return Results.BadRequest(new { error = "body gerekli (enabled)." });

            if (string.Equals(principal.Identity?.Name, userName, StringComparison.OrdinalIgnoreCase) && !request.Enabled)
                return Results.BadRequest(new { error = "Oturumdaki kullanıcı kapatılamaz." });

            try
            {
                if (!users.SetUserEnabled(userName, request.Enabled))
                    return Results.NotFound();

                var updated = users.FindByUserName(userName);
                return updated is null ? Results.NotFound() : Results.Json(ToAdminUserApi(updated));
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        });
    }

    private static object ToAdminUserApi(ZestAdminUser user) => new
    {
        userName = user.UserName,
        displayName = user.DisplayName,
        permissions = user.Permissions,
        isEnabled = user.IsEnabled
    };

    private static object ToAdminSiteApi(ZestSite site) => new
    {
        id = site.Id,
        name = site.Name,
        hostName = site.HostName,
        defaultCultureName = site.DefaultCultureName,
        isDefault = site.IsDefault
    };

    private sealed record AuthClaimProbeRequest(string? ClaimType, string? ClaimValue);

    private sealed record SiteCatalogPutRequest(
        string? Name,
        string? HostName,
        string? DefaultCultureName);

    private sealed record ActivateThemeRequest(string? ThemeId);

    private sealed record WidgetEnablementRequest(string? WidgetType, bool Enabled);

    private sealed record FormsNotifyPutRequest(
        bool Enabled,
        string? WebhookUrl,
        int WebhookTimeoutSeconds,
        bool EmailEnabled,
        string? EmailFrom,
        IReadOnlyList<string>? EmailTo,
        string? SmtpHost,
        int SmtpPort,
        bool UseSsl,
        string? SmtpUser,
        string? SmtpPassword);

    private sealed record SiteSettingsPutRequest(
        string? Brand,
        SiteOrganizationRequest? Organization,
        IReadOnlyList<SiteNavItemRequest>? HeaderNav,
        IReadOnlyList<SiteNavItemRequest>? FooterNav,
        SiteDisclosureRequest? DisclosureBand,
        SiteFloatingContactRequest? FloatingContact);

    private sealed record SiteOrganizationRequest(
        string? Name,
        string? Description,
        string? Telephone,
        string? Email,
        string? LogoUrl,
        SiteAddressRequest? Address,
        IReadOnlyList<string>? SameAs);

    private sealed record SiteAddressRequest(
        string? StreetAddress,
        string? AddressLocality,
        string? AddressRegion,
        string? PostalCode,
        string? AddressCountry);

    private sealed record SiteNavItemRequest(string? Label, string? Href, bool Enabled);

    private sealed record SiteDisclosureRequest(
        bool Enabled,
        string? Text,
        string? LinkLabel,
        string? LinkHref);

    private sealed record SiteFloatingContactRequest(
        bool Enabled,
        string? AriaLabel,
        SiteFloatingSlotRequest? Tel,
        SiteFloatingSlotRequest? WhatsApp,
        SiteFloatingSlotRequest? Mailto);

    private sealed record SiteFloatingSlotRequest(
        bool Enabled,
        string? Href,
        string? Label,
        string? AriaLabel);

    private sealed record CreateAdminUserRequest(
        string? UserName,
        string? DisplayName,
        string? Password,
        IReadOnlyList<string>? Permissions);

    private sealed record UpdateAdminUserRequest(
        string? DisplayName,
        string? Password,
        IReadOnlyList<string>? Permissions);

    private sealed record SetUserEnabledRequest(bool Enabled);

    private static object ToAdminPageSummary(DynamicPageDocument page) => new
    {
        id = page.Id,
        title = page.Title,
        slug = page.Slug,
        status = page.Status.ToString(),
        hasUnpublishedChanges = page.HasUnpublishedChanges,
        latestRevisionNumber = page.LatestRevisionNumber,
        updatedAtUtc = page.UpdatedAtUtc,
        publishedAtUtc = page.PublishedAtUtc
    };

    private static object ToAdminPage(DynamicPageDocument page) => new
    {
        id = page.Id,
        title = page.Title,
        slug = page.Slug,
        status = page.Status.ToString(),
        hasUnpublishedChanges = page.HasUnpublishedChanges,
        draftRows = page.DraftRows,
        liveRows = page.LiveRows,
        latestRevisionNumber = page.LatestRevisionNumber,
        createdAtUtc = page.CreatedAtUtc,
        updatedAtUtc = page.UpdatedAtUtc,
        publishedAtUtc = page.PublishedAtUtc
    };

    private static object ToAdminRevisionSummary(PageRevisionDocument revision) => new
    {
        id = revision.Id,
        pageId = revision.PageId,
        number = revision.Number,
        title = revision.Title,
        slug = revision.Slug,
        note = revision.Note,
        createdAtUtc = revision.CreatedAtUtc
    };

    private static object ToMediaApi(
        MediaAssetDocument asset,
        IReadOnlyList<string>? warnings = null) => new
    {
        id = asset.Id,
        fileName = asset.FileName,
        contentType = asset.ContentType,
        sizeBytes = asset.SizeBytes,
        blobPath = asset.BlobPath,
        title = asset.Title,
        altText = asset.AltText,
        altMissing = asset.AltMissing,
        contentUrl = asset.ContentUrl,
        thumbUrl = asset.ThumbUrl,
        mediumUrl = asset.MediumUrl,
        variants = asset.Variants.Select(v => new
        {
            name = v.Name,
            contentType = v.ContentType,
            sizeBytes = v.SizeBytes,
            blobPath = v.BlobPath,
            contentUrl = v.ContentUrl
        }),
        warnings = warnings ?? (asset.AltMissing
            ? MediaAltRules.CollectUploadWarnings(asset.ContentType, asset.AltText)
            : Array.Empty<string>()),
        createdAtUtc = asset.CreatedAtUtc,
        updatedAtUtc = asset.UpdatedAtUtc
    };

    private static object ToFormApi(FormDefinitionDocument form) => new
    {
        id = form.Id,
        name = form.Name,
        slug = form.Slug,
        description = form.Description,
        isPublished = form.IsPublished,
        steps = form.Steps.Select(s => new
        {
            key = s.Key,
            title = s.Title,
            sortOrder = s.SortOrder
        }),
        fields = form.Fields.Select(f => new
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
        }),
        createdAtUtc = form.CreatedAtUtc,
        updatedAtUtc = form.UpdatedAtUtc
    };

    private static object ToSubmissionApi(FormSubmissionDocument submission) => new
    {
        id = submission.Id,
        formId = submission.FormId,
        formSlug = submission.FormSlug,
        values = submission.Values,
        submittedAtUtc = submission.SubmittedAtUtc
    };

    private static FormFieldInput ToFieldInput(FormFieldRequest field) => new()
    {
        Key = field.Key,
        Label = field.Label,
        FieldType = Enum.TryParse<FormFieldType>(field.FieldType, ignoreCase: true, out var type)
            ? type
            : FormFieldType.Text,
        Required = field.Required,
        Placeholder = field.Placeholder,
        Options = field.Options,
        SortOrder = field.SortOrder,
        StepKey = field.StepKey,
        VisibleWhenFieldKey = field.VisibleWhenFieldKey,
        VisibleWhenEquals = field.VisibleWhenEquals
    };

    private static FormStepInput ToStepInput(FormStepRequest step) => new()
    {
        Key = step.Key,
        Title = step.Title,
        SortOrder = step.SortOrder
    };

    private static List<FormFieldRequest> DefaultContactFields() =>
    [
        new FormFieldRequest("name", "Ad Soyad", "Text", true, null, null, 1),
        new FormFieldRequest("email", "E-posta", "Email", true, null, null, 2),
        new FormFieldRequest("message", "Mesaj", "TextArea", true, null, null, 3)
    ];

    private static object ToContentTypeApi(ContentTypeDocument type) => new
    {
        id = type.Id,
        alias = type.Alias,
        name = type.Name,
        description = type.Description,
        usesCanvas = type.UsesCanvas,
        isSystem = type.IsSystem,
        fields = type.Fields.Select(f => new
        {
            key = f.Key,
            label = f.Label,
            fieldKind = f.FieldKind.ToString(),
            required = f.Required,
            sortOrder = f.SortOrder
        }),
        createdAtUtc = type.CreatedAtUtc,
        updatedAtUtc = type.UpdatedAtUtc
    };

    private static object ToCatalogApi(CatalogEntryDocument entry) => new
    {
        id = entry.Id,
        contentTypeAlias = entry.ContentTypeAlias,
        title = entry.Title,
        slug = entry.Slug,
        isPublished = entry.IsPublished,
        values = entry.Values,
        createdAtUtc = entry.CreatedAtUtc,
        updatedAtUtc = entry.UpdatedAtUtc
    };

    private static object ToPaneAssignmentApi(PaneAssignmentDocument assignment) => new
    {
        id = assignment.Id,
        zoneId = assignment.ZoneId,
        widgetType = assignment.WidgetType,
        configJson = assignment.ConfigJson,
        sortOrder = assignment.SortOrder,
        createdAtUtc = assignment.CreatedAtUtc,
        updatedAtUtc = assignment.UpdatedAtUtc
    };

    private static object ToUpdateStatusApi(UpdatePipelineStatus status) => new
    {
        isLocked = status.IsLocked,
        lockOwner = status.LockOwner,
        isQuarantined = status.IsQuarantined,
        quarantineReason = status.QuarantineReason,
        appliedMigrations = status.AppliedMigrations.Select(e => new
        {
            id = e.Id,
            version = e.Version,
            appliedAtUtc = e.AppliedAtUtc
        }),
        lastRun = status.LastRun is null ? null : ToUpdateResultApi(status.LastRun)
    };

    private static object ToUpdateResultApi(UpdatePipelineResult result) => new
    {
        succeeded = result.Succeeded,
        failedAt = result.FailedAt.ToString(),
        backupLocation = result.BackupLocation,
        appliedMigrationIds = result.AppliedMigrationIds,
        quarantined = result.Quarantined,
        error = result.Error,
        steps = result.Steps.Select(s => new
        {
            stage = s.Stage.ToString(),
            succeeded = s.Succeeded,
            message = s.Message,
            atUtc = s.AtUtc
        })
    };

    private sealed record CreatePageRequest(string Title, string? Slug = null);

    private sealed record SaveDraftRequest(string Title, string Slug, IReadOnlyList<CanvasRow>? Rows = null);

    private sealed record PublishPageRequest(string? Note = null);

    private sealed record CreateFormRequest(
        string Name,
        string? Slug,
        string? Description,
        bool Publish = true,
        IReadOnlyList<FormFieldRequest>? Fields = null,
        IReadOnlyList<FormStepRequest>? Steps = null);

    private sealed record UpdateFormRequest(
        string Name,
        string? Slug,
        string? Description,
        bool? Publish,
        IReadOnlyList<FormFieldRequest> Fields,
        IReadOnlyList<FormStepRequest>? Steps = null);

    private sealed record FormStepRequest(
        string Key,
        string Title,
        int SortOrder = 0);

    private sealed record FormFieldRequest(
        string Key,
        string Label,
        string? FieldType = "Text",
        bool Required = false,
        string? Placeholder = null,
        IReadOnlyList<string>? Options = null,
        int SortOrder = 0,
        string? StepKey = null,
        string? VisibleWhenFieldKey = null,
        string? VisibleWhenEquals = null);

    private sealed record RegisterContentTypeRequest(
        string Alias,
        string Name,
        string? Description = null,
        bool UsesCanvas = false,
        IReadOnlyList<ContentTypeFieldRequest>? Fields = null);

    private sealed record ContentTypeFieldRequest(
        string Key,
        string Label,
        string? FieldKind = "Text",
        bool Required = false,
        int SortOrder = 0);

    private sealed record AssignPaneRequest(
        string ZoneId,
        string WidgetType,
        string? ConfigJson = null,
        int SortOrder = 0);

    private sealed record CatalogUpsertRequest(
        string? ContentTypeAlias,
        string Title,
        string? Slug = null,
        bool? Publish = null,
        IReadOnlyDictionary<string, string?>? Values = null);
}
