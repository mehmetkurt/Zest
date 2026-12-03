using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Forms;
using codeislife.Zest.Core.Media;
using codeislife.Zest.Core.Updates;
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

app.MapGet("/admin/api/forms", async (IFormRuntime forms, CancellationToken cancellationToken) =>
{
    var definitions = await forms.ListDefinitionsAsync(cancellationToken).ConfigureAwait(false);
    return Results.Json(definitions.Select(ToFormApi));
});

app.MapGet("/admin/api/forms/{id:guid}", async (Guid id, IFormRuntime forms, CancellationToken cancellationToken) =>
{
    var definition = await forms.GetDefinitionAsync(id, cancellationToken).ConfigureAwait(false);
    return definition is null ? Results.NotFound() : Results.Json(ToFormApi(definition));
});

app.MapPost("/admin/api/forms", async (CreateFormRequest? request, IFormRuntime forms, CancellationToken cancellationToken) =>
{
    if (request is null || string.IsNullOrWhiteSpace(request.Name))
        return Results.BadRequest(new { error = "name gerekli." });

    var fields = (request.Fields is { Count: > 0 } ? request.Fields : DefaultContactFields())
        .Select(ToFieldInput)
        .ToList();

    try
    {
        var created = await forms.CreateDefinitionAsync(
                request.Name,
                request.Slug,
                request.Description,
                fields,
                request.Publish,
                cancellationToken)
            .ConfigureAwait(false);
        return Results.Created($"/admin/api/forms/{created.Id}", ToFormApi(created));
    }
    catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapPut("/admin/api/forms/{id:guid}", async (Guid id, UpdateFormRequest? request, IFormRuntime forms, CancellationToken cancellationToken) =>
{
    if (request is null || string.IsNullOrWhiteSpace(request.Name))
        return Results.BadRequest(new { error = "name gerekli." });
    if (request.Fields is null || request.Fields.Count == 0)
        return Results.BadRequest(new { error = "fields gerekli." });

    try
    {
        var updated = await forms.UpdateDefinitionAsync(
                id,
                request.Name,
                request.Slug,
                request.Description,
                request.Fields.Select(ToFieldInput).ToList(),
                request.Publish,
                cancellationToken)
            .ConfigureAwait(false);
        return updated is null ? Results.NotFound() : Results.Json(ToFormApi(updated));
    }
    catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapDelete("/admin/api/forms/{id:guid}", async (Guid id, IFormRuntime forms, CancellationToken cancellationToken) =>
{
    var deleted = await forms.DeleteDefinitionAsync(id, cancellationToken).ConfigureAwait(false);
    return deleted ? Results.NoContent() : Results.NotFound();
});

app.MapGet("/admin/api/forms/{id:guid}/submissions", async (Guid id, IFormRuntime forms, CancellationToken cancellationToken) =>
{
    var definition = await forms.GetDefinitionAsync(id, cancellationToken).ConfigureAwait(false);
    if (definition is null)
        return Results.NotFound();

    var submissions = await forms.ListSubmissionsAsync(id, cancellationToken).ConfigureAwait(false);
    return Results.Json(submissions.Select(ToSubmissionApi));
});

// Admin smoke / runtime doğrulama — Content submit Public `/api/forms/{slug}/submit`
app.MapPost("/admin/api/forms/{slug}/submit", async (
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

    return Results.Created($"/admin/api/forms/{result.Submission!.FormId}/submissions", ToSubmissionApi(result.Submission));
});

// Update pipeline — yalnızca manuel tetik; startup auto-update yok
app.MapGet("/admin/api/updates/status", async (IUpdatePipeline pipeline, CancellationToken cancellationToken) =>
{
    var status = await pipeline.GetStatusAsync(cancellationToken).ConfigureAwait(false);
    return Results.Json(ToUpdateStatusApi(status));
});

app.MapPost("/admin/api/updates/run", async (IUpdatePipeline pipeline, CancellationToken cancellationToken) =>
{
    var result = await pipeline.RunAsync(new UpdatePipelineRequest(), cancellationToken).ConfigureAwait(false);
    return result.Succeeded
        ? Results.Json(ToUpdateResultApi(result))
        : Results.Json(ToUpdateResultApi(result), statusCode: StatusCodes.Status409Conflict);
});

app.MapPost("/admin/api/updates/quarantine/clear", async (IUpdateQuarantine quarantine, CancellationToken cancellationToken) =>
{
    await quarantine.ClearAsync(cancellationToken).ConfigureAwait(false);
    return Results.NoContent();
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

static object ToFormApi(FormDefinitionDocument form) => new
{
    id = form.Id,
    name = form.Name,
    slug = form.Slug,
    description = form.Description,
    isPublished = form.IsPublished,
    fields = form.Fields.Select(f => new
    {
        key = f.Key,
        label = f.Label,
        fieldType = f.FieldType.ToString(),
        required = f.Required,
        placeholder = f.Placeholder,
        options = f.Options,
        sortOrder = f.SortOrder
    }),
    createdAtUtc = form.CreatedAtUtc,
    updatedAtUtc = form.UpdatedAtUtc
};

static object ToSubmissionApi(FormSubmissionDocument submission) => new
{
    id = submission.Id,
    formId = submission.FormId,
    formSlug = submission.FormSlug,
    values = submission.Values,
    submittedAtUtc = submission.SubmittedAtUtc
};

static FormFieldInput ToFieldInput(FormFieldRequest field) => new()
{
    Key = field.Key,
    Label = field.Label,
    FieldType = Enum.TryParse<FormFieldType>(field.FieldType, ignoreCase: true, out var type)
        ? type
        : FormFieldType.Text,
    Required = field.Required,
    Placeholder = field.Placeholder,
    Options = field.Options,
    SortOrder = field.SortOrder
};

static List<FormFieldRequest> DefaultContactFields() =>
[
    new FormFieldRequest("name", "Ad Soyad", "Text", true, null, null, 1),
    new FormFieldRequest("email", "E-posta", "Email", true, null, null, 2),
    new FormFieldRequest("message", "Mesaj", "TextArea", true, null, null, 3)
];

static object ToUpdateStatusApi(UpdatePipelineStatus status) => new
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

static object ToUpdateResultApi(UpdatePipelineResult result) => new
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

internal sealed record CreateFormRequest(
    string Name,
    string? Slug,
    string? Description,
    bool Publish = true,
    IReadOnlyList<FormFieldRequest>? Fields = null);

internal sealed record UpdateFormRequest(
    string Name,
    string? Slug,
    string? Description,
    bool? Publish,
    IReadOnlyList<FormFieldRequest> Fields);

internal sealed record FormFieldRequest(
    string Key,
    string Label,
    string? FieldType = "Text",
    bool Required = false,
    string? Placeholder = null,
    IReadOnlyList<string>? Options = null,
    int SortOrder = 0);
