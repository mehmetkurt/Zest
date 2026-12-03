using System.Text.Json;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Widget.SpecList;

/// <summary>
/// Özellik listesi — <c>spec-list</c> Public HTML (label/value).
/// Ürün detay canvas omurgası; sepet yok.
/// </summary>
public sealed class SpecListWidgetStrategy : PackageTemplatedWidgetRenderingStrategyBase
{
    public SpecListWidgetStrategy()
        : this(null, null)
    {
    }

    public SpecListWidgetStrategy(
        IWidgetMarkupTemplateResolver? templates,
        IZestSettings? settings = null)
        : base(templates, settings)
    {
    }

    protected override IReadOnlyDictionary<string, string> BuildTokens(string? configJson)
    {
        var heading = ConfigOrDefault(configJson, "heading", "Teknik özellikler");
        var lead = ConfigOrDefault(configJson, "lead");
        var specs = ReadSpecs(configJson);

        var leadHtml = string.IsNullOrWhiteSpace(lead)
            ? string.Empty
            : RenderPartial(
                WidgetType + ".lead",
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["lead"] = Encode(lead)
                });

        var itemTokens = new List<IReadOnlyDictionary<string, string>>(specs.Count);
        for (var i = 0; i < specs.Count; i++)
        {
            var spec = specs[i];
            itemTokens.Add(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["index"] = i.ToString(System.Globalization.CultureInfo.InvariantCulture),
                ["label"] = Encode(spec.Label),
                ["value"] = Encode(spec.Value)
            });
        }

        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["heading"] = Encode(heading),
            ["leadHtml"] = leadHtml,
            ["itemsHtml"] = RenderItems(WidgetType + ".item", itemTokens)
        };
    }

    private IReadOnlyList<SpecItem> ReadSpecs(string? configJson)
    {
        var fromConfig = TryParseSpecs(configJson);
        if (fromConfig.Count > 0)
            return fromConfig;

        var list = new List<SpecItem>();
        foreach (var el in Settings.GetWidgetArray(WidgetType, "specs"))
        {
            if (el.ValueKind != JsonValueKind.Object)
                continue;
            var item = ParseSpecObject(el);
            if (item is not null)
                list.Add(item.Value);
        }

        return list;
    }

    private static List<SpecItem> TryParseSpecs(string? configJson)
    {
        var list = new List<SpecItem>();
        if (string.IsNullOrWhiteSpace(configJson))
            return list;

        try
        {
            using var doc = JsonDocument.Parse(configJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return list;

            if (doc.RootElement.TryGetProperty("specs", out var specsEl) &&
                specsEl.ValueKind == JsonValueKind.Array)
            {
                list.AddRange(ParseSpecArray(specsEl));
                if (list.Count > 0)
                    return list;
            }

            if (doc.RootElement.TryGetProperty("specsJson", out var jsonEl) &&
                jsonEl.ValueKind == JsonValueKind.String)
            {
                var raw = jsonEl.GetString();
                if (!string.IsNullOrWhiteSpace(raw))
                {
                    using var specsDoc = JsonDocument.Parse(raw);
                    if (specsDoc.RootElement.ValueKind == JsonValueKind.Array)
                        list.AddRange(ParseSpecArray(specsDoc.RootElement));
                }
            }
        }
        catch (JsonException)
        {
            // güvenli fallback → settings
        }

        return list;
    }

    private static List<SpecItem> ParseSpecArray(JsonElement array)
    {
        var list = new List<SpecItem>();
        foreach (var el in array.EnumerateArray())
        {
            if (el.ValueKind != JsonValueKind.Object)
                continue;
            var item = ParseSpecObject(el);
            if (item is not null)
                list.Add(item.Value);
        }

        return list;
    }

    private static SpecItem? ParseSpecObject(JsonElement el)
    {
        var label = WidgetConfigReader.GetObjectString(el, "label") ?? string.Empty;
        var value = WidgetConfigReader.GetObjectString(el, "value") ?? string.Empty;
        if (string.IsNullOrWhiteSpace(label) || string.IsNullOrWhiteSpace(value))
            return null;
        return new SpecItem(label, value);
    }

    private readonly record struct SpecItem(string Label, string Value);
}
