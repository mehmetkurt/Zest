using System.Text.Json;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Widget.Hero;

/// <summary>
/// Full-bleed hero — <c>hero-slideshow</c> Public HTML; birincil CTA her zaman üretilir.
/// </summary>
public sealed class HeroSlideshowWidgetStrategy : WidgetRenderingStrategyBase
{
    private const string DefaultCtaLabel = "Teklif Al";
    private const string DefaultCtaHref = "/teklif";

    public override string RenderHtml(string? configJson)
    {
        var eyebrow = ReadString(configJson, "eyebrow") ?? string.Empty;
        var headline = ReadString(configJson, "headline") ?? string.Empty;
        var support = ReadString(configJson, "support") ?? string.Empty;
        var src = ReadString(configJson, "src") ?? string.Empty;
        var alt = ReadString(configJson, "alt") ?? string.Empty;

        var ctaLabel = ReadString(configJson, "ctaPrimaryLabel");
        if (string.IsNullOrWhiteSpace(ctaLabel))
            ctaLabel = DefaultCtaLabel;
        var ctaHref = ReadString(configJson, "ctaPrimaryHref");
        if (string.IsNullOrWhiteSpace(ctaHref))
            ctaHref = DefaultCtaHref;

        var secondaryLabel = ReadString(configJson, "ctaSecondaryLabel") ?? string.Empty;
        var secondaryHref = ReadString(configJson, "ctaSecondaryHref") ?? string.Empty;

        var media = string.IsNullOrWhiteSpace(src)
            ? """
                      <div class="zest-widget-hero__media zest-widget-hero__media--empty" aria-hidden="true"></div>
            """
            : $"""
                      <img class="zest-widget-hero__media" src="{Encode(src)}" alt="{Encode(alt)}" width="1600" height="900" loading="eager" fetchpriority="high" decoding="async" />
            """;

        var eyebrowHtml = string.IsNullOrWhiteSpace(eyebrow)
            ? string.Empty
            : $"""
                      <p class="zest-widget-hero__eyebrow">{Encode(eyebrow)}</p>
            """;

        var supportHtml = string.IsNullOrWhiteSpace(support)
            ? string.Empty
            : $"""
                      <p class="zest-widget-hero__support">{Encode(support)}</p>
            """;

        var secondaryHtml = string.IsNullOrWhiteSpace(secondaryLabel)
            ? string.Empty
            : $"""
                        <a class="zest-widget-hero__cta zest-widget-hero__cta--secondary" href="{Encode(string.IsNullOrWhiteSpace(secondaryHref) ? "#" : secondaryHref)}">{Encode(secondaryLabel)}</a>
            """;

        return
            $"""
                    <section class="zest-widget-hero" data-hero="full-bleed" aria-label="Hero">
            {media}
                      <div class="zest-widget-hero__overlay" aria-hidden="true"></div>
                      <div class="zest-widget-hero__content">
            {eyebrowHtml}        <h1 class="zest-widget-hero__headline">{Encode(headline)}</h1>
            {supportHtml}        <div class="zest-widget-hero__actions">
                          <a class="zest-widget-hero__cta zest-widget-hero__cta--primary" href="{Encode(ctaHref)}">{Encode(ctaLabel)}</a>
            {secondaryHtml}        </div>
                      </div>
                    </section>

            """;
    }

    private static string? ReadString(string? configJson, string propertyName)
    {
        if (string.IsNullOrWhiteSpace(configJson))
            return null;

        try
        {
            using var doc = JsonDocument.Parse(configJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return null;
            if (!doc.RootElement.TryGetProperty(propertyName, out var prop))
                return null;
            return prop.ValueKind == JsonValueKind.String ? prop.GetString() : prop.GetRawText();
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static string Encode(string value) =>
        value
            .Replace("&", "&amp;", StringComparison.Ordinal)
            .Replace("<", "&lt;", StringComparison.Ordinal)
            .Replace(">", "&gt;", StringComparison.Ordinal)
            .Replace("\"", "&quot;", StringComparison.Ordinal)
            .Replace("'", "&#39;", StringComparison.Ordinal);
}
