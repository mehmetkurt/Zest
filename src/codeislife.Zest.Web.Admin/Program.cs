using codeislife.Zest.Core.Features;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Modules.Contents;
using codeislife.Zest.Modules.Forms;
using codeislife.Zest.Modules.Media;
using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Web.Admin.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();
builder.Services.AddSingleton<IPreviewSessionStore, InMemoryPreviewSessionStore>();
builder.Services.AddZestInfrastructureStubs();
builder.Services.AddZestFeaturesFromAssemblies(
    typeof(ContentsFeature).Assembly,
    typeof(MediaFeature).Assembly,
    typeof(FormsFeature).Assembly);

var app = builder.Build();
app.UseZestFeatures();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/admin/error");
}

app.UseStaticFiles();
app.UseRouting();

app.MapGet("/", () => Results.Redirect("/admin"));

app.MapGet("/admin/api/features", (IZestFeatureRegistry registry) =>
    Results.Json(registry.Features.Select(f => new
    {
        id = f.Manifest.Id,
        name = f.Manifest.Name,
        version = f.Manifest.Version,
        state = registry.GetState(f.Manifest.Id).ToString()
    })));

app.MapAreaControllerRoute(
    name: "admin",
    areaName: "Admin",
    pattern: "admin/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllers();
app.MapHub<PreviewHub>("/hubs/preview");

app.Run();
