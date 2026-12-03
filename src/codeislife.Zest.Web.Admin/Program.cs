using codeislife.Zest.Core.Features;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Modules.Contents;
using codeislife.Zest.Modules.Forms;
using codeislife.Zest.Modules.Media;
using codeislife.Zest.Web.Admin.Hubs;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSignalR();
builder.Services.AddZestInfrastructureStubs();
builder.Services.AddZestFeatures(host =>
{
    host.AddFeature(new ContentsFeature());
    host.AddFeature(new MediaFeature());
    host.AddFeature(new FormsFeature());
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/admin/error");
}

app.UseStaticFiles();
app.UseRouting();

app.MapGet("/", () => Results.Redirect("/admin"));

app.MapAreaControllerRoute(
    name: "admin",
    areaName: "Admin",
    pattern: "admin/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllers();
app.MapHub<PreviewHub>("/hubs/preview");

app.Run();
