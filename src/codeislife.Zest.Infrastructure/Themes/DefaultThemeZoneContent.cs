using System.Net;
using System.Text;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Themes;

namespace codeislife.Zest.Infrastructure.Themes;

/// <summary>
/// Varsayılan zone chrome (Header/Footer) + Content stub veya live gövde + pane stub.
/// Header/Footer IA nav <c>zest.settings.json</c> <c>chrome.headerNav</c> / <c>chrome.footerNav</c> ile config-driven.
/// Atanmış region HTML'i <paramref name="assignedZoneHtml"/> ile override edilir.
/// </summary>
public static class DefaultThemeZoneContent
{
    private static readonly Lazy<IZestSettings> EmbeddedSettings =
        new(() => ZestSettingsLoader.LoadEmbedded());

    public static IReadOnlyDictionary<string, string> Build(
        IZestTheme theme,
        IZestFeatureRegistry? features = null,
        string? contentHtml = null,
        IReadOnlyDictionary<string, string>? assignedZoneHtml = null,
        IZestSettings? settings = null)
    {
        ArgumentNullException.ThrowIfNull(theme);
        settings ??= EmbeddedSettings.Value;

        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var zone in theme.Manifest.Zones)
        {
            if (zone.Role != ZestThemeZoneRole.Content
                && assignedZoneHtml is not null
                && assignedZoneHtml.TryGetValue(zone.Id, out var assigned)
                && !string.IsNullOrWhiteSpace(assigned))
            {
                map[zone.Id] = assigned;
                continue;
            }

            map[zone.Id] = zone.Role switch
            {
                ZestThemeZoneRole.Header => RenderHeader(theme, settings),
                ZestThemeZoneRole.Content => string.IsNullOrWhiteSpace(contentHtml)
                    ? RenderContentStub(theme, features)
                    : contentHtml,
                ZestThemeZoneRole.Footer => RenderFooter(settings),
                _ => RenderPane(zone, settings)
            };
        }

        return map;
    }

    /// <summary>
    /// FloatingContact HTML — settings chrome; tema zone veya page-level chrome için.
    /// </summary>
    public static string RenderFloatingContact(IZestSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        var fab = settings.GetFloatingContact();
        if (!fab.Enabled)
            return string.Empty;

        var org = settings.GetOrganization();
        var sb = new StringBuilder();
        sb.Append("<div class=\"zest-pane zest-floating-contact\" data-pane-id=\"FloatingContact\" data-floating-contact=\"true\" role=\"navigation\" aria-label=\"");
        sb.Append(Encode(fab.AriaLabel));
        sb.Append("\">\n");

        var any = false;
        if (AppendSlot(sb, "tel", fab.Tel, ResolveTelHref(fab.Tel, org.Telephone)))
            any = true;
        if (AppendSlot(sb, "wa", fab.WhatsApp, ResolveWhatsAppHref(fab.WhatsApp, org.Telephone)))
            any = true;
        if (AppendSlot(sb, "mailto", fab.Mailto, ResolveMailtoHref(fab.Mailto, org.Email)))
            any = true;

        if (!any)
            return string.Empty;

        sb.Append("</div>\n");
        return sb.ToString();
    }

    private static string RenderHeader(IZestTheme theme, IZestSettings settings)
    {
        var brand = settings.GetChromeString("brand");
        if (string.IsNullOrWhiteSpace(brand))
            brand = "Zest";

        var nav = settings.GetHeaderNav();
        if (nav.Count == 0)
        {
            // Güvenli fallback — chrome yoksa minimal IA
            nav =
            [
                new ZestChromeNavItem { Label = "Ana sayfa", Href = "/", Enabled = true },
                new ZestChromeNavItem { Label = "Ürünler", Href = "/urunler", Enabled = true }
            ];
        }

        var sb = new StringBuilder();
        sb.Append("""
            <header class="zest-site-header" data-chrome-header="true">
              <p class="zest-brand">
            """);
        sb.Append(Encode(brand));
        sb.Append("""
            </p>
              <p class="zest-tagline">code is life · 
            """);
        sb.Append(Encode(theme.Manifest.Name));
        sb.Append("""
             tema</p>
              <nav class="zest-site-nav" aria-label="Ana" data-chrome-nav="true">
            """);
        foreach (var item in nav)
        {
            sb.Append("    <a href=\"")
                .Append(Encode(item.Href))
                .Append("\">")
                .Append(Encode(item.Label))
                .Append("</a>\n");
        }

        sb.Append("""
              </nav>
            </header>
            """);
        return sb.ToString();
    }

    private static string RenderContentStub(IZestTheme theme, IZestFeatureRegistry? features)
    {
        var sb = new StringBuilder();
        sb.Append("""
            <main class="zest-site-content" id="zest-content">
              <h1>Zest Public</h1>
              <p>Canvas gövde birincil — Content zone stub (live sayfa yok). Widget marketplace yok.</p>
            """);

        if (features is not null)
        {
            sb.Append("  <ul class=\"zest-feature-list\">\n");
            foreach (var feature in features.Features)
            {
                var state = features.GetState(feature.Manifest.Id);
                sb.Append("    <li>")
                    .Append(Encode(feature.Manifest.Id))
                    .Append(": ")
                    .Append(Encode(state.ToString()))
                    .Append("</li>\n");
            }
            sb.Append("  </ul>\n");
        }

        sb.Append("  <p class=\"zest-theme-meta\">Theme ")
            .Append(Encode(theme.Manifest.Id))
            .Append(" v")
            .Append(Encode(theme.Manifest.Version))
            .Append("</p>\n");
        sb.Append("</main>\n");
        return sb.ToString();
    }

    private static string RenderFooter(IZestSettings settings)
    {
        var brand = settings.GetChromeString("brand");
        if (string.IsNullOrWhiteSpace(brand))
            brand = "Zest";

        var nav = settings.GetFooterNav();
        if (nav.Count == 0)
        {
            nav =
            [
                new ZestChromeNavItem { Label = "KVKK Aydınlatma", Href = "/kvkk", Enabled = true },
                new ZestChromeNavItem { Label = "Teklif Al", Href = "/teklif", Enabled = true }
            ];
        }

        var sb = new StringBuilder();
        sb.Append("""
            <footer class="zest-site-footer" data-chrome-footer="true">
              <p>code is life · 
            """);
        sb.Append(Encode(brand));
        sb.Append("""
             CMS</p>
              <nav class="zest-site-footer__legal" aria-label="Footer" data-chrome-footer-nav="true">
            """);
        for (var i = 0; i < nav.Count; i++)
        {
            if (i > 0)
                sb.Append(" · ");
            var item = nav[i];
            sb.Append("<a href=\"")
                .Append(Encode(item.Href))
                .Append("\">")
                .Append(Encode(item.Label))
                .Append("</a>");
        }

        sb.Append("""

              </nav>
            </footer>
            """);
        return sb.ToString();
    }

    private static string RenderPane(ZestThemeZone zone, IZestSettings settings)
    {
        if (string.Equals(zone.Id, "FloatingContact", StringComparison.OrdinalIgnoreCase))
            return RenderFloatingContact(settings);

        return $"""
            <div class="zest-pane" data-pane-id="{Encode(zone.Id)}">
              <p>{Encode(zone.DisplayName ?? zone.Id)} pane stub</p>
            </div>
        """;
    }

    private static bool AppendSlot(
        StringBuilder sb,
        string kind,
        ZestFloatingContactSlot slot,
        string href)
    {
        if (!slot.Enabled || string.IsNullOrWhiteSpace(href))
            return false;

        var aria = string.IsNullOrWhiteSpace(slot.AriaLabel) ? slot.Label : slot.AriaLabel;
        var label = string.IsNullOrWhiteSpace(slot.Label) ? aria : slot.Label;
        var external = href.StartsWith("http", StringComparison.OrdinalIgnoreCase);
        sb.Append("  <a class=\"zest-floating-contact__slot zest-floating-contact__slot--");
        sb.Append(Encode(kind));
        sb.Append("\" href=\"");
        sb.Append(Encode(href));
        sb.Append("\" aria-label=\"");
        sb.Append(Encode(aria));
        sb.Append("\" title=\"");
        sb.Append(Encode(aria));
        sb.Append('"');
        if (external)
            sb.Append(" rel=\"noopener noreferrer\" target=\"_blank\"");
        sb.Append('>');
        sb.Append(Encode(label));
        sb.Append("</a>\n");
        return true;
    }

    private static string ResolveTelHref(ZestFloatingContactSlot slot, string? orgTelephone)
    {
        var href = slot.Href?.Trim() ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(href) && !string.Equals(href, "tel:", StringComparison.OrdinalIgnoreCase))
            return href;

        var digits = DigitsOnly(orgTelephone);
        return string.IsNullOrWhiteSpace(digits) ? href : "tel:" + digits;
    }

    private static string ResolveWhatsAppHref(ZestFloatingContactSlot slot, string? orgTelephone)
    {
        var href = slot.Href?.Trim() ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(href)
            && !string.Equals(href, "https://wa.me/", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(href, "https://wa.me", StringComparison.OrdinalIgnoreCase))
            return href;

        var digits = DigitsOnly(orgTelephone);
        return string.IsNullOrWhiteSpace(digits) ? href : "https://wa.me/" + digits;
    }

    private static string ResolveMailtoHref(ZestFloatingContactSlot slot, string? orgEmail)
    {
        var href = slot.Href?.Trim() ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(href) && !string.Equals(href, "mailto:", StringComparison.OrdinalIgnoreCase))
            return href;

        return string.IsNullOrWhiteSpace(orgEmail) ? href : "mailto:" + orgEmail.Trim();
    }

    private static string DigitsOnly(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return string.Empty;
        var sb = new StringBuilder(value.Length);
        foreach (var ch in value)
        {
            if (char.IsDigit(ch))
                sb.Append(ch);
        }

        return sb.ToString();
    }

    private static string Encode(string value) => WebUtility.HtmlEncode(value);
}
