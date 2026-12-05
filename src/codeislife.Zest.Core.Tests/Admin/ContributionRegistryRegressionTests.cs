using codeislife.Zest.Core.Admin;
using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Infrastructure.Canvas;
using codeislife.Zest.Infrastructure.Hosting;
using codeislife.Zest.Modules.Contents;
using codeislife.Zest.Modules.Forms;
using codeislife.Zest.Modules.Media;
using codeislife.Zest.Modules.PageBuilder;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Admin;

/// <summary>
/// Phase 8 madde 15 — shell menü + module adminMenu + canvas pattern contribution regression.
/// </summary>
public sealed class ContributionRegistryRegressionTests
{
    [Fact]
    public void Shell_contributor_source_includes_phase8_settings_entries()
    {
        var root = FindRepoRoot();
        var shell = Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Admin", "ZestAdminShellMenuContributor.cs");
        Assert.True(File.Exists(shell));

        var text = File.ReadAllText(shell);
        Assert.Contains("shell.settings.sites", text, StringComparison.Ordinal);
        Assert.Contains("/admin/settings/sites", text, StringComparison.Ordinal);
        Assert.Contains("shell.settings.forms-notify", text, StringComparison.Ordinal);
        Assert.Contains("/admin/settings/forms-notify", text, StringComparison.Ordinal);
        Assert.Contains("shell.settings.auth", text, StringComparison.Ordinal);
        Assert.Contains("/admin/settings/auth", text, StringComparison.Ordinal);
        Assert.Contains("Form bildirimleri", text, StringComparison.Ordinal);
        Assert.Contains("shell.settings.site", text, StringComparison.Ordinal);
        Assert.Contains("shell.settings.users", text, StringComparison.Ordinal);
    }

    [Fact]
    public void Registry_merges_modules_with_phase8_shell_settings()
    {
        var services = new ServiceCollection();
        services.AddZestFeaturesFromAssemblies(
            typeof(ContentsFeature).Assembly,
            typeof(MediaFeature).Assembly,
            typeof(FormsFeature).Assembly,
            typeof(PageBuilderFeature).Assembly);
        services.AddZestAdminMenu();
        services.AddZestAdminMenuContributor<Phase8ShellContributor>();
        using var provider = services.BuildServiceProvider();
        provider.GetRequiredService<IZestFeatureRegistry>();

        var registry = provider.GetRequiredService<IZestAdminMenuRegistry>();
        var items = registry.GetItems();

        Assert.Contains(items, i => i.Id == "contents.products");
        Assert.Contains(items, i => i.Id == "pagebuilder.studio");
        Assert.Contains(items, i => i.Id == "media.library");
        Assert.Contains(items, i => i.Id == "forms.inbox");
        Assert.Contains(items, i => i.Id == "shell.settings.sites");
        Assert.Contains(items, i => i.Id == "shell.settings.forms-notify");
        Assert.Contains(items, i => i.Id == "shell.settings.auth");

        var tree = registry.GetTreeFor(_ => true);
        var settings = Assert.Single(tree, n => n.Item.Id == "shell.settings");
        Assert.Contains(settings.Children, c => c.Item.Id == "shell.settings.sites");
        Assert.Contains(settings.Children, c => c.Item.Id == "shell.settings.forms-notify");
        Assert.Contains(settings.Children, c => c.Item.Id == "shell.settings.auth");
        Assert.DoesNotContain(tree, n => n.Item.Id == "shell.settings.sites");
        Assert.DoesNotContain(tree, n => n.Item.Id == "shell.settings.forms-notify");
        Assert.DoesNotContain(tree, n => n.Item.Id == "shell.settings.auth");
    }

    [Fact]
    public void Canvas_pattern_catalog_keeps_six_builtin_patterns()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestInfrastructureStubs();
        using var provider = services.BuildServiceProvider();

        var catalog = provider.GetRequiredService<IZestCanvasPatternCatalog>();
        Assert.IsType<StubZestCanvasPatternCatalog>(catalog);
        Assert.Equal(6, catalog.Patterns.Count);
        Assert.NotNull(catalog.Find("hero-tiles"));
        Assert.NotNull(catalog.Find("catalog-cta"));
        Assert.NotNull(catalog.Find("faq-quote"));
        Assert.NotNull(catalog.Find("testimonial-trust"));
        Assert.NotNull(catalog.Find("project-gallery-cta"));
        Assert.NotNull(catalog.Find("article-list-stub"));
    }

    private sealed class Phase8ShellContributor : IZestAdminMenuContributor
    {
        public IReadOnlyList<ZestAdminMenuItem> Contribute() =>
        [
            new()
            {
                Id = "shell.dashboard",
                Label = "Dashboard",
                Href = "/admin",
                NavKey = "dashboard",
                Order = 10,
                Icon = "dashboard"
            },
            new()
            {
                Id = "shell.settings",
                Label = "Özet",
                Href = "/admin/settings",
                NavKey = "settings",
                Section = ZestAdminMenuSections.Settings,
                Order = 10,
                Permission = ZestPermissions.Settings,
                Icon = "settings"
            },
            new()
            {
                Id = "shell.settings.sites",
                Label = "Siteler",
                Href = "/admin/settings/sites",
                NavKey = "settings-sites",
                Section = ZestAdminMenuSections.Settings,
                Order = 22,
                Permission = ZestPermissions.Settings,
                ParentId = "shell.settings",
                Icon = "sites"
            },
            new()
            {
                Id = "shell.settings.forms-notify",
                Label = "Form bildirimleri",
                Href = "/admin/settings/forms-notify",
                NavKey = "settings-forms-notify",
                Section = ZestAdminMenuSections.Settings,
                Order = 25,
                Permission = ZestPermissions.Settings,
                ParentId = "shell.settings",
                Icon = "forms"
            },
            new()
            {
                Id = "shell.settings.auth",
                Label = "Auth / OIDC",
                Href = "/admin/settings/auth",
                NavKey = "settings-auth",
                Section = ZestAdminMenuSections.Settings,
                Order = 48,
                Permission = ZestPermissions.Settings,
                ParentId = "shell.settings",
                Icon = "settings"
            }
        ];
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "codeislife.Zest.slnx")))
                return dir.FullName;
            dir = dir.Parent;
        }

        throw new InvalidOperationException("Repo kökü bulunamadı.");
    }
}
