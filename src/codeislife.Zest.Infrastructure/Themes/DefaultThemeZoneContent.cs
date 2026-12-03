using System.Net;
using System.Text;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Themes;

namespace codeislife.Zest.Infrastructure.Themes;

/// <summary>
/// Varsayılan zone chrome (Header/Footer) + Content stub veya live gövde + pane stub.
/// Header IA nav <c>zest.settings.json</c> <c>chrome.headerNav</c> ile config-driven.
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
                ZestThemeZoneRole.Footer => RenderFooter(),
                _ => RenderPane(zone)
            };
        }

        return map;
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

    private static string RenderFooter() =>
        """
            <footer class="zest-site-footer">
              <p>code is life · Zest CMS</p>
              <p class="zest-site-footer__legal"><a href="/kvkk">KVKK Aydınlatma</a> · <a href="/teklif">Teklif Al</a></p>
            </footer>
        """;

    private static string RenderPane(ZestThemeZone zone)
    {
        if (string.Equals(zone.Id, "FloatingContact", StringComparison.OrdinalIgnoreCase))
            return RenderFloatingContactStub();

        return $"""
            <div class="zest-pane" data-pane-id="{Encode(zone.Id)}">
              <p>{Encode(zone.DisplayName ?? zone.Id)} pane stub</p>
            </div>
        """;
    }

    /// <summary>FloatingContact chrome — tel + WhatsApp FAB (pane assignment override edilebilir).</summary>
    private static string RenderFloatingContactStub() =>
        """
            <div class="zest-pane zest-floating-contact" data-pane-id="FloatingContact" data-floating-contact="true" role="navigation" aria-label="Hızlı iletişim">
              <a class="zest-floating-contact__slot zest-floating-contact__slot--tel" href="tel:" aria-label="Telefon ile ara" title="Telefon ile ara">Ara</a>
              <a class="zest-floating-contact__slot zest-floating-contact__slot--wa" href="https://wa.me/" aria-label="WhatsApp ile yaz" title="WhatsApp ile yaz" rel="noopener noreferrer" target="_blank">WhatsApp</a>
            </div>
        """;

    private static string Encode(string value) => WebUtility.HtmlEncode(value);
}
