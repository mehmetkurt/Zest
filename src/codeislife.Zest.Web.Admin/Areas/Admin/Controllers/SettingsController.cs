using System.Security.Claims;
using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Forms;
using codeislife.Zest.Core.Installation;
using codeislife.Zest.Core.Localization;
using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Sites;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Widgets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>
/// Ayarlar — site kimliği/chrome + multi-site katalog + Forms Notify + Auth teşhis + tema/widget.
/// Theme/widget marketplace / Orchard Shell yok; registry yüzeyi.
/// </summary>
[Area("Admin")]
[Route("admin/settings")]
[Authorize(Policy = ZestAuthPolicies.CanManageSettings)]
public sealed class SettingsController(
    IZestThemeRegistry themes,
    IWidgetStrategyRegistry widgets,
    IWidgetEnablementStore enablement,
    IZestSettings settings,
    IZestSiteSettingsStore siteSettingsStore,
    IZestSiteCatalog siteCatalog,
    IZestSiteContext siteContext,
    IZestCultureCatalog cultureCatalog,
    IZestFormsNotifySettings formsNotifySettings,
    IZestFormsNotifySettingsStore formsNotifyStore,
    IOptions<ZestAuthOptions> authOptions,
    IOptions<ZestInstallationOptions> installationOptions,
    IZestInstallationState installationState,
    IZestInstallationConfigWriter installationWriter,
    IZestPermissionClaimMapper permissionMapper) : Controller
{
    [HttpGet("")]
    [HttpGet("index")]
    public IActionResult Index()
    {
        ViewData["Title"] = "Ayarlar";
        ViewData["Nav"] = "settings";
        return View();
    }

    [HttpGet("site")]
    public IActionResult Site()
    {
        ViewData["Title"] = "Site kimliği";
        ViewData["Nav"] = "settings-site";
        return View(BuildSiteViewModel());
    }

    [HttpPost("site")]
    [ValidateAntiForgeryToken]
    public IActionResult SaveSite(
        string? brand,
        string? organizationName,
        string? organizationDescription,
        string? telephone,
        string? email,
        string? logoUrl,
        string? streetAddress,
        string? addressLocality,
        string? addressRegion,
        string? postalCode,
        string? addressCountry,
        string? sameAs,
        string[]? navLabel,
        string[]? navHref,
        string[]? navEnabled,
        string[]? footerNavLabel,
        string[]? footerNavHref,
        string[]? footerNavEnabled,
        bool disclosureEnabled = false,
        string? disclosureText = null,
        string? disclosureLinkLabel = null,
        string? disclosureLinkHref = null,
        bool floatingEnabled = false,
        string? floatingAriaLabel = null,
        bool floatingTelEnabled = false,
        string? floatingTelHref = null,
        string? floatingTelLabel = null,
        string? floatingTelAria = null,
        bool floatingWaEnabled = false,
        string? floatingWaHref = null,
        string? floatingWaLabel = null,
        string? floatingWaAria = null,
        bool floatingMailtoEnabled = false,
        string? floatingMailtoHref = null,
        string? floatingMailtoLabel = null,
        string? floatingMailtoAria = null)
    {
        var nav = ParseNavRows(navLabel, navHref, navEnabled);
        var footerNav = ParseNavRows(footerNavLabel, footerNavHref, footerNavEnabled);

        var sameAsList = (sameAs ?? string.Empty)
            .Split(['\r', '\n', ',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .ToList();

        var overlay = new ZestSiteSettingsOverlay
        {
            Brand = string.IsNullOrWhiteSpace(brand) ? null : brand.Trim(),
            HeaderNav = nav,
            FooterNav = footerNav,
            DisclosureBand = new ZestDisclosureBandSettings
            {
                Enabled = disclosureEnabled,
                Text = string.IsNullOrWhiteSpace(disclosureText)
                    ? "Bu sitede teklif formları için kişisel veri işlenir."
                    : disclosureText.Trim(),
                LinkLabel = string.IsNullOrWhiteSpace(disclosureLinkLabel)
                    ? "KVKK aydınlatma"
                    : disclosureLinkLabel.Trim(),
                LinkHref = string.IsNullOrWhiteSpace(disclosureLinkHref) ? "/kvkk" : disclosureLinkHref.Trim()
            },
            Organization = new ZestOrganizationSettings
            {
                Name = string.IsNullOrWhiteSpace(organizationName) ? null : organizationName.Trim(),
                Description = string.IsNullOrWhiteSpace(organizationDescription)
                    ? null
                    : organizationDescription.Trim(),
                Telephone = string.IsNullOrWhiteSpace(telephone) ? null : telephone.Trim(),
                Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim(),
                LogoUrl = string.IsNullOrWhiteSpace(logoUrl) ? null : logoUrl.Trim(),
                Address = new ZestPostalAddressSettings
                {
                    StreetAddress = EmptyToNull(streetAddress),
                    AddressLocality = EmptyToNull(addressLocality),
                    AddressRegion = EmptyToNull(addressRegion),
                    PostalCode = EmptyToNull(postalCode),
                    AddressCountry = EmptyToNull(addressCountry) ?? "TR"
                },
                SameAs = sameAsList
            },
            FloatingContact = new ZestFloatingContactSettings
            {
                Enabled = floatingEnabled,
                AriaLabel = string.IsNullOrWhiteSpace(floatingAriaLabel)
                    ? "Hızlı iletişim"
                    : floatingAriaLabel.Trim(),
                Tel = new ZestFloatingContactSlot
                {
                    Enabled = floatingTelEnabled,
                    Href = string.IsNullOrWhiteSpace(floatingTelHref) ? "tel:" : floatingTelHref.Trim(),
                    Label = string.IsNullOrWhiteSpace(floatingTelLabel) ? "Ara" : floatingTelLabel.Trim(),
                    AriaLabel = string.IsNullOrWhiteSpace(floatingTelAria)
                        ? "Telefon ile ara"
                        : floatingTelAria.Trim()
                },
                WhatsApp = new ZestFloatingContactSlot
                {
                    Enabled = floatingWaEnabled,
                    Href = string.IsNullOrWhiteSpace(floatingWaHref) ? "https://wa.me/" : floatingWaHref.Trim(),
                    Label = string.IsNullOrWhiteSpace(floatingWaLabel) ? "WhatsApp" : floatingWaLabel.Trim(),
                    AriaLabel = string.IsNullOrWhiteSpace(floatingWaAria)
                        ? "WhatsApp ile yaz"
                        : floatingWaAria.Trim()
                },
                Mailto = new ZestFloatingContactSlot
                {
                    Enabled = floatingMailtoEnabled,
                    Href = string.IsNullOrWhiteSpace(floatingMailtoHref) ? "mailto:" : floatingMailtoHref.Trim(),
                    Label = string.IsNullOrWhiteSpace(floatingMailtoLabel) ? "E-posta" : floatingMailtoLabel.Trim(),
                    AriaLabel = string.IsNullOrWhiteSpace(floatingMailtoAria)
                        ? "E-posta gönder"
                        : floatingMailtoAria.Trim()
                }
            }
        };

        siteSettingsStore.SaveOverlay(overlay);
        TempData["Message"] = "Site kimliği ve chrome kaydedildi.";
        return RedirectToAction(nameof(Site));
    }

    private SettingsSiteViewModel BuildSiteViewModel()
    {
        var org = settings.GetOrganization();
        var band = settings.GetDisclosureBand();
        var fab = settings.GetFloatingContact();
        return new SettingsSiteViewModel
        {
            Brand = settings.GetChromeString("brand") ?? "Zest",
            OrganizationName = org.Name ?? string.Empty,
            OrganizationDescription = org.Description ?? string.Empty,
            Telephone = org.Telephone ?? string.Empty,
            Email = org.Email ?? string.Empty,
            LogoUrl = org.LogoUrl ?? string.Empty,
            StreetAddress = org.Address?.StreetAddress ?? string.Empty,
            AddressLocality = org.Address?.AddressLocality ?? string.Empty,
            AddressRegion = org.Address?.AddressRegion ?? string.Empty,
            PostalCode = org.Address?.PostalCode ?? string.Empty,
            AddressCountry = org.Address?.AddressCountry ?? "TR",
            SameAs = string.Join('\n', org.SameAs),
            HeaderNav = settings.GetHeaderNav(includeDisabled: true),
            FooterNav = settings.GetFooterNav(includeDisabled: true),
            DisclosureEnabled = band.Enabled,
            DisclosureText = band.Text,
            DisclosureLinkLabel = band.LinkLabel,
            DisclosureLinkHref = band.LinkHref,
            FloatingEnabled = fab.Enabled,
            FloatingAriaLabel = fab.AriaLabel,
            FloatingTelEnabled = fab.Tel.Enabled,
            FloatingTelHref = fab.Tel.Href,
            FloatingTelLabel = fab.Tel.Label,
            FloatingTelAria = fab.Tel.AriaLabel,
            FloatingWaEnabled = fab.WhatsApp.Enabled,
            FloatingWaHref = fab.WhatsApp.Href,
            FloatingWaLabel = fab.WhatsApp.Label,
            FloatingWaAria = fab.WhatsApp.AriaLabel,
            FloatingMailtoEnabled = fab.Mailto.Enabled,
            FloatingMailtoHref = fab.Mailto.Href,
            FloatingMailtoLabel = fab.Mailto.Label,
            FloatingMailtoAria = fab.Mailto.AriaLabel
        };
    }

    private static List<ZestChromeNavItem> ParseNavRows(
        string[]? labels,
        string[]? hrefs,
        string[]? enabledFlags)
    {
        var nav = new List<ZestChromeNavItem>();
        var labelCount = labels?.Length ?? 0;
        for (var i = 0; i < labelCount; i++)
        {
            var label = labels![i]?.Trim();
            var href = i < (hrefs?.Length ?? 0) ? hrefs![i]?.Trim() : null;
            if (string.IsNullOrWhiteSpace(label) || string.IsNullOrWhiteSpace(href))
                continue;
            var enabled = i < (enabledFlags?.Length ?? 0)
                          && string.Equals(enabledFlags![i], "true", StringComparison.OrdinalIgnoreCase);
            nav.Add(new ZestChromeNavItem
            {
                Label = label,
                Href = href,
                Enabled = enabled
            });
        }

        return nav;
    }

    private static string? EmptyToNull(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    [HttpGet("auth")]
    public IActionResult Auth()
    {
        ViewData["Title"] = "Auth / OIDC";
        ViewData["Nav"] = "settings-auth";
        return View(BuildAuthViewModel());
    }

    /// <summary>Installation wizard stub — Persistence + IdentityStore seçici (salt okuma).</summary>
    [HttpGet("installation")]
    public async Task<IActionResult> Installation(
        [FromServices] IOptions<ZestPersistenceOptions> persistenceOptions,
        CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Kurulum";
        ViewData["Nav"] = "settings-installation";
        var auth = authOptions.Value;
        var persistence = persistenceOptions.Value;
        var install = installationOptions.Value;
        var marker = await installationState.ReadAsync(cancellationToken).ConfigureAwait(false);
        var installed = marker?.IsCompleted == true;
        var pendingRestart = string.Equals(
            marker?.Status,
            ZestInstallationStatuses.PendingRestart,
            StringComparison.OrdinalIgnoreCase);
        return View(new SettingsInstallationViewModel
        {
            WizardStatus = pendingRestart ? "pending-restart" : (installed ? "completed" : "stub"),
            Mode = install.Mode.ToString(),
            Installed = installed,
            Source = marker?.Source,
            RecipeApplied = marker?.RecipeApplied,
            PendingRecipe = marker?.PendingRecipe,
            AllowReconfigure = install.AllowReconfigure,
            StatePath = installationState.ResolvedPath,
            OverlayPath = installationWriter.OverlayPath,
            PendingRestart = pendingRestart,
            PersistenceProvider = persistence.Provider.ToString(),
            AuthMode = auth.Mode.ToString(),
            IdentityStore = auth.IdentityStore.ToString(),
            IdentityStoreChoices = ["Relational", "Mongo"],
            PersistenceProviderChoices = ["Sqlite", "PostgreSql", "MongoDb"],
            Note = pendingRestart
                ? "Overlay yazıldı — process’i yeniden başlatın (self-restart yok). PendingRecipe restart sonrası uygulanır."
                : installed
                    ? (install.AllowReconfigure
                        ? "Kurulum tamam — AllowReconfigure açık; /admin/setup yeniden yazılabilir. Export: …/installation/export."
                        : "Kurulum tamam — salt okuma teşhis. Export: GET /admin/api/settings/installation/export.")
                    : "First-run wizard: /admin/setup · API POST /admin/api/settings/installation overlay yazar."
        });
    }

    [HttpPost("auth/probe")]
    [ValidateAntiForgeryToken]
    public IActionResult AuthProbe(string? claimType, string? claimValue)
    {
        ViewData["Title"] = "Auth / OIDC";
        ViewData["Nav"] = "settings-auth";

        var type = string.IsNullOrWhiteSpace(claimType)
            ? authOptions.Value.OpenIdConnect.RoleClaimType
            : claimType.Trim();
        var value = claimValue?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(value))
        {
            TempData["Error"] = "Claim değeri gerekli (ör. editor / admin).";
            return RedirectToAction(nameof(Auth));
        }

        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim(type, value), new Claim(ClaimTypes.Name, "probe")],
            authenticationType: "oidc-probe"));
        var mapped = permissionMapper.MapPermissions(principal);
        var model = BuildAuthViewModel();
        model.ProbeClaimType = type;
        model.ProbeClaimValue = value;
        model.ProbePermissions = mapped;
        return View("Auth", model);
    }

    [HttpGet("forms-notify")]
    public IActionResult FormsNotify()
    {
        ViewData["Title"] = "Form bildirimleri";
        ViewData["Nav"] = "settings-forms-notify";
        return View(BuildFormsNotifyViewModel());
    }

    private SettingsAuthViewModel BuildAuthViewModel()
    {
        var auth = authOptions.Value;
        var oidc = auth.OpenIdConnect;
        return new SettingsAuthViewModel
        {
            Mode = auth.Mode,
            IdentityStore = auth.IdentityStore,
            UsersWritable = auth.Mode is ZestAuthMode.CookieStub or ZestAuthMode.AspNetIdentity,
            UsersWritePolicy = auth.Mode switch
            {
                ZestAuthMode.CookieStub =>
                    "CookieStub: /admin/settings/users yazılabilir (store CRUD).",
                ZestAuthMode.OpenIdConnect =>
                    "OpenIdConnect: Users yazma kapalı — IdP birincil; Admin liste teşhis stub.",
                ZestAuthMode.AspNetIdentity when auth.IdentityStore == ZestIdentityStoreKind.Mongo =>
                    "AspNetIdentity + IdentityStore=Mongo: Users yazılabilir (Mongo document store).",
                ZestAuthMode.AspNetIdentity =>
                    "AspNetIdentity + IdentityStore=Relational: Users yazılabilir (UserManager + EF).",
                _ => "Bilinmeyen mod."
            },
            Authority = oidc.Authority,
            ClientId = oidc.ClientId,
            HasClientSecret = !string.IsNullOrWhiteSpace(oidc.ClientSecret),
            CallbackPath = oidc.CallbackPath,
            RoleClaimType = oidc.RoleClaimType,
            NameClaimType = oidc.NameClaimType,
            Scopes = oidc.Scopes,
            ClaimMappings = auth.ClaimMappings
                .Select(r => new SettingsClaimMappingRow
                {
                    SourceClaimType = r.SourceClaimType,
                    SourceValue = r.SourceValue,
                    Permission = r.Permission
                })
                .ToList(),
            ExampleMappings = ZestClaimMappingExamples.RecommendedRoleMappings
                .Select(r => new SettingsClaimMappingRow
                {
                    SourceClaimType = r.SourceClaimType,
                    SourceValue = r.SourceValue,
                    Permission = r.Permission
                })
                .ToList(),
            ProbeClaimType = oidc.RoleClaimType,
            ProbeClaimValue = string.Empty,
            ProbePermissions = []
        };
    }

    [HttpPost("forms-notify")]
    [ValidateAntiForgeryToken]
    public IActionResult SaveFormsNotify(
        bool enabled = false,
        string? webhookUrl = null,
        int webhookTimeoutSeconds = 5,
        bool emailEnabled = false,
        string? emailFrom = null,
        string? emailTo = null,
        string? smtpHost = null,
        int smtpPort = 25,
        bool useSsl = false,
        string? smtpUser = null,
        string? smtpPassword = null)
    {
        var current = formsNotifySettings.GetEffective();
        var password = string.IsNullOrWhiteSpace(smtpPassword)
            ? current.Email.SmtpPassword
            : smtpPassword.Trim();

        var to = (emailTo ?? string.Empty)
            .Split([',', ';', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var overlay = new ZestFormsNotifyOptions
        {
            Enabled = enabled,
            WebhookUrl = string.IsNullOrWhiteSpace(webhookUrl) ? null : webhookUrl.Trim(),
            WebhookTimeoutSeconds = Math.Clamp(webhookTimeoutSeconds, 1, 60),
            Email = new ZestFormsNotifyEmailOptions
            {
                Enabled = emailEnabled,
                From = string.IsNullOrWhiteSpace(emailFrom) ? null : emailFrom.Trim(),
                To = to,
                SmtpHost = string.IsNullOrWhiteSpace(smtpHost) ? null : smtpHost.Trim(),
                SmtpPort = smtpPort is > 0 and < 65536 ? smtpPort : 25,
                UseSsl = useSsl,
                SmtpUser = string.IsNullOrWhiteSpace(smtpUser) ? null : smtpUser.Trim(),
                SmtpPassword = password
            }
        };

        formsNotifyStore.SaveOverlay(overlay);
        TempData["Message"] = "Form bildirim ayarları kaydedildi. Gönderim kutusu birincil kalır; bildirim best-effort’dur.";
        return RedirectToAction(nameof(FormsNotify));
    }

    private SettingsFormsNotifyViewModel BuildFormsNotifyViewModel()
    {
        var opts = formsNotifySettings.GetEffective();
        var hasOverlay = formsNotifyStore.GetOverlay() is not null;
        return new SettingsFormsNotifyViewModel
        {
            Enabled = opts.Enabled,
            WebhookUrl = opts.WebhookUrl ?? string.Empty,
            WebhookTimeoutSeconds = opts.WebhookTimeoutSeconds,
            EmailEnabled = opts.Email.Enabled,
            EmailFrom = opts.Email.From ?? string.Empty,
            EmailTo = string.Join(", ", opts.Email.To ?? []),
            SmtpHost = opts.Email.SmtpHost ?? string.Empty,
            SmtpPort = opts.Email.SmtpPort,
            UseSsl = opts.Email.UseSsl,
            SmtpUser = opts.Email.SmtpUser ?? string.Empty,
            HasSmtpPassword = !string.IsNullOrEmpty(opts.Email.SmtpPassword),
            Source = hasOverlay ? "overlay" : "appsettings"
        };
    }

    [HttpGet("sites")]
    public IActionResult Sites()
    {
        ViewData["Title"] = "Siteler";
        ViewData["Nav"] = "settings-sites";
        return View(BuildSitesViewModel());
    }

    [HttpPost("sites/update")]
    [ValidateAntiForgeryToken]
    public IActionResult UpdateSite(
        string id,
        string name,
        string? hostName,
        string defaultCultureName)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            TempData["Error"] = "Site id gerekli.";
            return RedirectToAction(nameof(Sites));
        }

        var culture = cultureCatalog.Find(defaultCultureName);
        if (culture is null)
        {
            TempData["Error"] = $"Bilinmeyen kültür: {defaultCultureName}";
            return RedirectToAction(nameof(Sites));
        }

        try
        {
            var ok = siteCatalog.TryUpdate(id.Trim(), new ZestSiteUpdateInput
            {
                Name = name,
                HostName = hostName ?? string.Empty,
                DefaultCultureName = culture.Name
            });
            TempData[ok ? "Message" : "Error"] = ok
                ? $"Site güncellendi: {id.Trim()}"
                : $"Site bulunamadı: {id.Trim()}";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Sites));
    }

    private SettingsSitesViewModel BuildSitesViewModel() =>
        new()
        {
            ResolvedSiteId = siteContext.Current.Id,
            Cultures = cultureCatalog.Cultures
                .Select(c => new SettingsCultureOption { Name = c.Name, DisplayName = c.DisplayName })
                .ToList(),
            Sites = siteCatalog.Sites
                .Select(s => new SettingsSiteRow
                {
                    Id = s.Id,
                    Name = s.Name,
                    HostName = s.HostName,
                    DefaultCultureName = s.DefaultCultureName,
                    IsDefault = s.IsDefault
                })
                .ToList(),
            HygieneNote =
                "Hostname → site iskeleti (Public resolver). Tek DB çok müşteri / Orchard Shell OUT — stub edit; tenant marketplace yok."
        };

    [HttpGet("themes")]
    public IActionResult Themes()
    {
        ViewData["Title"] = "Temalar";
        ViewData["Nav"] = "settings-themes";

        var activeId = themes.ActiveThemeId;
        var model = new SettingsThemesViewModel
        {
            ActiveThemeId = activeId,
            Themes = themes.Themes
                .OrderBy(t => t.Manifest.Id, StringComparer.OrdinalIgnoreCase)
                .Select(t => new SettingsThemeRow
                {
                    Id = t.Manifest.Id,
                    Name = t.Manifest.Name,
                    Version = t.Manifest.Version,
                    Description = t.Manifest.Description,
                    ZoneCount = t.Manifest.Zones.Count,
                    IsActive = string.Equals(t.Manifest.Id, activeId, StringComparison.OrdinalIgnoreCase)
                })
                .ToList()
        };
        return View(model);
    }

    [HttpPost("themes/activate")]
    [ValidateAntiForgeryToken]
    public IActionResult ActivateTheme(string themeId)
    {
        if (string.IsNullOrWhiteSpace(themeId))
        {
            TempData["Error"] = "Tema kimliği gerekli.";
            return RedirectToAction(nameof(Themes));
        }

        try
        {
            themes.SetActive(themeId.Trim());
            TempData["Message"] = $"Aktif tema: {themeId.Trim()}";
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
        }

        return RedirectToAction(nameof(Themes));
    }

    [HttpGet("widgets")]
    public IActionResult Widgets()
    {
        ViewData["Title"] = "Widget’lar";
        ViewData["Nav"] = "settings-widgets";

        var model = new SettingsWidgetsViewModel
        {
            Widgets = widgets.Strategies
                .OrderBy(s => s.WidgetType, StringComparer.OrdinalIgnoreCase)
                .Select(s => new SettingsWidgetRow
                {
                    Type = s.WidgetType,
                    Label = s.Manifest.Label,
                    Version = s.Manifest.Version,
                    Description = s.Manifest.Description,
                    FieldCount = s.Manifest.Fields.Count,
                    IsEnabled = enablement.IsEnabled(s.WidgetType)
                })
                .ToList()
        };
        return View(model);
    }

    [HttpPost("widgets/enablement")]
    [ValidateAntiForgeryToken]
    public IActionResult SetWidgetEnablement(string widgetType, bool enabled)
    {
        if (string.IsNullOrWhiteSpace(widgetType))
        {
            TempData["Error"] = "Widget tipi gerekli.";
            return RedirectToAction(nameof(Widgets));
        }

        var type = widgetType.Trim();
        if (widgets.GetStrategy(type) is null)
        {
            TempData["Error"] = $"Widget kayıtlı değil: {type}";
            return RedirectToAction(nameof(Widgets));
        }

        enablement.SetEnabled(type, enabled);
        TempData["Message"] = enabled
            ? $"Widget etkin: {type}"
            : $"Widget devre dışı: {type}";
        return RedirectToAction(nameof(Widgets));
    }
}

/// <summary>Ayarlar → site kimliği / chrome view modeli.</summary>
public sealed class SettingsSiteViewModel
{
    public required string Brand { get; init; }
    public required string OrganizationName { get; init; }
    public required string OrganizationDescription { get; init; }
    public required string Telephone { get; init; }
    public required string Email { get; init; }
    public required string LogoUrl { get; init; }
    public required string StreetAddress { get; init; }
    public required string AddressLocality { get; init; }
    public required string AddressRegion { get; init; }
    public required string PostalCode { get; init; }
    public required string AddressCountry { get; init; }
    public required string SameAs { get; init; }
    public required IReadOnlyList<ZestChromeNavItem> HeaderNav { get; init; }
    public required IReadOnlyList<ZestChromeNavItem> FooterNav { get; init; }
    public required bool DisclosureEnabled { get; init; }
    public required string DisclosureText { get; init; }
    public required string DisclosureLinkLabel { get; init; }
    public required string DisclosureLinkHref { get; init; }
    public required bool FloatingEnabled { get; init; }
    public required string FloatingAriaLabel { get; init; }
    public required bool FloatingTelEnabled { get; init; }
    public required string FloatingTelHref { get; init; }
    public required string FloatingTelLabel { get; init; }
    public required string FloatingTelAria { get; init; }
    public required bool FloatingWaEnabled { get; init; }
    public required string FloatingWaHref { get; init; }
    public required string FloatingWaLabel { get; init; }
    public required string FloatingWaAria { get; init; }
    public required bool FloatingMailtoEnabled { get; init; }
    public required string FloatingMailtoHref { get; init; }
    public required string FloatingMailtoLabel { get; init; }
    public required string FloatingMailtoAria { get; init; }
}

/// <summary>Ayarlar → Installation wizard stub view modeli.</summary>
public sealed class SettingsInstallationViewModel
{
    public required string WizardStatus { get; init; }
    public required string Mode { get; init; }
    public required bool Installed { get; init; }
    public string? Source { get; init; }
    public string? RecipeApplied { get; init; }
    public string? PendingRecipe { get; init; }
    public required bool AllowReconfigure { get; init; }
    public required string StatePath { get; init; }
    public required string OverlayPath { get; init; }
    public required bool PendingRestart { get; init; }
    public required string PersistenceProvider { get; init; }
    public required string AuthMode { get; init; }
    public required string IdentityStore { get; init; }
    public required IReadOnlyList<string> IdentityStoreChoices { get; init; }
    public required IReadOnlyList<string> PersistenceProviderChoices { get; init; }
    public required string Note { get; init; }
}

/// <summary>Ayarlar → Auth / OIDC teşhis view modeli.</summary>
public sealed class SettingsAuthViewModel
{
    public required ZestAuthMode Mode { get; init; }
    public required ZestIdentityStoreKind IdentityStore { get; init; }
    public required bool UsersWritable { get; init; }
    public required string UsersWritePolicy { get; init; }
    public required string Authority { get; init; }
    public required string ClientId { get; init; }
    public required bool HasClientSecret { get; init; }
    public required string CallbackPath { get; init; }
    public required string RoleClaimType { get; init; }
    public required string NameClaimType { get; init; }
    public required IReadOnlyList<string> Scopes { get; init; }
    public required IReadOnlyList<SettingsClaimMappingRow> ClaimMappings { get; init; }
    public required IReadOnlyList<SettingsClaimMappingRow> ExampleMappings { get; init; }
    public string ProbeClaimType { get; set; } = "role";
    public string ProbeClaimValue { get; set; } = string.Empty;
    public IReadOnlyList<string> ProbePermissions { get; set; } = [];
}

public sealed class SettingsClaimMappingRow
{
    public required string SourceClaimType { get; init; }
    public required string SourceValue { get; init; }
    public required string Permission { get; init; }
}

/// <summary>Ayarlar → Forms Notify view modeli.</summary>
public sealed class SettingsFormsNotifyViewModel
{
    public required bool Enabled { get; init; }
    public required string WebhookUrl { get; init; }
    public required int WebhookTimeoutSeconds { get; init; }
    public required bool EmailEnabled { get; init; }
    public required string EmailFrom { get; init; }
    public required string EmailTo { get; init; }
    public required string SmtpHost { get; init; }
    public required int SmtpPort { get; init; }
    public required bool UseSsl { get; init; }
    public required string SmtpUser { get; init; }
    public required bool HasSmtpPassword { get; init; }
    /// <summary><c>overlay</c> veya <c>appsettings</c>.</summary>
    public required string Source { get; init; }
}

/// <summary>Ayarlar → temalar view modeli.</summary>
public sealed class SettingsThemesViewModel
{
    public required string ActiveThemeId { get; init; }
    public required IReadOnlyList<SettingsThemeRow> Themes { get; init; }
}

/// <summary>Tema satırı.</summary>
public sealed class SettingsThemeRow
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Version { get; init; }
    public string? Description { get; init; }
    public required int ZoneCount { get; init; }
    public required bool IsActive { get; init; }
}

/// <summary>Ayarlar → widget’lar view modeli.</summary>
public sealed class SettingsWidgetsViewModel
{
    public required IReadOnlyList<SettingsWidgetRow> Widgets { get; init; }
}

/// <summary>Widget satırı.</summary>
public sealed class SettingsWidgetRow
{
    public required string Type { get; init; }
    public required string Label { get; init; }
    public required string Version { get; init; }
    public string? Description { get; init; }
    public required int FieldCount { get; init; }
    public required bool IsEnabled { get; init; }
}

/// <summary>Ayarlar → multi-site katalog view modeli.</summary>
public sealed class SettingsSitesViewModel
{
    public required string? ResolvedSiteId { get; init; }
    public required IReadOnlyList<SettingsSiteRow> Sites { get; init; }
    public required IReadOnlyList<SettingsCultureOption> Cultures { get; init; }
    public required string HygieneNote { get; init; }
}

public sealed class SettingsSiteRow
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public string? HostName { get; init; }
    public required string DefaultCultureName { get; init; }
    public required bool IsDefault { get; init; }
}

public sealed class SettingsCultureOption
{
    public required string Name { get; init; }
    public required string DisplayName { get; init; }
}
