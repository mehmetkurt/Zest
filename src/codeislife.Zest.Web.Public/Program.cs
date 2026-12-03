using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Forms;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Infrastructure.Themes;
using codeislife.Zest.Modules.Contents;
using codeislife.Zest.Modules.Forms;
using codeislife.Zest.Modules.Media;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddZestInfrastructureStubs();
builder.Services.AddZestFeaturesFromAssemblies(
    typeof(ContentsFeature).Assembly,
    typeof(MediaFeature).Assembly,
    typeof(FormsFeature).Assembly);

var app = builder.Build();
app.UseZestFeatures();
app.UseZestThemes();
app.UseStaticFiles();

app.MapGet("/", (
    IZestTheme theme,
    IThemePageRenderer renderer,
    IZestFeatureRegistry features) =>
{
    var zones = DefaultThemeZoneContent.Build(theme, features);
    return Results.Content(renderer.Render(theme, zones), "text/html; charset=utf-8");
});

app.MapGet("/_zest/theme", (IZestThemeRegistry registry) =>
{
    var theme = registry.GetActiveTheme();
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
        themes = registry.Themes.Select(t => t.Manifest.Id)
    });
});

// Content API — yayınlanmış form tanımı (Admin API'den ayrı)
app.MapGet("/api/forms/{slug}", async (string slug, IFormRuntime forms, CancellationToken cancellationToken) =>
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
        fields = definition.Fields.Select(f => new
        {
            key = f.Key,
            label = f.Label,
            fieldType = f.FieldType.ToString(),
            required = f.Required,
            placeholder = f.Placeholder,
            options = f.Options,
            sortOrder = f.SortOrder
        })
    });
});

app.MapPost("/api/forms/{slug}/submit", async (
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

    return Results.Created($"/api/forms/{slug}/submissions/{result.Submission!.Id}", new
    {
        id = result.Submission.Id,
        formId = result.Submission.FormId,
        formSlug = result.Submission.FormSlug,
        submittedAtUtc = result.Submission.SubmittedAtUtc
    });
});

app.Run();
