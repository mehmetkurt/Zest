using System.Text.Json;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Widget.CategoryTiles;

/// <summary>
/// Kategori mozaiği — <c>category-tiles</c> Public HTML.
/// Item/media şablonları + <c>zest.settings.json</c> defaults.
/// </summary>
public sealed class CategoryTilesWidgetStrategy : PackageTemplatedWidgetRenderingStrategyBase
{
    public CategoryTilesWidgetStrategy()
        : this(null, null)
    {
    }

    public CategoryTilesWidgetStrategy(
        IWidgetMarkupTemplateResolver? templates,
        IZestSettings? settings = null)
        : base(templates, settings)
    {
    }

    protected override IReadOnlyDictionary<string, string> BuildTokens(string? configJson)
    {
        var heading = ConfigOrDefault(configJson, "heading", "Kategoriler");
        var tiles = ReadTiles(configJson);
        var itemTokens = new List<IReadOnlyDictionary<string, string>>(tiles.Count);

        for (var i = 0; i < tiles.Count; i++)
        {
            var tile = tiles[i];
            var href = string.IsNullOrWhiteSpace(tile.Href) ? "#" : tile.Href;
            var mediaTokens = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["src"] = Encode(tile.ImageSrc),
                ["alt"] = Encode(string.IsNullOrWhiteSpace(tile.ImageAlt) ? tile.Title : tile.ImageAlt)
            };
            var media = string.IsNullOrWhiteSpace(tile.ImageSrc)
                ? RenderPartial(WidgetType + ".media-empty", mediaTokens)
                : RenderPartial(WidgetType + ".media", mediaTokens);

            itemTokens.Add(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["index"] = i.ToString(System.Globalization.CultureInfo.InvariantCulture),
                ["href"] = Encode(href),
                ["title"] = Encode(tile.Title),
                ["media"] = media
            });
        }

        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["heading"] = Encode(heading),
            ["itemsHtml"] = RenderItems(WidgetType + ".item", itemTokens)
        };
    }

    private IReadOnlyList<Tile> ReadTiles(string? configJson)
    {
        var fromConfig = TryParseTiles(configJson);
        if (fromConfig.Count > 0)
            return fromConfig;

        var fromSettings = Settings.GetWidgetArray(WidgetType, "tiles");
        var list = new List<Tile>();
        foreach (var el in fromSettings)
        {
            if (el.ValueKind != JsonValueKind.Object)
                continue;
            var title = WidgetConfigReader.GetObjectString(el, "title") ?? string.Empty;
            if (string.IsNullOrWhiteSpace(title))
                continue;
            list.Add(new Tile(
                title,
                WidgetConfigReader.GetObjectString(el, "href") ?? "#",
                WidgetConfigReader.GetObjectString(el, "imageSrc") ?? string.Empty,
                WidgetConfigReader.GetObjectString(el, "imageAlt") ?? title));
        }

        return list;
    }

    private static List<Tile> TryParseTiles(string? configJson)
    {
        var list = new List<Tile>();
        if (string.IsNullOrWhiteSpace(configJson))
            return list;

        try
        {
            using var doc = JsonDocument.Parse(configJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return list;

            if (doc.RootElement.TryGetProperty("tiles", out var tilesEl) &&
                tilesEl.ValueKind == JsonValueKind.Array)
            {
                list.AddRange(ParseTileArray(tilesEl));
                if (list.Count > 0)
                    return list;
            }

            if (doc.RootElement.TryGetProperty("tilesJson", out var jsonEl) &&
                jsonEl.ValueKind == JsonValueKind.String)
            {
                var raw = jsonEl.GetString();
                if (!string.IsNullOrWhiteSpace(raw))
                {
                    using var tilesDoc = JsonDocument.Parse(raw);
                    if (tilesDoc.RootElement.ValueKind == JsonValueKind.Array)
                        list.AddRange(ParseTileArray(tilesDoc.RootElement));
                }
            }
        }
        catch (JsonException)
        {
            // güvenli fallback → settings
        }

        return list;
    }

    private static List<Tile> ParseTileArray(JsonElement array)
    {
        var list = new List<Tile>();
        foreach (var el in array.EnumerateArray())
        {
            if (el.ValueKind != JsonValueKind.Object)
                continue;

            var title = WidgetConfigReader.GetObjectString(el, "title") ?? string.Empty;
            if (string.IsNullOrWhiteSpace(title))
                continue;

            list.Add(new Tile(
                title,
                WidgetConfigReader.GetObjectString(el, "href") ?? "#",
                WidgetConfigReader.GetObjectString(el, "imageSrc") ?? string.Empty,
                WidgetConfigReader.GetObjectString(el, "imageAlt") ?? title));
        }

        return list;
    }

    private readonly record struct Tile(string Title, string Href, string ImageSrc, string ImageAlt);
}
