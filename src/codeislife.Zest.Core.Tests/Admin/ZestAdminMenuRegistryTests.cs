using codeislife.Zest.Core.Admin;
using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Modules.Contents;
using codeislife.Zest.Modules.Forms;
using codeislife.Zest.Modules.Media;
using codeislife.Zest.Modules.PageBuilder;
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
                  "permission": "zest.content-types",
                  "parentId": "demo.root",
                  "icon": "demo"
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
        Assert.Equal("demo.root", item.ParentId);
        Assert.Equal("demo", item.Icon);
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
            typeof(FormsFeature).Assembly,
            typeof(PageBuilderFeature).Assembly);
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
        Assert.Contains(items, i => i.Id == "pagebuilder.studio");
        Assert.Contains(items, i => i.Id == "media.library");
        Assert.Contains(items, i => i.Id == "forms.inbox");

        var products = items.First(i => i.Id == "contents.products");
        Assert.Equal("/admin/catalog/product", products.Href);
        Assert.Equal(ZestPermissions.ContentTypes, products.Permission);

        var forms = items.First(i => i.Id == "forms.definitions");
        Assert.True(forms.IsActive("forms-inbox"));

        var inbox = items.First(i => i.Id == "forms.inbox");
        Assert.Equal("forms.definitions", inbox.ParentId);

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
    public void Registry_tree_nests_settings_and_forms_inbox()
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

        var tree = provider.GetRequiredService<IZestAdminMenuRegistry>().GetTreeFor(_ => true);
        var forms = Assert.Single(tree, n => n.Item.Id == "forms.definitions");
        Assert.Contains(forms.Children, c => c.Item.Id == "forms.inbox");

        var settings = Assert.Single(tree, n => n.Item.Id == "shell.settings");
        Assert.Contains(settings.Children, c => c.Item.Id == "shell.settings.site");
        Assert.Contains(settings.Children, c => c.Item.Id == "shell.settings.users");
        Assert.DoesNotContain(tree, n => n.Item.Id == "forms.inbox");
        Assert.DoesNotContain(tree, n => n.Item.Id == "shell.settings.site");
    }

    [Fact]
    public void FlattenLinked_excludes_dashboard_keeps_href_items()
    {
        var items = new ZestAdminMenuItem[]
        {
            new() { Id = "shell.dashboard", Label = "Dashboard", Href = "/admin", NavKey = "dashboard", Order = 1 },
            new() { Id = "group.only", Label = "Grup", Href = "", Order = 2 },
            new() { Id = "pages", Label = "Sayfalar", Href = "/admin/pages", NavKey = "pages", Order = 3 }
        };

        var links = ZestAdminMenuTree.FlattenLinked(items);
        Assert.Single(links);
        Assert.Equal("pages", links[0].Id);
    }

    [Fact]
    public void Tree_orphan_and_cycle_promote_to_root()
    {
        var items = new ZestAdminMenuItem[]
        {
            new() { Id = "a", Label = "A", Href = "/a", ParentId = "missing", Order = 1 },
            new() { Id = "b", Label = "B", Href = "/b", ParentId = "c", Order = 2 },
            new() { Id = "c", Label = "C", Href = "/c", ParentId = "b", Order = 3 }
        };

        var tree = ZestAdminMenuTree.Build(items);
        Assert.Equal(3, tree.Count);
        Assert.All(tree, n => Assert.Empty(n.Children));
    }

    [Fact]
    public void Sample_external_contributor_smoke_merges_nested_icon()
    {
        var services = new ServiceCollection();
        services.AddZestFeaturesFromAssemblies(
            typeof(ContentsFeature).Assembly,
            typeof(MediaFeature).Assembly,
            typeof(FormsFeature).Assembly);
        services.AddZestAdminMenu();
        services.AddZestAdminMenuContributor<StubShellContributor>();
        services.AddZestAdminMenuContributor<SampleAcmeMenuContributor>();
        using var provider = services.BuildServiceProvider();
        provider.GetRequiredService<IZestFeatureRegistry>();

        var registry = provider.GetRequiredService<IZestAdminMenuRegistry>();
        var items = registry.GetItems();
        Assert.Contains(items, i => i.Id == "acme.catalog");
        Assert.Contains(items, i => i.Id == "acme.catalog.items");

        var catalog = items.First(i => i.Id == "acme.catalog");
        Assert.Equal("cube", catalog.Icon);
        Assert.False(catalog.HasHref);

        var tree = registry.GetTreeFor(_ => true);
        var acme = Assert.Single(tree, n => n.Item.Id == "acme.catalog");
        var leaf = Assert.Single(acme.Children);
        Assert.Equal("acme.catalog.items", leaf.Item.Id);
        Assert.Equal("/admin/acme/items", leaf.Item.Href);
        Assert.Equal("list", leaf.Item.Icon);

        var dashboardLinks = ZestAdminMenuTree.FlattenLinked(registry.GetItemsFor(_ => true));
        Assert.Contains(dashboardLinks, i => i.Id == "acme.catalog.items");
        Assert.DoesNotContain(dashboardLinks, i => i.Id == "acme.catalog");
    }

    [Fact]
    public void Module_versions_include_admin_menu_bump()
    {
        Assert.Equal("0.3.2", new ContentsFeature().Manifest.Version);
        Assert.Equal("0.5.2", new MediaFeature().Manifest.Version);
        Assert.Equal("0.7.2", new FormsFeature().Manifest.Version);
        Assert.NotEmpty(new ContentsFeature().Manifest.AdminMenu);
        Assert.NotEmpty(new MediaFeature().Manifest.AdminMenu);
        Assert.NotEmpty(new FormsFeature().Manifest.AdminMenu);
        Assert.Equal("forms.definitions", new FormsFeature().Manifest.AdminMenu
            .First(i => i.Id == "forms.inbox").ParentId);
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
                Order = 10,
                Icon = "dashboard"
            },
            new()
            {
                Id = "shell.updates",
                Label = "Güncelleme",
                Href = "/admin/updates",
                NavKey = "updates",
                Order = 90,
                Permission = ZestPermissions.Updates,
                Icon = "updates"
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
                Id = "shell.settings.site",
                Label = "Site kimliği",
                Href = "/admin/settings/site",
                NavKey = "settings-site",
                Section = ZestAdminMenuSections.Settings,
                Order = 20,
                Permission = ZestPermissions.Settings,
                ParentId = "shell.settings",
                Icon = "site"
            },
            new()
            {
                Id = "shell.settings.users",
                Label = "Kullanıcılar",
                Href = "/admin/settings/users",
                NavKey = "settings-users",
                Section = ZestAdminMenuSections.Settings,
                Order = 50,
                Permission = ZestPermissions.Users,
                ParentId = "shell.settings",
                Icon = "users"
            }
        ];
    }

    /// <summary>Dış paket contribution smoke — href’siz grup + nested yaprak + icon.</summary>
    private sealed class SampleAcmeMenuContributor : IZestAdminMenuContributor
    {
        public IReadOnlyList<ZestAdminMenuItem> Contribute() =>
        [
            new()
            {
                Id = "acme.catalog",
                Label = "Acme Katalog",
                Href = "",
                Section = ZestAdminMenuSections.Main,
                Order = 55,
                Icon = "cube"
            },
            new()
            {
                Id = "acme.catalog.items",
                Label = "Kalemler",
                Href = "/admin/acme/items",
                NavKey = "acme-items",
                Section = ZestAdminMenuSections.Main,
                Order = 56,
                ParentId = "acme.catalog",
                Permission = ZestPermissions.ContentTypes,
                Icon = "list"
            }
        ];
    }
}
