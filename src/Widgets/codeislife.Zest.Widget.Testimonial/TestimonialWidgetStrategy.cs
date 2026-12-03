using System.Text.Json;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Widget.Testimonial;

/// <summary>
/// Referans alıntı — quote/name/role; <c>zest.settings.json</c> defaults; sahte yıldız yok.
/// </summary>
public sealed class TestimonialWidgetStrategy : PackageTemplatedWidgetRenderingStrategyBase
{
    public TestimonialWidgetStrategy()
        : this(null, null)
    {
    }

    public TestimonialWidgetStrategy(
        IWidgetMarkupTemplateResolver? templates,
        IZestSettings? settings = null)
        : base(templates, settings)
    {
    }

    protected override IReadOnlyDictionary<string, string> BuildTokens(string? configJson)
    {
        var heading = ConfigOrDefault(configJson, "heading", "Müşteri görüşleri");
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
            var roleHtml = string.IsNullOrWhiteSpace(item.Role)
                ? string.Empty
                : " <span class=\"zest-widget-testimonial__role\">" + Encode(item.Role) + "</span>";

            itemTokens.Add(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["index"] = i.ToString(System.Globalization.CultureInfo.InvariantCulture),
                ["quote"] = Encode(item.Quote),
                ["name"] = Encode(item.Name),
                ["roleHtml"] = roleHtml
            });
        }

        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["heading"] = Encode(heading),
            ["leadHtml"] = leadHtml,
            ["itemsHtml"] = RenderItems(WidgetType + ".item", itemTokens)
        };
    }

    private IReadOnlyList<TestimonialItem> ReadItems(string? configJson)
    {
        var fromConfig = TryParseItems(configJson);
        if (fromConfig.Count > 0)
            return fromConfig;

        var list = new List<TestimonialItem>();
        foreach (var el in Settings.GetWidgetArray(WidgetType, "items"))
        {
            if (el.ValueKind != JsonValueKind.Object)
                continue;
            var quote = WidgetConfigReader.GetObjectString(el, "quote") ?? string.Empty;
            if (string.IsNullOrWhiteSpace(quote))
                continue;
            var name = WidgetConfigReader.GetObjectString(el, "name") ?? string.Empty;
            var role = WidgetConfigReader.GetObjectString(el, "role") ?? string.Empty;
            list.Add(new TestimonialItem(
                quote,
                string.IsNullOrWhiteSpace(name) ? "—" : name,
                role));
        }

        return list;
    }

    private static List<TestimonialItem> TryParseItems(string? configJson)
    {
        var list = new List<TestimonialItem>();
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

    private static List<TestimonialItem> ParseItemArray(JsonElement array)
    {
        var list = new List<TestimonialItem>();
        foreach (var el in array.EnumerateArray())
        {
            if (el.ValueKind != JsonValueKind.Object)
                continue;

            var quote = WidgetConfigReader.GetObjectString(el, "quote") ?? string.Empty;
            if (string.IsNullOrWhiteSpace(quote))
                continue;

            var name = WidgetConfigReader.GetObjectString(el, "name") ?? string.Empty;
            var role = WidgetConfigReader.GetObjectString(el, "role") ?? string.Empty;
            list.Add(new TestimonialItem(
                quote,
                string.IsNullOrWhiteSpace(name) ? "—" : name,
                role));
        }

        return list;
    }

    private readonly record struct TestimonialItem(string Quote, string Name, string Role);
}
