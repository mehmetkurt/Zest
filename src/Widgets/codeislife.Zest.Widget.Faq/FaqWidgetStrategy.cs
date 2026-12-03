using System.Text;
using System.Text.Json;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Widget.Faq;

/// <summary>
/// SSS — <c>faq</c> Public HTML (sevkiyat / özel ölçü / montaj).
/// Native <c>details</c>/<c>summary</c> accordion; JS-lazy gövde yok; sahte yıldız yok.
/// </summary>
public sealed class FaqWidgetStrategy : WidgetRenderingStrategyBase
{
    private static readonly FaqItem[] DefaultItems =
    [
        new(
            "Türkiye geneli sevkiyat yapıyor musunuz?",
            "Evet. Ürünleri Türkiye geneline sevk ediyoruz; süre ve ücret teklif aşamasında netleşir."),
        new(
            "Özel ölçü üretim mümkün mü?",
            "Evet. Büyükbaş ve küçükbaş ekipmanlarını ölçüye göre imal ediyoruz; ihtiyacınızı teklif formunda belirtin."),
        new(
            "Yerinde montaj hizmetiniz var mı?",
            "Evet. Kurulum ve yerinde montaj desteği sunuyoruz; kapsam projeye göre planlanır."),
        new(
            "Teklif nasıl alınır?",
            "Teklif Al formunu doldurun veya telefon / WhatsApp ile ulaşın. Ürün sayfasından da doğrudan talep açabilirsiniz.")
    ];

    public override string RenderHtml(string? configJson)
    {
        var heading = ReadString(configJson, "heading") ?? "Sıkça sorulan sorular";
        var lead = ReadString(configJson, "lead") ??
                   "Sevkiyat, özel ölçü üretim ve yerinde montaj hakkında.";
        var items = ReadItems(configJson);

        var sb = new StringBuilder();
        sb.AppendLine(
            """
                    <section class="zest-widget-faq" data-faq="true" aria-label="Sıkça sorulan sorular">
            """);
        sb.Append("                      <header class=\"zest-widget-faq__header\">\n");
        sb.Append("                        <h2 class=\"zest-widget-faq__heading\">")
            .Append(Encode(heading))
            .AppendLine("</h2>");
        if (!string.IsNullOrWhiteSpace(lead))
        {
            sb.Append("                        <p class=\"zest-widget-faq__lead\">")
                .Append(Encode(lead))
                .AppendLine("</p>");
        }

        sb.AppendLine("                      </header>");
        sb.AppendLine("""                      <div class="zest-widget-faq__list">""");

        for (var i = 0; i < items.Count; i++)
        {
            var item = items[i];
            var openAttr = i == 0 ? " open" : string.Empty;
            sb.AppendLine(
                $"""
                                  <details class="zest-widget-faq__item" style="--zest-faq-i: {i}"{openAttr}>
                                    <summary class="zest-widget-faq__question">{Encode(item.Question)}</summary>
                                    <div class="zest-widget-faq__answer">
                                      <p>{Encode(item.Answer)}</p>
                                    </div>
                                  </details>
                """);
        }

        sb.AppendLine(
            """
                      </div>
                    </section>
            """);
        return sb.ToString();
    }

    private static IReadOnlyList<FaqItem> ReadItems(string? configJson)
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

    private static List<FaqItem> ParseItemArray(JsonElement array)
    {
        var list = new List<FaqItem>();
        foreach (var el in array.EnumerateArray())
        {
            if (el.ValueKind != JsonValueKind.Object)
                continue;

            var question = GetObjectString(el, "question") ?? string.Empty;
            var answer = GetObjectString(el, "answer") ?? string.Empty;
            if (string.IsNullOrWhiteSpace(question))
                continue;

            list.Add(new FaqItem(
                question,
                string.IsNullOrWhiteSpace(answer) ? "—" : answer));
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

    private readonly record struct FaqItem(string Question, string Answer);
}
