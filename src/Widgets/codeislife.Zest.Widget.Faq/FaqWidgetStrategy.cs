using System.Text.Json;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Widget.Faq;

/// <summary>
/// SSS — item/lead şablonları + <c>zest.settings.json</c> defaults.
/// </summary>
public sealed class FaqWidgetStrategy : PackageTemplatedWidgetRenderingStrategyBase
{
    public FaqWidgetStrategy()
        : this(null, null)
    {
    }

    public FaqWidgetStrategy(
        IWidgetMarkupTemplateResolver? templates,
        IZestSettings? settings = null)
        : base(templates, settings)
    {
    }

    protected override IReadOnlyDictionary<string, string> BuildTokens(string? configJson)
    {
        var heading = ConfigOrDefault(configJson, "heading", "Sıkça sorulan sorular");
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
            itemTokens.Add(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["index"] = i.ToString(System.Globalization.CultureInfo.InvariantCulture),
                ["openAttr"] = i == 0 ? " open" : string.Empty,
                ["question"] = Encode(item.Question),
                ["answer"] = Encode(item.Answer)
            });
        }

        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["heading"] = Encode(heading),
            ["leadHtml"] = leadHtml,
            ["itemsHtml"] = RenderItems(WidgetType + ".item", itemTokens)
        };
    }

    private IReadOnlyList<FaqItem> ReadItems(string? configJson)
    {
        var fromConfig = TryParseItems(configJson);
        if (fromConfig.Count > 0)
            return fromConfig;

        var list = new List<FaqItem>();
        foreach (var el in Settings.GetWidgetArray(WidgetType, "items"))
        {
            if (el.ValueKind != JsonValueKind.Object)
                continue;
            var question = WidgetConfigReader.GetObjectString(el, "question") ?? string.Empty;
            if (string.IsNullOrWhiteSpace(question))
                continue;
            var answer = WidgetConfigReader.GetObjectString(el, "answer") ?? string.Empty;
            list.Add(new FaqItem(question, string.IsNullOrWhiteSpace(answer) ? "—" : answer));
        }

        return list;
    }

    private static List<FaqItem> TryParseItems(string? configJson)
    {
        var list = new List<FaqItem>();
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

    private static List<FaqItem> ParseItemArray(JsonElement array)
    {
        var list = new List<FaqItem>();
        foreach (var el in array.EnumerateArray())
        {
            if (el.ValueKind != JsonValueKind.Object)
                continue;

            var question = WidgetConfigReader.GetObjectString(el, "question") ?? string.Empty;
            var answer = WidgetConfigReader.GetObjectString(el, "answer") ?? string.Empty;
            if (string.IsNullOrWhiteSpace(question))
                continue;

            list.Add(new FaqItem(question, string.IsNullOrWhiteSpace(answer) ? "—" : answer));
        }

        return list;
    }

    private readonly record struct FaqItem(string Question, string Answer);
}
