using System.Net;
using System.Text;
using System.Text.Json;
using codeislife.Zest.Core.Seo;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Widgets;
using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Infrastructure.Themes;

namespace codeislife.Zest.Infrastructure.Forms;

/// <summary>
/// Public <c>/teklif</c> + <c>/kvkk</c> HTML — quote-form widget + tema zone; cart OUT.
/// </summary>
public sealed class QuoteFormPublicHtmlRenderer(
    IThemePageRenderer themePageRenderer,
    IPaneRegionAssignmentStore paneAssignments,
    IWidgetStrategyRegistry widgets,
    IZestSettings? settings = null)
{
    public async Task<string> RenderQuotePageAsync(
        IZestTheme theme,
        string? productSlug = null,
        string? productTitle = null,
        bool showSuccess = false,
        string? errorMessage = null,
        ZestSeoMeta? seo = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(theme);

        var strategy = widgets.GetStrategy("quote-form")
                       ?? throw new InvalidOperationException("quote-form widget strategy kayıtlı değil.");

        var payload = new Dictionary<string, string>
        {
            ["formSlug"] = ZestFormSeeds.QuoteSlug,
            ["submitAction"] = "/teklif",
            ["kvkkHref"] = "/kvkk"
        };
        if (!string.IsNullOrWhiteSpace(productSlug))
            payload["productSlug"] = productSlug;
        if (!string.IsNullOrWhiteSpace(productTitle))
            payload["productTitle"] = productTitle;
        if (showSuccess)
            payload["showSuccess"] = "true";
        if (!string.IsNullOrWhiteSpace(errorMessage))
            payload["errorMessage"] = errorMessage;

        var config = JsonSerializer.Serialize(payload);

        var formHtml = strategy.RenderHtml(config);
        var sb = new StringBuilder();
        sb.Append("""
            <main class="zest-site-content zest-quote-page" id="zest-content" data-quote-page="true">
            """);
        sb.Append(formHtml);
        sb.Append("</main>\n");

        return await WrapThemeAsync(theme, sb.ToString(), documentTitle: "Teklif Al", seo, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<string> RenderKvkkPageAsync(
        IZestTheme theme,
        ZestSeoMeta? seo = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(theme);

        var content = """
            <main class="zest-site-content zest-kvkk-page" id="zest-content" data-kvkk-page="true">
              <header class="zest-kvkk-header">
                <p class="zest-catalog-eyebrow">Yasal</p>
                <h1>KVKK Aydınlatma</h1>
                <p class="zest-catalog-lead">
                  Kişisel verileriniz teklif talebinizi yanıtlamak amacıyla işlenir.
                  Bu sayfa checkbox yerine geçen aydınlatma metni kancasıdır (M13); tam hukuki metin içerik olarak güncellenir.
                </p>
              </header>
              <section class="zest-kvkk-body">
                <p>
                  Form üzerinden ilettiğiniz ad, telefon, e-posta ve ürün notları yalnızca teklif sürecinde
                  kullanılır; üçüncü taraflarla pazarlama amacıyla paylaşılmaz.
                </p>
                <p>
                  Detaylı saklama süreleri ve haklarınız (erişim, silme, itiraz) için site yöneticisine başvurabilirsiniz.
                </p>
                <p><a href="/teklif">← Teklif formuna dön</a></p>
              </section>
            </main>
            """;

        return await WrapThemeAsync(theme, content, documentTitle: "KVKK Aydınlatma", seo, cancellationToken)
            .ConfigureAwait(false);
    }

    private async Task<string> WrapThemeAsync(
        IZestTheme theme,
        string contentHtml,
        string documentTitle,
        ZestSeoMeta? seo,
        CancellationToken cancellationToken)
    {
        var assigned = await paneAssignments
            .RenderAssignedZonesAsync(theme, cancellationToken)
            .ConfigureAwait(false);
        var zones = DefaultThemeZoneContent.Build(
            theme,
            features: null,
            contentHtml: contentHtml,
            assignedZoneHtml: assigned,
            settings: settings);
        return themePageRenderer.Render(theme, zones, documentTitle: documentTitle, seo: seo, settings: settings);
    }

    public static string Encode(string value) => WebUtility.HtmlEncode(value);
}
