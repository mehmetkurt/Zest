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
using codeislife.Zest.Infrastructure.Sites;
using codeislife.Zest.Modules.Contents;
using codeislife.Zest.Modules.Contents.Recipes;
using codeislife.Zest.Modules.Forms;
using codeislife.Zest.Modules.Media;
using codeislife.Zest.Modules.PageBuilder;
using codeislife.Zest.Modules.Studio;
using codeislife.Zest.Modules.Payments;
using codeislife.Zest.Modules.WidgetKit;
using codeislife.Zest.Theme.Default;
using codeislife.Zest.Theme.Harbor;
using codeislife.Zest.Theme.UstaYapi;
using codeislife.Zest.Web.Admin.Admin;
using codeislife.Zest.Web.Admin.Api;
using codeislife.Zest.Web.Admin.Auth;
using codeislife.Zest.Web.Admin.Hubs;
using codeislife.Zest.Web.Admin.Installation;
using codeislife.Zest.Widget.Callout;
using codeislife.Zest.Widget.CategoryTiles;
using codeislife.Zest.Widget.Faq;
using codeislife.Zest.Widget.Hero;
using codeislife.Zest.Widget.ProductGrid;
using codeislife.Zest.Widget.ProjectGallery;
using codeislife.Zest.Widget.SpecList;
using codeislife.Zest.Widget.QuoteForm;
using codeislife.Zest.Widget.Testimonial;
using codeislife.Zest.Widget.TrustCounters;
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
builder.Services.AddZestThemesFromAssemblies(
    typeof(DefaultZestTheme).Assembly,
    typeof(HarborZestTheme).Assembly,
    typeof(UstaYapiZestTheme).Assembly);
builder.Services.Configure<ZestRecipeOptions>(options =>
{
    options.RootPath ??= Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, "..", "..", "recipes"));
});
builder.Services.AddSingleton<IContentSeedHook, ContentsContentSeedHook>();
builder.Services.AddZestFeaturesFromAssemblies(
    typeof(ContentsFeature).Assembly,
    typeof(MediaFeature).Assembly,
    typeof(FormsFeature).Assembly,
    typeof(PageBuilderFeature).Assembly,
    typeof(StudioFeature).Assembly,
    typeof(PaymentsStubFeature).Assembly,
    typeof(WidgetKitFeature).Assembly);
builder.Services.AddZestAdminMenu();
builder.Services.AddZestAdminMenuContributor<ZestAdminShellMenuContributor>();
builder.Services.AddZestAdminHelp();
builder.Services.AddZestAdminHelpContributor<ZestAdminShellHelpContributor>();
builder.Services.AddZestWidgetStrategiesFromAssemblies(
    typeof(CalloutWidgetStrategy).Assembly,
    typeof(HeroSlideshowWidgetStrategy).Assembly,
    typeof(CategoryTilesWidgetStrategy).Assembly,
    typeof(QuoteFormWidgetStrategy).Assembly,
    typeof(TrustCountersWidgetStrategy).Assembly,
    typeof(ProjectGalleryWidgetStrategy).Assembly,
    typeof(FaqWidgetStrategy).Assembly,
    typeof(TestimonialWidgetStrategy).Assembly,
    typeof(ProductGridWidgetStrategy).Assembly,
    typeof(SpecListWidgetStrategy).Assembly);
builder.Services.AddZestAssetCatalog();
builder.Services.AddZestPackageControlPlane();
builder.Services.AddZestAdminAuth(builder.Configuration);

var app = builder.Build();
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
