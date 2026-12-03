using codeislife.Zest.Core.Contents;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Localization;
using codeislife.Zest.Core.Sites;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Widgets;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Infrastructure.Sites;
using codeislife.Zest.Infrastructure.Themes;
using codeislife.Zest.Modules.Contents;
using codeislife.Zest.Modules.Contents.Persistence;
using codeislife.Zest.Modules.Forms;
using codeislife.Zest.Modules.Media;
using codeislife.Zest.Web.Public.Api;
using codeislife.Zest.Widget.Callout;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddZestInfrastructure(builder.Configuration);
builder.Services.AddZestFeaturesFromAssemblies(
    typeof(ContentsFeature).Assembly,
    typeof(MediaFeature).Assembly,
    typeof(FormsFeature).Assembly);
builder.Services.AddZestWidgetStrategiesFromAssemblies(typeof(CalloutWidgetStrategy).Assembly);

var app = builder.Build();
app.UseZestFeatures();
app.UseZestSiteAndCulture();
app.UseZestThemes();
app.UseZestWidgets();
app.UseStaticFiles();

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
            description = s.Manifest.Description
        })
    });
});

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

// Teşhis — site + culture context (multi-tenant shell / i18n marketplace yok)
app.MapGet("/_zest/context", (
    IZestSiteContext siteContext,
    IZestCultureContext cultureContext,
    IZestSiteCatalog sites,
    IZestCultureCatalog cultures) =>
{
    var site = siteContext.Current;
    var culture = cultureContext.Current;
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
            contentCultureName = cultureContext.ContentCultureName,
            isUiCulture = culture.IsUiCulture,
            isContentCulture = culture.IsContentCulture
        },
        sites = sites.Sites.Select(s => new { id = s.Id, hostName = s.HostName, isDefault = s.IsDefault }),
        cultures = cultures.Cultures.Select(c => new { name = c.Name, displayName = c.DisplayName })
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
