using System.Text;
using System.Text.Json;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Widget.TrustCounters;

/// <summary>
/// Güven sayaçları — <c>trust-counters</c> Public HTML.
/// Gerçek içerik yuvaları (değer + etiket); sahte yıldız / rating yok.
/// </summary>
public sealed class TrustCountersWidgetStrategy : WidgetRenderingStrategyBase
{
    private static readonly Counter[] DefaultCounters =
    [
        new("15+", "Yıl tecrübe", ""),
        new("TR", "Türkiye geneli sevkiyat", ""),
        new("Montaj", "Yerinde kurulum", "")
    ];

    public override string RenderHtml(string? configJson)
    {
        var heading = ReadString(configJson, "heading") ?? "Neden biz?";
        var lead = ReadString(configJson, "lead") ??
                   "Ölçüye göre imalat, yerinde montaj ve Türkiye geneli sevkiyat.";
        var counters = ReadCounters(configJson);

        var sb = new StringBuilder();
        sb.AppendLine(
            """
                    <section class="zest-widget-trust-counters" data-trust-counters="true" aria-label="Güven göstergeleri">
            """);
        sb.Append("                      <header class=\"zest-widget-trust-counters__header\">\n");
        sb.Append("                        <h2 class=\"zest-widget-trust-counters__heading\">")
            .Append(Encode(heading))
            .AppendLine("</h2>");
        if (!string.IsNullOrWhiteSpace(lead))
        {
            sb.Append("                        <p class=\"zest-widget-trust-counters__lead\">")
                .Append(Encode(lead))
                .AppendLine("</p>");
        }

        sb.AppendLine("                      </header>");
        sb.AppendLine("""                      <ul class="zest-widget-trust-counters__grid">""");

        for (var i = 0; i < counters.Count; i++)
        {
            var c = counters[i];
            sb.AppendLine(
                $"""
                                  <li class="zest-widget-trust-counters__item" style="--zest-trust-i: {i}">
                                    <p class="zest-widget-trust-counters__value">{Encode(c.Value)}</p>
                                    <p class="zest-widget-trust-counters__label">{Encode(c.Label)}</p>
                """);
            if (!string.IsNullOrWhiteSpace(c.Hint))
            {
                sb.Append("                                    <p class=\"zest-widget-trust-counters__hint\">")
                    .Append(Encode(c.Hint))
                    .AppendLine("</p>");
            }

            sb.AppendLine("                                  </li>");
        }

        sb.AppendLine(
            """
                      </ul>
                    </section>
            """);
        return sb.ToString();
    }

    private static IReadOnlyList<Counter> ReadCounters(string? configJson)
    {
        if (string.IsNullOrWhiteSpace(configJson))
            return DefaultCounters;

        try
        {
            using var doc = JsonDocument.Parse(configJson);
            if (doc.RootElement.ValueKind != JsonValueKind.Object)
                return DefaultCounters;

            if (doc.RootElement.TryGetProperty("counters", out var arr) &&
                arr.ValueKind == JsonValueKind.Array)
            {
                var fromArray = ParseCounterArray(arr);
                if (fromArray.Count > 0)
                    return fromArray;
            }

            if (doc.RootElement.TryGetProperty("countersJson", out var jsonEl) &&
                jsonEl.ValueKind == JsonValueKind.String)
            {
                var raw = jsonEl.GetString();
                if (!string.IsNullOrWhiteSpace(raw))
                {
                    using var countersDoc = JsonDocument.Parse(raw);
                    if (countersDoc.RootElement.ValueKind == JsonValueKind.Array)
                    {
                        var fromJson = ParseCounterArray(countersDoc.RootElement);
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

        return DefaultCounters;
    }

    private static List<Counter> ParseCounterArray(JsonElement array)
    {
        var list = new List<Counter>();
        foreach (var el in array.EnumerateArray())
        {
            if (el.ValueKind != JsonValueKind.Object)
                continue;

            var value = GetObjectString(el, "value") ?? string.Empty;
            var label = GetObjectString(el, "label") ?? string.Empty;
            if (string.IsNullOrWhiteSpace(value) && string.IsNullOrWhiteSpace(label))
                continue;

            list.Add(new Counter(
                string.IsNullOrWhiteSpace(value) ? "—" : value,
                string.IsNullOrWhiteSpace(label) ? "—" : label,
                GetObjectString(el, "hint") ?? string.Empty));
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

    private static string Encode(string value) =>
        value
            .Replace("&", "&amp;", StringComparison.Ordinal)
            .Replace("<", "&lt;", StringComparison.Ordinal)
            .Replace(">", "&gt;", StringComparison.Ordinal)
            .Replace("\"", "&quot;", StringComparison.Ordinal)
            .Replace("'", "&#39;", StringComparison.Ordinal);

    private readonly record struct Counter(string Value, string Label, string Hint);
}
