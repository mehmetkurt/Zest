using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Infrastructure.Themes;
using codeislife.Zest.Modules.Contents;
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

// Content API ≠ Admin API — yalnızca yayınlanmış içerik
app.MapZestContentApi();

app.Run();
