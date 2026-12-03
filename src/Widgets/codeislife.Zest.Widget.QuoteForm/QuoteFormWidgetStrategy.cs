using System.Text;
using System.Text.Json;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Widget.QuoteForm;

/// <summary>
/// Teklif formu — field/kvkk/flash şablonları + <c>zest.settings.json</c> defaults/fields.
/// </summary>
public sealed class QuoteFormWidgetStrategy : PackageTemplatedWidgetRenderingStrategyBase
{
    public QuoteFormWidgetStrategy()
        : this(null, null)
    {
    }

    public QuoteFormWidgetStrategy(
        IWidgetMarkupTemplateResolver? templates,
        IZestSettings? settings = null)
        : base(templates, settings)
    {
    }

    protected override IReadOnlyDictionary<string, string> BuildTokens(string? configJson)
    {
        var formSlug = ConfigOrDefault(configJson, "formSlug", "teklif");
        var heading = ConfigOrDefault(configJson, "heading", "Teklif Al");
        var lead = ConfigOrDefault(configJson, "lead");
        var submitLabel = ConfigOrDefault(configJson, "submitLabel", "Teklif Gönder");
        var submitAction = ConfigOrDefault(configJson, "submitAction", "/teklif");
        var kvkkHref = ConfigOrDefault(configJson, "kvkkHref", "/kvkk");
        var kvkkLabel = ConfigOrDefault(configJson, "kvkkLabel");
        var successMessage = ConfigOrDefault(configJson, "successMessage");
        var productSlug = ConfigOrDefault(configJson, "productSlug");
        var productTitle = ConfigOrDefault(configJson, "productTitle");
        var productValue = !string.IsNullOrWhiteSpace(productTitle) ? productTitle : productSlug;

        var showSuccess = string.Equals(
            WidgetConfigReader.ReadString(configJson, "showSuccess"),
            "true",
            StringComparison.OrdinalIgnoreCase);
        var errorMessage = WidgetConfigReader.ReadString(configJson, "errorMessage") ?? string.Empty;

        var flashParts = new StringBuilder();
        if (showSuccess)
        {
            flashParts.Append(RenderPartial(
                WidgetType + ".flash-ok",
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["message"] = Encode(successMessage)
                }));
        }

        if (!string.IsNullOrWhiteSpace(errorMessage))
        {
            if (flashParts.Length > 0)
                flashParts.Append('\n');
            flashParts.Append(RenderPartial(
                WidgetType + ".flash-error",
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["message"] = Encode(errorMessage)
                }));
        }

        return new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["formSlug"] = Encode(formSlug),
            ["productSlug"] = Encode(productSlug),
            ["successMessage"] = Encode(successMessage),
            ["heading"] = Encode(heading),
            ["lead"] = Encode(lead),
            ["flashHtml"] = flashParts.ToString(),
            ["submitAction"] = Encode(submitAction),
            ["itemsHtml"] = BuildFieldsHtml(formSlug, productValue, kvkkLabel, kvkkHref, submitLabel),
            ["prefillScript"] = RenderPartial(
                WidgetType + ".prefill",
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase))
        };
    }

    private string BuildFieldsHtml(
        string formSlug,
        string productValue,
        string kvkkLabel,
        string kvkkHref,
        string submitLabel)
    {
        var sb = new StringBuilder();
        sb.AppendLine(RenderPartial(
            WidgetType + ".hidden",
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["name"] = "formSlug",
                ["value"] = Encode(formSlug)
            }));

        var fields = Settings.GetWidgetArray(WidgetType, "fields");
        if (fields.Count == 0)
        {
            // settings yoksa minimal güvenli alanlar
            fields = Array.Empty<JsonElement>();
        }

        foreach (var field in fields)
        {
            if (field.ValueKind != JsonValueKind.Object)
                continue;

            var name = WidgetConfigReader.GetObjectString(field, "name") ?? string.Empty;
            var label = WidgetConfigReader.GetObjectString(field, "label") ?? name;
            var type = WidgetConfigReader.GetObjectString(field, "type") ?? "text";
            var required = string.Equals(
                WidgetConfigReader.GetObjectString(field, "required"),
                "true",
                StringComparison.OrdinalIgnoreCase);
            var autocomplete = WidgetConfigReader.GetObjectString(field, "autocomplete") ?? string.Empty;
            var placeholder = WidgetConfigReader.GetObjectString(field, "placeholder") ?? string.Empty;
            var rows = WidgetConfigReader.GetObjectString(field, "rows") ?? "4";
            var valueFrom = WidgetConfigReader.GetObjectString(field, "valueFrom") ?? string.Empty;
            var value = string.Equals(valueFrom, "product", StringComparison.OrdinalIgnoreCase)
                ? productValue
                : string.Empty;

            if (string.Equals(type, "textarea", StringComparison.OrdinalIgnoreCase))
            {
                sb.AppendLine(RenderPartial(
                    WidgetType + ".textarea",
                    new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                    {
                        ["name"] = Encode(name),
                        ["label"] = Encode(label),
                        ["rows"] = Encode(rows),
                        ["requiredMark"] = required ? " <abbr title=\"zorunlu\">*</abbr>" : string.Empty,
                        ["requiredAttr"] = required ? " required" : string.Empty,
                        ["placeholderAttr"] = string.IsNullOrWhiteSpace(placeholder)
                            ? string.Empty
                            : $" placeholder=\"{Encode(placeholder)}\""
                    }));
                continue;
            }

            sb.AppendLine(RenderPartial(
                WidgetType + ".field",
                new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["name"] = Encode(name),
                    ["label"] = Encode(label),
                    ["inputType"] = Encode(type),
                    ["requiredMark"] = required ? " <abbr title=\"zorunlu\">*</abbr>" : string.Empty,
                    ["requiredAttr"] = required ? " required" : string.Empty,
                    ["autocompleteAttr"] = string.IsNullOrWhiteSpace(autocomplete)
                        ? string.Empty
                        : $" autocomplete=\"{Encode(autocomplete)}\"",
                    ["placeholderAttr"] = string.IsNullOrWhiteSpace(placeholder)
                        ? string.Empty
                        : $" placeholder=\"{Encode(placeholder)}\"",
                    ["valueAttr"] = string.IsNullOrWhiteSpace(value)
                        ? string.Empty
                        : $" value=\"{Encode(value)}\""
                }));
        }

        sb.AppendLine(RenderPartial(
            WidgetType + ".kvkk",
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["kvkkLabel"] = Encode(kvkkLabel),
                ["kvkkHref"] = Encode(kvkkHref)
            }));

        sb.Append(RenderPartial(
            WidgetType + ".submit",
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["submitLabel"] = Encode(submitLabel)
            }));

        return sb.ToString().TrimEnd('\r', '\n');
    }
}
