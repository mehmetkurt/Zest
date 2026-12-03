using System.Text;
using System.Text.Json;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Widget.ProjectGallery;

/// <summary>
/// Proje galerisi — <c>project-gallery</c> Public HTML.
/// Gerçek kurulum foto yuvaları; sahte yıldız / rating yok.
/// Liste tekrarları encode-safe <c>itemsHtml</c> fragment (#each yok).
/// </summary>
public sealed class ProjectGalleryWidgetStrategy : PackageTemplatedWidgetRenderingStrategyBase
{
    private static readonly GalleryItem[] DefaultItems =
    [
        new("Büyükbaş yemlik kurulumu", "Yerinde montaj", "", "Büyükbaş yemlik kurulumu", ""),
        new("Küçükbaş suluk hattı", "Özel ölçü imalat", "", "Küçükbaş suluk hattı", ""),
        new("Ahır ekipman seti", "Türkiye geneli sevkiyat", "", "Ahır ekipman seti", "")
    ];

    public ProjectGalleryWidgetStrategy()
        : this(null)
    {
    }

    public ProjectGalleryWidgetStrategy(IWidgetMarkupTemplateResolver? templates)
        : base(templates)
    {
    }

    protected override IReadOnlyDictionary<string, string> BuildTokens(string? configJson)
    {
        var heading = ReadString(configJson, "heading") ?? "Projelerimiz";
        var lead = ReadString(configJson, "lead") ??
                   "Müşteri ahırında yerinde montaj ve kurulum örnekleri.";
        var items = ReadItems(configJson);

        var leadHtml = string.IsNullOrWhiteSpace(lead)
            ? string.Empty
            : $"                        <p class=\"zest-widget-project-gallery__lead\">{Encode(lead)}</p>";

        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["heading"] = Encode(heading),
            ["leadHtml"] = leadHtml,
            ["itemsHtml"] = BuildItemsHtml(items)
        };
    }

    protected override string RenderFallbackHtml(
        IReadOnlyDictionary<string, string> tokens,
        string? configJson)
    {
        var heading = tokens.GetValueOrDefault("heading") ?? string.Empty;
        var leadHtml = tokens.GetValueOrDefault("leadHtml") ?? string.Empty;
        var itemsHtml = tokens.GetValueOrDefault("itemsHtml") ?? string.Empty;
        return
            $"""
                    <section class="zest-widget-project-gallery" data-project-gallery="true" aria-label="Proje galerisi">
                      <header class="zest-widget-project-gallery__header">
                        <h2 class="zest-widget-project-gallery__heading">{heading}</h2>
            {leadHtml}
                      </header>
                      <ul class="zest-widget-project-gallery__grid">
            {itemsHtml}          </ul>
                    </section>

            """;
    }

    private static string BuildItemsHtml(IReadOnlyList<GalleryItem> items)
    {
        var sb = new StringBuilder();
        for (var i = 0; i < items.Count; i++)
        {
            var item = items[i];
            sb.Append("                                  <li class=\"zest-widget-project-gallery__item\" style=\"--zest-gallery-i: ");
            sb.Append(i);
            sb.AppendLine("\">");

            if (!string.IsNullOrWhiteSpace(item.Href))
            {
                sb.Append("                                    <a class=\"zest-widget-project-gallery__card\" href=\"");
                sb.Append(Encode(item.Href));
                sb.AppendLine("\">");
            }
            else
            {
                sb.AppendLine("                                    <div class=\"zest-widget-project-gallery__card\">");
            }

            if (string.IsNullOrWhiteSpace(item.ImageSrc))
            {
                sb.AppendLine(
                    "                                      <span class=\"zest-widget-project-gallery__media zest-widget-project-gallery__media--empty\" aria-hidden=\"true\"></span>");
            }
            else
            {
                sb.Append("                                      <img class=\"zest-widget-project-gallery__media\" src=\"");
                sb.Append(Encode(item.ImageSrc));
                sb.Append("\" alt=\"");
                sb.Append(Encode(item.ImageAlt));
                sb.AppendLine("\" width=\"800\" height=\"600\" loading=\"lazy\" decoding=\"async\" />");
            }

            sb.AppendLine("                                      <span class=\"zest-widget-project-gallery__body\">");
            sb.Append("                                        <span class=\"zest-widget-project-gallery__title\">");
            sb.Append(Encode(item.Title));
            sb.AppendLine("</span>");
            if (!string.IsNullOrWhiteSpace(item.Caption))
            {
                sb.Append("                                        <span class=\"zest-widget-project-gallery__caption\">");
                sb.Append(Encode(item.Caption));
                sb.AppendLine("</span>");
            }

            sb.AppendLine("                                      </span>");

            if (!string.IsNullOrWhiteSpace(item.Href))
                sb.AppendLine("                                    </a>");
            else
                sb.AppendLine("                                    </div>");

            sb.AppendLine("                                  </li>");
        }

        return sb.ToString().TrimEnd('\r', '\n');
    }

    private static IReadOnlyList<GalleryItem> ReadItems(string? configJson)
    {
        if (string.IsNullOrWhiteSpace(configJson))
            return DefaultItems;

        try
        {
            using var doc = JsonDocument.Parse(configJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return DefaultItems;

            if (doc.RootElement.TryGetProperty("items", out var arr) &&
                arr.ValueKind == JsonValueKind.Array)
            {
                var fromArray = ParseItemArray(arr);
                if (fromArray.Count > 0)
                    return fromArray;
            }

            if (doc.RootElement.TryGetProperty("itemsJson", out var jsonEl) &&
                jsonEl.ValueKind == JsonValueKind.String)
            {
                var raw = jsonEl.GetString();
                if (!string.IsNullOrWhiteSpace(raw))
                {
                    using var itemsDoc = JsonDocument.Parse(raw);
                    if (itemsDoc.RootElement.ValueKind == JsonValueKind.Array)
                    {
                        var fromJson = ParseItemArray(itemsDoc.RootElement);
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

        return DefaultItems;
    }

    private static List<GalleryItem> ParseItemArray(JsonElement array)
    {
        var list = new List<GalleryItem>();
        foreach (var el in array.EnumerateArray())
        {
            if (el.ValueKind != JsonValueKind.Object)
                continue;

            var title = GetObjectString(el, "title") ?? string.Empty;
            if (string.IsNullOrWhiteSpace(title))
                continue;

            list.Add(new GalleryItem(
                title,
                GetObjectString(el, "caption") ?? string.Empty,
                GetObjectString(el, "imageSrc") ?? string.Empty,
                GetObjectString(el, "imageAlt") ?? title,
                GetObjectString(el, "href") ?? string.Empty));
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

    private readonly record struct GalleryItem(
        string Title,
        string Caption,
        string ImageSrc,
        string ImageAlt,
        string Href);
}
