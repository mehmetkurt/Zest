using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Infrastructure.Hosting;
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

app.MapGet("/", (IZestTheme theme, IZestFeatureRegistry features) =>
{
    var zones = string.Join(" | ", theme.Manifest.Zones);
    var featureList = string.Join(", ", features.Features.Select(f =>
        $"{f.Manifest.Id}:{features.GetState(f.Manifest.Id)}"));
    return Results.Text(
        $"Zest Public — code is life\nTheme: {theme.Manifest.Name} ({theme.Manifest.Id})\nZones: {zones}\nFeatures: {featureList}\n",
        "text/plain");
});

app.Run();
