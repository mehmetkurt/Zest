using codeislife.Zest.Core.Api;
using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.Forms;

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

        return app;
    }

    private static void MapPages(RouteGroupBuilder api)
    {
        api.MapGet("/pages/{slug}", async (string slug, IPagePublisher publisher, CancellationToken cancellationToken) =>
        {
            var page = await publisher.GetLiveBySlugAsync(slug, cancellationToken).ConfigureAwait(false);
            if (page is null)
                return Results.NotFound();

            // Content yüzeyi: draftRows / hasUnpublishedChanges yok
            return Results.Json(new
            {
                id = page.Id,
                title = page.Title,
                slug = page.Slug,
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
}
