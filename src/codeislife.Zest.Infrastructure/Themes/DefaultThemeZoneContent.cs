using System.Net;
using System.Text;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Themes;

namespace codeislife.Zest.Infrastructure.Themes;

/// <summary>
/// Varsayılan zone chrome (Header/Footer) + Content stub veya live gövde + pane stub.
/// Atanmış region HTML'i <paramref name="assignedZoneHtml"/> ile override edilir.
/// </summary>
public static class DefaultThemeZoneContent
{
    public static IReadOnlyDictionary<string, string> Build(
        IZestTheme theme,
        IZestFeatureRegistry? features = null,
        string? contentHtml = null,
        IReadOnlyDictionary<string, string>? assignedZoneHtml = null)
    {
        ArgumentNullException.ThrowIfNull(theme);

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
                ZestThemeZoneRole.Header => RenderHeader(theme),
                ZestThemeZoneRole.Content => string.IsNullOrWhiteSpace(contentHtml)
                    ? RenderContentStub(theme, features)
                    : contentHtml,
                ZestThemeZoneRole.Footer => RenderFooter(),
                _ => RenderPane(zone)
            };
        }

        return map;
    }

    private static string RenderHeader(IZestTheme theme) =>
        $$"""
            <header class="zest-site-header">
              <p class="zest-brand">Zest</p>
              <p class="zest-tagline">code is life · {{Encode(theme.Manifest.Name)}} tema</p>
              <nav class="zest-site-nav" aria-label="Ana">
                <a href="/">Ana sayfa</a>
                <a href="/urunler">Ürünler</a>
              </nav>
            </header>
        """;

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
