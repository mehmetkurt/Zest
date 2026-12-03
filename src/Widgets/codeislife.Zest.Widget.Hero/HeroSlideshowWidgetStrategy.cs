using System.Text.Json;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Widget.Hero;

/// <summary>
/// Full-bleed hero — <c>hero-slideshow</c> Public HTML; birincil CTA her zaman üretilir.
/// Markup şablon + tema override; opsiyonel bloklar boş token ( #if yok ).
/// </summary>
public sealed class HeroSlideshowWidgetStrategy : PackageTemplatedWidgetRenderingStrategyBase
{
    private const string DefaultCtaLabel = "Teklif Al";
    private const string DefaultCtaHref = "/teklif";

    public HeroSlideshowWidgetStrategy()
        : this(null)
    {
    }

    public HeroSlideshowWidgetStrategy(IWidgetMarkupTemplateResolver? templates)
        : base(templates)
    {
    }

    protected override IReadOnlyDictionary<string, string> BuildTokens(string? configJson)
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
            ? "          <div class=\"zest-widget-hero__media zest-widget-hero__media--empty\" aria-hidden=\"true\"></div>"
            : $"          <img class=\"zest-widget-hero__media\" src=\"{Encode(src)}\" alt=\"{Encode(alt)}\" width=\"1600\" height=\"900\" loading=\"eager\" fetchpriority=\"high\" decoding=\"async\" />";

        var eyebrowHtml = string.IsNullOrWhiteSpace(eyebrow)
            ? string.Empty
            : $"            <p class=\"zest-widget-hero__eyebrow\">{Encode(eyebrow)}</p>";

        var supportHtml = string.IsNullOrWhiteSpace(support)
            ? string.Empty
            : $"            <p class=\"zest-widget-hero__support\">{Encode(support)}</p>";

        var secondaryHtml = string.IsNullOrWhiteSpace(secondaryLabel)
            ? string.Empty
            : $"              <a class=\"zest-widget-hero__cta zest-widget-hero__cta--secondary\" href=\"{Encode(string.IsNullOrWhiteSpace(secondaryHref) ? "#" : secondaryHref)}\">{Encode(secondaryLabel)}</a>";

        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["media"] = media,
            ["eyebrowHtml"] = eyebrowHtml,
            ["headline"] = Encode(headline),
            ["supportHtml"] = supportHtml,
            ["ctaHref"] = Encode(ctaHref),
            ["ctaLabel"] = Encode(ctaLabel),
            ["secondaryHtml"] = secondaryHtml
        };
    }

    protected override string RenderFallbackHtml(
        IReadOnlyDictionary<string, string> tokens,
        string? configJson)
    {
        var media = tokens.GetValueOrDefault("media") ?? string.Empty;
        var eyebrowHtml = tokens.GetValueOrDefault("eyebrowHtml") ?? string.Empty;
        var headline = tokens.GetValueOrDefault("headline") ?? string.Empty;
        var supportHtml = tokens.GetValueOrDefault("supportHtml") ?? string.Empty;
        var ctaHref = tokens.GetValueOrDefault("ctaHref") ?? string.Empty;
        var ctaLabel = tokens.GetValueOrDefault("ctaLabel") ?? string.Empty;
        var secondaryHtml = tokens.GetValueOrDefault("secondaryHtml") ?? string.Empty;

        static string Line(string? value) =>
            string.IsNullOrEmpty(value) ? string.Empty : value + "\n";

        return
            $"""
                    <section class="zest-widget-hero" data-hero="full-bleed" aria-label="Hero">
            {Line(media)}          <div class="zest-widget-hero__overlay" aria-hidden="true"></div>
                      <div class="zest-widget-hero__content">
            {Line(eyebrowHtml)}            <h1 class="zest-widget-hero__headline">{headline}</h1>
            {Line(supportHtml)}            <div class="zest-widget-hero__actions">
                          <a class="zest-widget-hero__cta zest-widget-hero__cta--primary" href="{ctaHref}">{ctaLabel}</a>
            {Line(secondaryHtml)}            </div>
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
}
