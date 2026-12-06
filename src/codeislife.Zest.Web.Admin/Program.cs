using codeislife.Zest.Core.Admin;
using codeislife.Zest.Core.Admin.Help;
using codeislife.Zest.Core.Assets;
using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.ControlPlane;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Studio;
using codeislife.Zest.Core.Recipes;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Widgets;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Infrastructure.Installation;
using codeislife.Zest.Infrastructure.Observability;
using codeislife.Zest.Infrastructure.Security;
using codeislife.Zest.Infrastructure.Sites;
using codeislife.Zest.Hosting;
using codeislife.Zest.Modules.Contents.Recipes;
using codeislife.Zest.Web.Admin.Admin;
using codeislife.Zest.Web.Admin.Api;
using codeislife.Zest.Web.Admin.Auth;
using codeislife.Zest.Web.Admin.Hubs;
using codeislife.Zest.Web.Admin.Installation;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);
builder.AddZestInstallationOverlay();

builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();
builder.Services.AddSingleton<IPreviewSessionStore, InMemoryPreviewSessionStore>();
builder.Services.Configure<PreviewTokenOptions>(
    builder.Configuration.GetSection(PreviewTokenOptions.SectionName));
builder.Services.Configure<ZestHostOptions>(
    builder.Configuration.GetSection(ZestHostOptions.SectionName));
builder.Services.AddSingleton<IPreviewDraftTokenService>(sp =>
{
    var opts = sp.GetRequiredService<IOptions<PreviewTokenOptions>>().Value;
    return new HmacPreviewDraftTokenService(opts);
});
builder.Services.AddSingleton<IPublicEditorSessionService>(sp =>
{
    var opts = sp.GetRequiredService<IOptions<PreviewTokenOptions>>().Value;
    return new HmacPublicEditorSessionService(opts);
});

// Prod polish: varsayılan PreviewToken imza anahtarı uyarısı (deploy yok — yalnızca log).
{
    var previewOpts = builder.Configuration
        .GetSection(PreviewTokenOptions.SectionName)
        .Get<PreviewTokenOptions>() ?? new PreviewTokenOptions();
    if (!builder.Environment.IsDevelopment() && previewOpts.IsUsingDevelopmentSigningKey)
    {
        Console.Error.WriteLine(
            "[Zest] UYARI: Zest:PreviewToken:SigningKey hâlâ geliştirme varsayılanı. " +
            "Prod/staging’de güçlü bir anahtar ayarlayın (deploy Mehmet onayıyla).");
    }

    var authOpts = builder.Configuration
        .GetSection(ZestAuthOptions.SectionName)
        .Get<ZestAuthOptions>() ?? new ZestAuthOptions();
    if (!builder.Environment.IsDevelopment()
        && authOpts.Mode == ZestAuthMode.AspNetIdentity
        && authOpts.AspNetIdentity.UsesDefaultSeedPasswords())
    {
        Console.Error.WriteLine(
            "[Zest] UYARI: AspNetIdentity seed şifreleri hâlâ Admin123!/Editor123!. " +
            "Zest:Auth:AspNetIdentity:SeedAdminPassword / SeedEditorPassword ayarlayın.");
    }
}

builder.Services.AddZestInfrastructure(builder.Configuration);
builder.Services.AddZestDataProtection(builder.Configuration, builder.Environment);
builder.Services.AddZestObservability(builder.Configuration);
builder.Services.ConfigureZestDrain(builder.Configuration);
builder.Services.ConfigureZestReadiness(builder.Configuration);
builder.Services.ConfigureZestSchema(builder.Configuration);
builder.Services.Configure<ZestRecipeOptions>(options =>
{
    options.RootPath ??= Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "..", "recipes"));
});
builder.Services.AddSingleton<IContentSeedHook, ContentsContentSeedHook>();
// CP8 — thin bootstrap: Themes + Features + Widgets + Asset + Control Plane
builder.Services.AddZestPackageStack(
    ZestStandardPackageAssemblies.Features,
    ZestStandardPackageAssemblies.Widgets,
    ZestStandardPackageAssemblies.Themes);
builder.Services.AddZestAdminMenu();
builder.Services.AddZestAdminMenuContributor<ZestAdminShellMenuContributor>();
builder.Services.AddZestAdminHelp();
builder.Services.AddZestAdminHelpContributor<ZestAdminShellHelpContributor>();
builder.Services.AddZestAdminAuth(builder.Configuration);

var app = builder.Build();
app.UseZestReleaseLogScope();
app.UseZestFeatures();
app.UseZestSiteAndCulture();
app.UseZestThemes();
app.UseZestWidgets();
app.UseZestPackageControlPlane();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/admin/error");
}

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseZestFirstRunGate();

app.MapGet("/", () => Results.Redirect("/admin"));

// CP7 — liveness / readiness (process Blue-Green; hot-swap OUT)
app.MapGet("/health/live", () => Results.Ok(new { status = "live" }));
app.MapGet("/health/ready", async (IZestReadinessProbe probe, CancellationToken ct) =>
{
    var result = await probe.CheckAsync(ct);
    // CPH-R1: 503 gövdesi sade (hassas mesaj/warmup sızdırma yok); 200’de teşhis detayı kalır.
    return result.Ready
        ? Results.Ok(result)
        : Results.Json(
            ZestReadinessHttp.NotReady(result.Messages.LastOrDefault()),
            statusCode: StatusCodes.Status503ServiceUnavailable);
});

// Admin API ≠ Content API — kimlikli yönetim (draft/publish; edit ≠ publish)
app.MapZestAdminApi();

app.MapAreaControllerRoute(
    name: "admin",
    areaName: "Admin",
    pattern: "admin/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllers();
app.MapHub<PreviewHub>("/hubs/preview").RequireAuthorization();
// RCL Static Web Assets (P2) — host wwwroot UseStaticFiles yanında
app.MapZestStaticAssets();

app.Run();
