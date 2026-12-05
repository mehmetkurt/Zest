using codeislife.Zest.Core.Admin;
using codeislife.Zest.Core.Auth;

namespace codeislife.Zest.Web.Admin.Admin;

/// <summary>
/// Host shell menüleri — Feature paketine ait olmayan Dashboard / Güncelleme / Ayarlar.
/// Katalog CT menüleri Contents/Media/Forms manifest’lerinde.
/// </summary>
public sealed class ZestAdminShellMenuContributor : IZestAdminMenuContributor
{
    public IReadOnlyList<ZestAdminMenuItem> Contribute() =>
    [
        new()
        {
            Id = "shell.dashboard",
            Label = "Dashboard",
            Href = "/admin",
            NavKey = "dashboard",
            Section = ZestAdminMenuSections.Main,
            Order = 10,
            Icon = "dashboard"
        },
        new()
        {
            Id = "shell.updates",
            Label = "Güncelleme",
            Href = "/admin/updates",
            NavKey = "updates",
            Section = ZestAdminMenuSections.Main,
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
            Id = "shell.settings.themes",
            Label = "Temalar",
            Href = "/admin/settings/themes",
            NavKey = "settings-themes",
            Section = ZestAdminMenuSections.Settings,
            Order = 30,
            Permission = ZestPermissions.Settings,
            ParentId = "shell.settings",
            Icon = "themes"
        },
        new()
        {
            Id = "shell.settings.widgets",
            Label = "Widget’lar",
            Href = "/admin/settings/widgets",
            NavKey = "settings-widgets",
            Section = ZestAdminMenuSections.Settings,
            Order = 40,
            Permission = ZestPermissions.Settings,
            ParentId = "shell.settings",
            Icon = "widgets"
        },
        new()
        {
            Id = "shell.settings.installation",
            Label = "Kurulum",
            Href = "/admin/settings/installation",
            NavKey = "settings-installation",
            Section = ZestAdminMenuSections.Settings,
            Order = 45,
            Permission = ZestPermissions.Settings,
            ParentId = "shell.settings",
            Icon = "settings"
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
