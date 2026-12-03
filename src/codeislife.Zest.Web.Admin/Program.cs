using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Media;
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

app.MapGet("/admin/api/media", async (IMediaLibrary library, CancellationToken cancellationToken) =>
{
    var assets = await library.ListAsync(cancellationToken).ConfigureAwait(false);
    return Results.Json(assets.Select(ToApi));
});

app.MapGet("/admin/api/media/{id:guid}", async (Guid id, IMediaLibrary library, CancellationToken cancellationToken) =>
{
    var asset = await library.GetAsync(id, cancellationToken).ConfigureAwait(false);
    return asset is null ? Results.NotFound() : Results.Json(ToApi(asset));
});

app.MapGet("/admin/api/media/{id:guid}/content", async (Guid id, IMediaLibrary library, CancellationToken cancellationToken) =>
{
    var asset = await library.GetAsync(id, cancellationToken).ConfigureAwait(false);
    if (asset is null)
        return Results.NotFound();

    var stream = await library.OpenContentAsync(id, cancellationToken).ConfigureAwait(false);
    if (stream is null)
        return Results.NotFound();

    return Results.File(stream, asset.ContentType, fileDownloadName: asset.FileName, enableRangeProcessing: true);
});

app.MapPost("/admin/api/media", async (HttpRequest request, IMediaLibrary library, CancellationToken cancellationToken) =>
{
    if (!request.HasFormContentType)
        return Results.BadRequest(new { error = "multipart/form-data bekleniyor." });

    var form = await request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
    var file = form.Files.GetFile("file") ?? form.Files.FirstOrDefault();
    if (file is null || file.Length == 0)
        return Results.BadRequest(new { error = "Dosya gerekli." });

    var altText = form["altText"].FirstOrDefault();
    var title = form["title"].FirstOrDefault();

    await using var stream = file.OpenReadStream();
    var asset = await library.UploadAsync(
            file.FileName,
            string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType,
            stream,
            title,
            altText,
            cancellationToken)
        .ConfigureAwait(false);

    return Results.Created($"/admin/api/media/{asset.Id}", ToApi(asset));
});

app.MapDelete("/admin/api/media/{id:guid}", async (Guid id, IMediaLibrary library, CancellationToken cancellationToken) =>
{
    var deleted = await library.DeleteAsync(id, cancellationToken).ConfigureAwait(false);
    return deleted ? Results.NoContent() : Results.NotFound();
});

app.MapAreaControllerRoute(
    name: "admin",
    areaName: "Admin",
    pattern: "admin/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllers();
app.MapHub<PreviewHub>("/hubs/preview");

app.Run();

static object ToApi(MediaAssetDocument asset) => new
{
    id = asset.Id,
    fileName = asset.FileName,
    contentType = asset.ContentType,
    sizeBytes = asset.SizeBytes,
    blobPath = asset.BlobPath,
    title = asset.Title,
    altText = asset.AltText,
    contentUrl = asset.ContentUrl,
    createdAtUtc = asset.CreatedAtUtc,
    updatedAtUtc = asset.UpdatedAtUtc
};
