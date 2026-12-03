using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Widget.Hero;

/// <summary>
/// Full-bleed hero — <c>hero-slideshow</c> Public HTML; birincil CTA her zaman üretilir.
/// Partial şablonlar + <c>zest.settings.json</c> CTA defaults.
/// </summary>
public sealed class HeroSlideshowWidgetStrategy : PackageTemplatedWidgetRenderingStrategyBase
{
    public HeroSlideshowWidgetStrategy()
        : this(null, null)
    {
    }

    public HeroSlideshowWidgetStrategy(
        IWidgetMarkupTemplateResolver? templates,
        IZestSettings? settings = null)
        : base(templates, settings)
    {
    }

    protected override IReadOnlyDictionary<string, string> BuildTokens(string? configJson)
    {
        var eyebrow = ConfigOrDefault(configJson, "eyebrow");
        var headline = ConfigOrDefault(configJson, "headline");
        var support = ConfigOrDefault(configJson, "support");
        var src = ConfigOrDefault(configJson, "src");
        var alt = ConfigOrDefault(configJson, "alt");
        var ctaLabel = ConfigOrDefault(configJson, "ctaPrimaryLabel", "Teklif Al");
        var ctaHref = ConfigOrDefault(configJson, "ctaPrimaryHref", "/teklif");
        var secondaryLabel = ConfigOrDefault(configJson, "ctaSecondaryLabel");
        var secondaryHref = ConfigOrDefault(configJson, "ctaSecondaryHref");

        var mediaTokens = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["src"] = Encode(src),
            ["alt"] = Encode(alt)
        };
        var media = string.IsNullOrWhiteSpace(src)
            ? RenderPartial(WidgetType + ".media-empty", mediaTokens)
            : RenderPartial(WidgetType + ".media", mediaTokens);

        var eyebrowHtml = string.IsNullOrWhiteSpace(eyebrow)
            ? string.Empty
            : RenderPartial(
                WidgetType + ".eyebrow",
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["eyebrow"] = Encode(eyebrow)
                });

        var supportHtml = string.IsNullOrWhiteSpace(support)
            ? string.Empty
            : RenderPartial(
                WidgetType + ".support",
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["support"] = Encode(support)
                });

        var secondaryHtml = string.IsNullOrWhiteSpace(secondaryLabel)
            ? string.Empty
            : RenderPartial(
                WidgetType + ".cta-secondary",
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["href"] = Encode(string.IsNullOrWhiteSpace(secondaryHref) ? "#" : secondaryHref),
                    ["label"] = Encode(secondaryLabel)
                });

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
}
