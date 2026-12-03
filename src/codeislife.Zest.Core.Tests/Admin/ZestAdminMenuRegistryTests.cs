using codeislife.Zest.Core.Admin;
using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Modules.Contents;
using codeislife.Zest.Modules.Forms;
using codeislife.Zest.Modules.Media;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Admin;

public sealed class ZestAdminMenuRegistryTests
{
    [Fact]
    public void Manifest_adminMenu_parses_from_module_json()
    {
        const string json = """
            {
              "id": "Zest.Demo",
              "name": "Demo",
              "version": "1.0.0",
              "adminMenu": [
                {
                  "id": "demo.items",
                  "label": "Öğeler",
                  "href": "/admin/demo",
                  "navKey": "demo",
                  "activeWhen": ["demo-edit"],
                  "section": "main",
                  "order": 42,
                  "permission": "zest.content-types"
                }
              ]
            }
            """;

        var manifest = ZestModuleManifestLoader.Parse(json);
        Assert.Single(manifest.AdminMenu);
        var item = manifest.AdminMenu[0];
        Assert.Equal("demo.items", item.Id);
        Assert.Equal("/admin/demo", item.Href);
        Assert.Equal(42, item.Order);
        Assert.Equal(ZestPermissions.ContentTypes, item.Permission);
        Assert.True(item.IsActive("demo"));
        Assert.True(item.IsActive("demo-edit"));
        Assert.False(item.IsActive("other"));
    }

    [Fact]
    public void Registry_merges_feature_manifests_and_contributors()
    {
        var services = new ServiceCollection();
        services.AddZestFeaturesFromAssemblies(
            typeof(ContentsFeature).Assembly,
            typeof(MediaFeature).Assembly,
            typeof(FormsFeature).Assembly);
        services.AddZestAdminMenu();
        services.AddZestAdminMenuContributor<StubShellContributor>();
        using var provider = services.BuildServiceProvider();
        provider.GetRequiredService<IZestFeatureRegistry>();

        var registry = provider.GetRequiredService<IZestAdminMenuRegistry>();
        var items = registry.GetItems();

        Assert.Contains(items, i => i.Id == "shell.dashboard");
        Assert.Contains(items, i => i.Id == "contents.products");
        Assert.Contains(items, i => i.Id == "contents.projects");
        Assert.Contains(items, i => i.Id == "contents.articles");
        Assert.Contains(items, i => i.Id == "media.library");
        Assert.Contains(items, i => i.Id == "forms.inbox");

        var products = items.First(i => i.Id == "contents.products");
        Assert.Equal("/admin/products", products.Href);
        Assert.Equal(ZestPermissions.ContentTypes, products.Permission);

        var forms = items.First(i => i.Id == "forms.definitions");
        Assert.True(forms.IsActive("forms-inbox"));

        var settingsIdx = items.ToList().FindIndex(i => i.Section == ZestAdminMenuSections.Settings);
        var productsIdx = items.ToList().FindIndex(i => i.Id == "contents.products");
        Assert.True(productsIdx >= 0 && settingsIdx > productsIdx);

        var editorVisible = registry.GetItemsFor(p =>
            p is ZestPermissions.Edit or ZestPermissions.ContentTypes or ZestPermissions.Media
                or ZestPermissions.Forms or ZestPermissions.Panes);
        Assert.DoesNotContain(editorVisible, i => i.Id == "shell.updates");
        Assert.DoesNotContain(editorVisible, i => i.Id == "shell.settings.users");
        Assert.Contains(editorVisible, i => i.Id == "contents.products");
        Assert.Contains(editorVisible, i => i.Id == "shell.dashboard");
    }

    [Fact]
    public void Module_versions_include_admin_menu_bump()
    {
        Assert.Equal("0.3.0", new ContentsFeature().Manifest.Version);
        Assert.Equal("0.5.1", new MediaFeature().Manifest.Version);
        Assert.Equal("0.7.1", new FormsFeature().Manifest.Version);
        Assert.NotEmpty(new ContentsFeature().Manifest.AdminMenu);
        Assert.NotEmpty(new MediaFeature().Manifest.AdminMenu);
        Assert.NotEmpty(new FormsFeature().Manifest.AdminMenu);
    }

    private sealed class StubShellContributor : IZestAdminMenuContributor
    {
        public IReadOnlyList<ZestAdminMenuItem> Contribute() =>
        [
            new()
            {
                Id = "shell.dashboard",
                Label = "Dashboard",
                Href = "/admin",
                NavKey = "dashboard",
                Order = 10
            },
            new()
            {
                Id = "shell.updates",
                Label = "Güncelleme",
                Href = "/admin/updates",
                NavKey = "updates",
                Order = 90,
                Permission = ZestPermissions.Updates
            },
            new()
            {
                Id = "shell.settings.users",
                Label = "Kullanıcılar",
                Href = "/admin/settings/users",
                NavKey = "settings-users",
                Section = ZestAdminMenuSections.Settings,
                Order = 50,
                Permission = ZestPermissions.Users
            }
        ];
    }
}
