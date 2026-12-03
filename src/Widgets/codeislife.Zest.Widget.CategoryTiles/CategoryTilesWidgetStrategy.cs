using System.Text;
using System.Text.Json;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Widget.CategoryTiles;

/// <summary>
/// Kategori mozaiği — <c>category-tiles</c> Public HTML (Büyükbaş/Küçükbaş varsayılan).
/// Liste tekrarları encode-safe <c>itemsHtml</c> fragment (#each yok).
/// </summary>
public sealed class CategoryTilesWidgetStrategy : PackageTemplatedWidgetRenderingStrategyBase
{
    private static readonly Tile[] DefaultTiles =
    [
        new("Büyükbaş", "/urunler/buyukbas", "", "Büyükbaş ekipman"),
        new("Küçükbaş", "/urunler/kucukbas", "", "Küçükbaş ekipman")
    ];

    public CategoryTilesWidgetStrategy()
        : this(null)
    {
    }

    public CategoryTilesWidgetStrategy(IWidgetMarkupTemplateResolver? templates)
        : base(templates)
    {
    }

    protected override IReadOnlyDictionary<string, string> BuildTokens(string? configJson)
    {
        var heading = ReadString(configJson, "heading") ?? "Kategoriler";
        var tiles = ReadTiles(configJson);
        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["heading"] = Encode(heading),
            ["itemsHtml"] = BuildItemsHtml(tiles)
        };
    }

    protected override string RenderFallbackHtml(
        IReadOnlyDictionary<string, string> tokens,
        string? configJson)
    {
        var heading = tokens.GetValueOrDefault("heading") ?? string.Empty;
        var itemsHtml = tokens.GetValueOrDefault("itemsHtml") ?? string.Empty;
        return
            $"""
                    <section class="zest-widget-category-tiles" aria-label="Kategoriler">
                      <h2 class="zest-widget-category-tiles__heading">{heading}</h2>
                      <ul class="zest-widget-category-tiles__grid">
            {itemsHtml}          </ul>
                    </section>

            """;
    }

    private static string BuildItemsHtml(IReadOnlyList<Tile> tiles)
    {
        var sb = new StringBuilder();
        for (var i = 0; i < tiles.Count; i++)
        {
            var tile = tiles[i];
            var href = string.IsNullOrWhiteSpace(tile.Href) ? "#" : tile.Href;
            var media = string.IsNullOrWhiteSpace(tile.ImageSrc)
                ? """
                                    <span class="zest-widget-category-tiles__media zest-widget-category-tiles__media--empty" aria-hidden="true"></span>
                    """
                : $"""
                                    <img class="zest-widget-category-tiles__media" src="{Encode(tile.ImageSrc)}" alt="{Encode(tile.ImageAlt)}" width="800" height="600" loading="lazy" decoding="async" />
                    """;

            sb.AppendLine(
                $"""
                                  <li class="zest-widget-category-tiles__item" style="--zest-tile-i: {i}">
                                    <a class="zest-widget-category-tiles__link" href="{Encode(href)}">
                {media}                  <span class="zest-widget-category-tiles__title">{Encode(tile.Title)}</span>
                                    </a>
                                  </li>
                """);
        }

        return sb.ToString().TrimEnd('\r', '\n');
    }

    private static IReadOnlyList<Tile> ReadTiles(string? configJson)
    {
        if (string.IsNullOrWhiteSpace(configJson))
            return DefaultTiles;

        try
        {
            using var doc = JsonDocument.Parse(configJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return DefaultTiles;

            if (doc.RootElement.TryGetProperty("tiles", out var tilesEl) &&
                tilesEl.ValueKind == JsonValueKind.Array)
            {
                var fromArray = ParseTileArray(tilesEl);
                if (fromArray.Count > 0)
                    return fromArray;
            }

            if (doc.RootElement.TryGetProperty("tilesJson", out var jsonEl) &&
                jsonEl.ValueKind == JsonValueKind.String)
            {
                var raw = jsonEl.GetString();
                if (!string.IsNullOrWhiteSpace(raw))
                {
                    using var tilesDoc = JsonDocument.Parse(raw);
                    if (tilesDoc.RootElement.ValueKind == JsonValueKind.Array)
                    {
                        var fromJson = ParseTileArray(tilesDoc.RootElement);
                        if (fromJson.Count > 0)
                            return fromJson;
                    }
                }
            }
        }
        catch (JsonException)
        {
            // güvenli fallback
        }

        return DefaultTiles;
    }

    private static List<Tile> ParseTileArray(JsonElement array)
    {
        var list = new List<Tile>();
        foreach (var el in array.EnumerateArray())
        {
            if (el.ValueKind != JsonValueKind.Object)
                continue;

            var title = GetObjectString(el, "title") ?? string.Empty;
            if (string.IsNullOrWhiteSpace(title))
                continue;

            list.Add(new Tile(
                title,
                GetObjectString(el, "href") ?? "#",
                GetObjectString(el, "imageSrc") ?? string.Empty,
                GetObjectString(el, "imageAlt") ?? title));
        }

        return list;
    }

    private static string? GetObjectString(JsonElement obj, string name)
    {
        if (!obj.TryGetProperty(name, out var prop))
            return null;
        return prop.ValueKind == JsonValueKind.String ? prop.GetString() : prop.GetRawText();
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

    private readonly record struct Tile(string Title, string Href, string ImageSrc, string ImageAlt);
}
