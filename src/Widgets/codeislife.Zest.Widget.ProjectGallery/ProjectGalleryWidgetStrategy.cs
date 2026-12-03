using System.Globalization;
using System.Text.Json;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Widget.ProjectGallery;

/// <summary>
/// Proje galerisi — seçili kartlar veya <c>queryMode</c> ile canlı <c>project</c> CT;
/// galeri JSON / kapak alanı; href → <c>/projeler/{slug}</c>; sahte yıldız yok.
/// </summary>
public sealed class ProjectGalleryWidgetStrategy : PackageTemplatedWidgetRenderingStrategyBase
{
    private readonly ICatalogStore? _catalog;

    public ProjectGalleryWidgetStrategy()
        : this(null, null, null)
    {
    }

    public ProjectGalleryWidgetStrategy(
        IWidgetMarkupTemplateResolver? templates,
        IZestSettings? settings = null,
        ICatalogStore? catalog = null)
        : base(templates, settings)
    {
        _catalog = catalog;
    }

    protected override IReadOnlyDictionary<string, string> BuildTokens(string? configJson)
    {
        var heading = ConfigOrDefault(configJson, "heading", "Projeler");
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
                ["index"] = i.ToString(CultureInfo.InvariantCulture),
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
        if (IsQueryMode(configJson) && _catalog is not null)
        {
            try
            {
                var projects = _catalog
                    .ListAsync(ZestCatalogAliases.Project, publishedOnly: true)
                    .GetAwaiter()
                    .GetResult();
                var limit = ReadLimit(configJson);
                var ordered = projects
                    .OrderBy(p =>
                    {
                        p.Values.TryGetValue(ZestCatalogFieldKeys.SortOrder, out var raw);
                        return int.TryParse(raw, out var n) ? n : int.MaxValue;
                    })
                    .ThenBy(p => p.Title, StringComparer.OrdinalIgnoreCase)
                    .Take(limit > 0 ? limit : 6)
                    .Select(ToGalleryItem)
                    .ToList();
                return ordered;
            }
            catch
            {
                // Widget render exception fırlatmaz
            }
        }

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

    private static GalleryItem ToGalleryItem(CatalogEntryDocument project)
    {
        project.Values.TryGetValue(ZestCatalogFieldKeys.Summary, out var summary);
        project.Values.TryGetValue(ZestCatalogFieldKeys.Image, out var image);
        var gallery = ProjectGalleryJson.Parse(
            project.Values.TryGetValue(ZestCatalogFieldKeys.GalleryJson, out var raw) ? raw : null);
        var first = gallery.Count > 0 ? gallery[0] : default;
        var imageSrc = !string.IsNullOrWhiteSpace(image)
            ? image!
            : first.ImageSrc ?? string.Empty;
        var imageAlt = !string.IsNullOrWhiteSpace(first.ImageAlt)
            ? first.ImageAlt
            : project.Title;
        return new GalleryItem(
            project.Title,
            summary ?? first.Caption ?? string.Empty,
            imageSrc,
            imageAlt,
            "/projeler/" + project.Slug);
    }

    private static bool IsQueryMode(string? configJson)
    {
        if (string.IsNullOrWhiteSpace(configJson))
            return false;
        try
        {
            using var doc = JsonDocument.Parse(configJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return false;
            var raw = WidgetConfigReader.GetObjectString(doc.RootElement, "queryMode")
                      ?? WidgetConfigReader.GetObjectString(doc.RootElement, "query-mode");
            return !string.IsNullOrWhiteSpace(raw)
                   && (raw.Equals("true", StringComparison.OrdinalIgnoreCase)
                       || raw.Equals("1", StringComparison.Ordinal)
                       || raw.Equals("yes", StringComparison.OrdinalIgnoreCase)
                       || raw.Equals("on", StringComparison.OrdinalIgnoreCase));
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private static int ReadLimit(string? configJson)
    {
        if (string.IsNullOrWhiteSpace(configJson))
            return 6;
        try
        {
            using var doc = JsonDocument.Parse(configJson);
            var raw = WidgetConfigReader.GetObjectString(doc.RootElement, "limit") ?? "6";
            return int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var n) && n > 0
                ? n
                : 6;
        }
        catch (JsonException)
        {
            return 6;
        }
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
