using System.Text.Json;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Widget.ProjectGallery;

/// <summary>
/// Proje galerisi — item/media/lead şablonları + <c>zest.settings.json</c> defaults.
/// </summary>
public sealed class ProjectGalleryWidgetStrategy : PackageTemplatedWidgetRenderingStrategyBase
{
    public ProjectGalleryWidgetStrategy()
        : this(null, null)
    {
    }

    public ProjectGalleryWidgetStrategy(
        IWidgetMarkupTemplateResolver? templates,
        IZestSettings? settings = null)
        : base(templates, settings)
    {
    }

    protected override IReadOnlyDictionary<string, string> BuildTokens(string? configJson)
    {
        var heading = ConfigOrDefault(configJson, "heading", "Projelerimiz");
        var lead = ConfigOrDefault(configJson, "lead");
        var items = ReadItems(configJson);

        var leadHtml = string.IsNullOrWhiteSpace(lead)
            ? string.Empty
            : RenderPartial(
                WidgetType + ".lead",
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["lead"] = Encode(lead)
                });

        var itemTokens = new List<IReadOnlyDictionary<string, string>>(items.Count);
        for (var i = 0; i < items.Count; i++)
        {
            var item = items[i];
            var hasLink = !string.IsNullOrWhiteSpace(item.Href);
            var mediaTokens = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["src"] = Encode(item.ImageSrc),
                ["alt"] = Encode(string.IsNullOrWhiteSpace(item.ImageAlt) ? item.Title : item.ImageAlt)
            };
            var media = string.IsNullOrWhiteSpace(item.ImageSrc)
                ? RenderPartial(WidgetType + ".media-empty", mediaTokens)
                : RenderPartial(WidgetType + ".media", mediaTokens);

            var captionHtml = string.IsNullOrWhiteSpace(item.Caption)
                ? string.Empty
                : RenderPartial(
                    WidgetType + ".caption",
                    new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                    {
                        ["caption"] = Encode(item.Caption)
                    });

            var linkTokens = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["href"] = Encode(item.Href)
            };

            itemTokens.Add(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["index"] = i.ToString(System.Globalization.CultureInfo.InvariantCulture),
                ["title"] = Encode(item.Title),
                ["media"] = media,
                ["captionHtml"] = captionHtml,
                ["cardOpen"] = hasLink
                    ? RenderPartial(WidgetType + ".card-open-link", linkTokens)
                    : RenderPartial(WidgetType + ".card-open-div", linkTokens),
                ["cardClose"] = hasLink
                    ? RenderPartial(WidgetType + ".card-close-link", linkTokens)
                    : RenderPartial(WidgetType + ".card-close-div", linkTokens)
            });
        }

        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["heading"] = Encode(heading),
            ["leadHtml"] = leadHtml,
            ["itemsHtml"] = RenderItems(WidgetType + ".item", itemTokens)
        };
    }

    private IReadOnlyList<GalleryItem> ReadItems(string? configJson)
    {
        var fromConfig = TryParseItems(configJson);
        if (fromConfig.Count > 0)
            return fromConfig;

        var list = new List<GalleryItem>();
        foreach (var el in Settings.GetWidgetArray(WidgetType, "items"))
        {
            if (el.ValueKind != JsonValueKind.Object)
                continue;
            var title = WidgetConfigReader.GetObjectString(el, "title") ?? string.Empty;
            if (string.IsNullOrWhiteSpace(title))
                continue;
            list.Add(new GalleryItem(
                title,
                WidgetConfigReader.GetObjectString(el, "caption") ?? string.Empty,
                WidgetConfigReader.GetObjectString(el, "imageSrc") ?? string.Empty,
                WidgetConfigReader.GetObjectString(el, "imageAlt") ?? title,
                WidgetConfigReader.GetObjectString(el, "href") ?? string.Empty));
        }

        return list;
    }

    private static List<GalleryItem> TryParseItems(string? configJson)
    {
        var list = new List<GalleryItem>();
        if (string.IsNullOrWhiteSpace(configJson))
            return list;

        try
        {
            using var doc = JsonDocument.Parse(configJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return list;

            if (doc.RootElement.TryGetProperty("items", out var arr) &&
                arr.ValueKind == JsonValueKind.Array)
            {
                list.AddRange(ParseItemArray(arr));
                if (list.Count > 0)
                    return list;
            }

            if (doc.RootElement.TryGetProperty("itemsJson", out var jsonEl) &&
                jsonEl.ValueKind == JsonValueKind.String)
            {
                var raw = jsonEl.GetString();
                if (!string.IsNullOrWhiteSpace(raw))
                {
                    using var itemsDoc = JsonDocument.Parse(raw);
                    if (itemsDoc.RootElement.ValueKind == JsonValueKind.Array)
                        list.AddRange(ParseItemArray(itemsDoc.RootElement));
                }
            }
        }
        catch (JsonException)
        {
        }

        return list;
    }

    private static List<GalleryItem> ParseItemArray(JsonElement array)
    {
        var list = new List<GalleryItem>();
        foreach (var el in array.EnumerateArray())
        {
            if (el.ValueKind != JsonValueKind.Object)
                continue;

            var title = WidgetConfigReader.GetObjectString(el, "title") ?? string.Empty;
            if (string.IsNullOrWhiteSpace(title))
                continue;

            list.Add(new GalleryItem(
                title,
                WidgetConfigReader.GetObjectString(el, "caption") ?? string.Empty,
                WidgetConfigReader.GetObjectString(el, "imageSrc") ?? string.Empty,
                WidgetConfigReader.GetObjectString(el, "imageAlt") ?? title,
                WidgetConfigReader.GetObjectString(el, "href") ?? string.Empty));
        }

        return list;
    }

    private readonly record struct GalleryItem(
        string Title,
        string Caption,
        string ImageSrc,
        string ImageAlt,
        string Href);
}
