using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Modules.Contents;
using codeislife.Zest.Modules.Forms;
using codeislife.Zest.Modules.Media;
using codeislife.Zest.Web.Admin.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSignalR();
builder.Services.AddZestInfrastructureStubs();
builder.Services.AddZestFeatures(host =>
{
    host.AddFeature(new ContentsFeature());
    host.AddFeature(new MediaFeature());
    host.AddFeature(new FormsFeature());
});

var app = builder.Build();

app.MapGet("/", () => Results.Text("Zest Admin — code is life", "text/plain"));

app.MapGet("/admin", (ZestFeatureHost features, IZestTheme theme) =>
{
    var featureList = string.Join(", ", features.Features.Select(f => f.Manifest.Id));
    return Results.Text(
        $"Zest Admin shell stub\nTheme: {theme.Manifest.Id}\nFeatures: {featureList}\n",
        "text/plain");
});

// Canvas island mount stub — React bundle sonraki faz (#zest-canvas).
app.MapGet("/admin/pages/{pageId}/edit", (string pageId) => Results.Content(
    $$"""
    <!DOCTYPE html>
    <html lang="tr">
    <head>
      <meta charset="utf-8" />
      <title>Zest Canvas — {{pageId}}</title>
      <style>
        body { font-family: system-ui, sans-serif; margin: 2rem; }
        #zest-canvas { min-height: 240px; border: 1px dashed #888; padding: 1rem; }
      </style>
    </head>
    <body>
      <h1>Zest</h1>
      <p>Canvas island mount stub (React 19 + Vite sonraki faz). code is life</p>
      <div id="zest-canvas" data-page-id="{{pageId}}"></div>
      <p>Preview hub: <code>/hubs/preview</code></p>
    </body>
    </html>
    """,
    "text/html"));

app.MapHub<PreviewHub>("/hubs/preview");

app.Run();
