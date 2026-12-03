using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Infrastructure.Themes;
using codeislife.Zest.Modules.Contents;
using codeislife.Zest.Modules.Contents.Persistence;
using codeislife.Zest.Modules.Forms;
using codeislife.Zest.Modules.Media;
using codeislife.Zest.Web.Public.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddZestInfrastructure(builder.Configuration);
builder.Services.AddZestFeaturesFromAssemblies(
    typeof(ContentsFeature).Assembly,
    typeof(MediaFeature).Assembly,
    typeof(FormsFeature).Assembly);

var app = builder.Build();
app.UseZestFeatures();
app.UseZestThemes();
app.UseStaticFiles();

// Teşhis — aktif tema manifest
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

// Content API ≠ Admin API — yalnızca yayınlanmış içerik (JSON)
app.MapZestContentApi();

// Live DynamicPage + tema zone HTML — draft yok
app.MapGet("/", async (
    IPagePublisher publisher,
    IPublicLivePageRenderer pageRenderer,
    IZestTheme theme,
    IZestFeatureRegistry features,
    IThemePageRenderer themeRenderer,
    CancellationToken cancellationToken) =>
{
    var live = await publisher.GetLiveBySlugAsync(ContentsSeed.HomeSlug, cancellationToken)
        .ConfigureAwait(false);
    if (live is not null)
        return Results.Content(pageRenderer.Render(live, theme), "text/html; charset=utf-8");

    // Seed yoksa tema stub (smoke / boş DB)
    var zones = DefaultThemeZoneContent.Build(theme, features);
    return Results.Content(themeRenderer.Render(theme, zones), "text/html; charset=utf-8");
});

app.MapGet("/{slug}", async (
    string slug,
    IPagePublisher publisher,
    IPublicLivePageRenderer pageRenderer,
    IZestTheme theme,
    CancellationToken cancellationToken) =>
{
    if (IsReservedPublicPath(slug))
        return Results.NotFound();

    var live = await publisher.GetLiveBySlugAsync(slug, cancellationToken).ConfigureAwait(false);
    if (live is null)
        return Results.NotFound();

    return Results.Content(pageRenderer.Render(live, theme), "text/html; charset=utf-8");
});

app.Run();

static bool IsReservedPublicPath(string slug) =>
    slug.StartsWith('_') ||
    string.Equals(slug, "api", StringComparison.OrdinalIgnoreCase) ||
    string.Equals(slug, "themes", StringComparison.OrdinalIgnoreCase) ||
    string.Equals(slug, "hubs", StringComparison.OrdinalIgnoreCase);
