using System.Text.Json;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Widget.TrustCounters;

/// <summary>
/// Güven sayaçları — <c>trust-counters</c>; item/lead şablonları + settings defaults.
/// </summary>
public sealed class TrustCountersWidgetStrategy : PackageTemplatedWidgetRenderingStrategyBase
{
    public TrustCountersWidgetStrategy()
        : this(null, null)
    {
    }

    public TrustCountersWidgetStrategy(
        IWidgetMarkupTemplateResolver? templates,
        IZestSettings? settings = null)
        : base(templates, settings)
    {
    }

    protected override IReadOnlyDictionary<string, string> BuildTokens(string? configJson)
    {
        var heading = ConfigOrDefault(configJson, "heading", "Neden biz?");
        var lead = ConfigOrDefault(configJson, "lead");
        var counters = ReadCounters(configJson);

        var leadHtml = string.IsNullOrWhiteSpace(lead)
            ? string.Empty
            : RenderPartial(
                WidgetType + ".lead",
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["lead"] = Encode(lead)
                });

        var itemTokens = new List<IReadOnlyDictionary<string, string>>(counters.Count);
        for (var i = 0; i < counters.Count; i++)
        {
            var c = counters[i];
            var hintHtml = string.IsNullOrWhiteSpace(c.Hint)
                ? string.Empty
                : RenderPartial(
                    WidgetType + ".hint",
                    new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                    {
                        ["hint"] = Encode(c.Hint)
                    });

            itemTokens.Add(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["index"] = i.ToString(System.Globalization.CultureInfo.InvariantCulture),
                ["value"] = Encode(c.Value),
                ["label"] = Encode(c.Label),
                ["hintHtml"] = hintHtml
            });
        }

        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["heading"] = Encode(heading),
            ["leadHtml"] = leadHtml,
            ["itemsHtml"] = RenderItems(WidgetType + ".item", itemTokens)
        };
    }

    private IReadOnlyList<Counter> ReadCounters(string? configJson)
    {
        var fromConfig = TryParseCounters(configJson);
        if (fromConfig.Count > 0)
            return fromConfig;

        var list = new List<Counter>();
        foreach (var el in Settings.GetWidgetArray(WidgetType, "counters"))
        {
            if (el.ValueKind != JsonValueKind.Object)
                continue;
            var value = WidgetConfigReader.GetObjectString(el, "value") ?? string.Empty;
            var label = WidgetConfigReader.GetObjectString(el, "label") ?? string.Empty;
            if (string.IsNullOrWhiteSpace(value) && string.IsNullOrWhiteSpace(label))
                continue;
            list.Add(new Counter(
                string.IsNullOrWhiteSpace(value) ? "—" : value,
                string.IsNullOrWhiteSpace(label) ? "—" : label,
                WidgetConfigReader.GetObjectString(el, "hint") ?? string.Empty));
        }

        return list;
    }

    private static List<Counter> TryParseCounters(string? configJson)
    {
        var list = new List<Counter>();
        if (string.IsNullOrWhiteSpace(configJson))
            return list;

        try
        {
            using var doc = JsonDocument.Parse(configJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return list;

            if (doc.RootElement.TryGetProperty("counters", out var arr) &&
                arr.ValueKind == JsonValueKind.Array)
            {
                list.AddRange(ParseCounterArray(arr));
                if (list.Count > 0)
                    return list;
            }

            if (doc.RootElement.TryGetProperty("countersJson", out var jsonEl) &&
                jsonEl.ValueKind == JsonValueKind.String)
            {
                var raw = jsonEl.GetString();
                if (!string.IsNullOrWhiteSpace(raw))
                {
                    using var countersDoc = JsonDocument.Parse(raw);
                    if (countersDoc.RootElement.ValueKind == JsonValueKind.Array)
                        list.AddRange(ParseCounterArray(countersDoc.RootElement));
                }
            }
        }
        catch (JsonException)
        {
        }

        return list;
    }

    private static List<Counter> ParseCounterArray(JsonElement array)
    {
        var list = new List<Counter>();
        foreach (var el in array.EnumerateArray())
        {
            if (el.ValueKind != JsonValueKind.Object)
                continue;

            var value = WidgetConfigReader.GetObjectString(el, "value") ?? string.Empty;
            var label = WidgetConfigReader.GetObjectString(el, "label") ?? string.Empty;
            if (string.IsNullOrWhiteSpace(value) && string.IsNullOrWhiteSpace(label))
                continue;

            list.Add(new Counter(
                string.IsNullOrWhiteSpace(value) ? "—" : value,
                string.IsNullOrWhiteSpace(label) ? "—" : label,
                WidgetConfigReader.GetObjectString(el, "hint") ?? string.Empty));
        }

        return list;
    }

    private readonly record struct Counter(string Value, string Label, string Hint);
}
