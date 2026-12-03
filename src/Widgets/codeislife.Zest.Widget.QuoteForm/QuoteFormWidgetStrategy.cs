using System.Text;
using System.Text.Json;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Widget.QuoteForm;

/// <summary>
/// Teklif formu — <c>quote-form</c> Public HTML; ürün prefıll + telefon + KVKK checkbox (link hook).
/// Cart/marketplace yok; gönderim Forms runtime (<c>teklif</c> slug) üzerinden.
/// </summary>
public sealed class QuoteFormWidgetStrategy : WidgetRenderingStrategyBase
{
    private const string DefaultFormSlug = "teklif";
    private const string DefaultHeading = "Teklif Al";
    private const string DefaultLead = "Ürün ve iletişim bilgilerinizi bırakın; ekibimiz dönüş yapsın.";
    private const string DefaultSubmitLabel = "Teklif Gönder";
    private const string DefaultSubmitAction = "/teklif";
    private const string DefaultKvkkHref = "/kvkk";
    private const string DefaultKvkkLabel = "KVKK aydınlatma metnini okudum ve kabul ediyorum.";
    private const string DefaultSuccess = "Talebiniz alındı. En kısa sürede dönüş yapacağız.";

    public override string RenderHtml(string? configJson)
    {
        var formSlug = ReadString(configJson, "formSlug");
        if (string.IsNullOrWhiteSpace(formSlug))
            formSlug = DefaultFormSlug;

        var heading = ReadString(configJson, "heading");
        if (string.IsNullOrWhiteSpace(heading))
            heading = DefaultHeading;

        var lead = ReadString(configJson, "lead");
        if (string.IsNullOrWhiteSpace(lead))
            lead = DefaultLead;

        var submitLabel = ReadString(configJson, "submitLabel");
        if (string.IsNullOrWhiteSpace(submitLabel))
            submitLabel = DefaultSubmitLabel;

        var submitAction = ReadString(configJson, "submitAction");
        if (string.IsNullOrWhiteSpace(submitAction))
            submitAction = DefaultSubmitAction;

        var kvkkHref = ReadString(configJson, "kvkkHref");
        if (string.IsNullOrWhiteSpace(kvkkHref))
            kvkkHref = DefaultKvkkHref;

        var kvkkLabel = ReadString(configJson, "kvkkLabel");
        if (string.IsNullOrWhiteSpace(kvkkLabel))
            kvkkLabel = DefaultKvkkLabel;

        var successMessage = ReadString(configJson, "successMessage");
        if (string.IsNullOrWhiteSpace(successMessage))
            successMessage = DefaultSuccess;

        var productSlug = ReadString(configJson, "productSlug") ?? string.Empty;
        var productTitle = ReadString(configJson, "productTitle") ?? string.Empty;
        var productValue = !string.IsNullOrWhiteSpace(productTitle)
            ? productTitle
            : productSlug;

        var showSuccess = string.Equals(
            ReadString(configJson, "showSuccess"),
            "true",
            StringComparison.OrdinalIgnoreCase);

        var errorMessage = ReadString(configJson, "errorMessage") ?? string.Empty;

        var sb = new StringBuilder();
        sb.Append("""
                    <section class="zest-widget-quote-form" data-quote-form="true" data-form-slug="
            """);
        sb.Append(Encode(formSlug));
        sb.Append("\" data-product-slug=\"");
        sb.Append(Encode(productSlug));
        sb.Append("\" data-success-message=\"");
        sb.Append(Encode(successMessage));
        sb.Append("""
            " aria-label="Teklif formu">
                      <header class="zest-widget-quote-form__header">
                        <h1 class="zest-widget-quote-form__heading">
            """);
        sb.Append(Encode(heading));
        sb.Append("""
            </h1>
                        <p class="zest-widget-quote-form__lead">
            """);
        sb.Append(Encode(lead));
        sb.Append("""
            </p>
                      </header>
            """);

        if (showSuccess)
        {
            sb.Append("""
                      <p class="zest-widget-quote-form__flash zest-widget-quote-form__flash--ok" role="status">
            """);
            sb.Append(Encode(successMessage));
            sb.Append("</p>\n");
        }

        if (!string.IsNullOrWhiteSpace(errorMessage))
        {
            sb.Append("""
                      <p class="zest-widget-quote-form__flash zest-widget-quote-form__flash--error" role="alert">
            """);
            sb.Append(Encode(errorMessage));
            sb.Append("</p>\n");
        }

        sb.Append("                      <form class=\"zest-widget-quote-form__form\" method=\"post\" action=\"");
        sb.Append(Encode(submitAction));
        sb.Append("\" novalidate>\n");
        sb.Append("                        <input type=\"hidden\" name=\"formSlug\" value=\"");
        sb.Append(Encode(formSlug));
        sb.Append("\" />\n");

        AppendField(sb, "name", "Ad Soyad", "text", required: true, autocomplete: "name");
        AppendField(sb, "phone", "Telefon", "tel", required: true, autocomplete: "tel", placeholder: "05xx xxx xx xx");
        AppendField(sb, "email", "E-posta", "email", required: false, autocomplete: "email");
        AppendField(
            sb,
            "product",
            "Ürün",
            "text",
            required: false,
            value: productValue,
            placeholder: "Ürün adı veya slug");
        AppendTextArea(sb, "message", "Mesaj / not", required: false, placeholder: "Ölçü, adet veya özel istek…");

        sb.Append("""
                        <label class="zest-widget-quote-form__check">
                          <input type="checkbox" name="kvkk" value="true" required />
                          <span>
            """);
        sb.Append(Encode(kvkkLabel));
        sb.Append(" <a class=\"zest-widget-quote-form__kvkk-link\" href=\"");
        sb.Append(Encode(kvkkHref));
        sb.Append("\" target=\"_blank\" rel=\"noopener\">KVKK metni</a></span>\n");
        sb.Append("                        </label>\n");

        sb.Append("                        <button type=\"submit\" class=\"zest-widget-quote-form__submit\">");
        sb.Append(Encode(submitLabel));
        sb.Append("</button>\n");
        sb.Append("                      </form>\n");

        // Prefill from ?urun= without emptying SSR fields (M12).
        sb.Append("""
                      <script>
                      (function () {
                        var root = document.currentScript && document.currentScript.closest
                          ? document.currentScript.closest('[data-quote-form="true"]')
                          : document.querySelector('[data-quote-form="true"]');
                        if (!root) return;
                        var form = root.querySelector('form');
                        if (!form) return;
                        var params = new URLSearchParams(window.location.search);
                        var urun = params.get('urun') || params.get('product') || root.getAttribute('data-product-slug') || '';
                        var product = form.querySelector('[name="product"]');
                        if (product && urun && !String(product.value || '').trim()) {
                          product.value = urun;
                        }
                      })();
                      </script>
                    </section>

            """);

        return sb.ToString();
    }

    private static void AppendField(
        StringBuilder sb,
        string name,
        string label,
        string inputType,
        bool required,
        string? value = null,
        string? placeholder = null,
        string? autocomplete = null)
    {
        sb.Append("                        <label class=\"zest-widget-quote-form__field\">\n");
        sb.Append("                          <span>");
        sb.Append(Encode(label));
        if (required)
            sb.Append(" <abbr title=\"zorunlu\">*</abbr>");
        sb.Append("</span>\n");
        sb.Append("                          <input type=\"");
        sb.Append(Encode(inputType));
        sb.Append("\" name=\"");
        sb.Append(Encode(name));
        sb.Append('"');
        if (required)
            sb.Append(" required");
        if (!string.IsNullOrWhiteSpace(autocomplete))
        {
            sb.Append(" autocomplete=\"");
            sb.Append(Encode(autocomplete));
            sb.Append('"');
        }

        if (!string.IsNullOrWhiteSpace(placeholder))
        {
            sb.Append(" placeholder=\"");
            sb.Append(Encode(placeholder));
            sb.Append('"');
        }

        if (!string.IsNullOrWhiteSpace(value))
        {
            sb.Append(" value=\"");
            sb.Append(Encode(value));
            sb.Append('"');
        }

        sb.Append(" />\n                        </label>\n");
    }

    private static void AppendTextArea(
        StringBuilder sb,
        string name,
        string label,
        bool required,
        string? placeholder = null)
    {
        sb.Append("                        <label class=\"zest-widget-quote-form__field\">\n");
        sb.Append("                          <span>");
        sb.Append(Encode(label));
        if (required)
            sb.Append(" <abbr title=\"zorunlu\">*</abbr>");
        sb.Append("</span>\n");
        sb.Append("                          <textarea name=\"");
        sb.Append(Encode(name));
        sb.Append("\" rows=\"4\"");
        if (required)
            sb.Append(" required");
        if (!string.IsNullOrWhiteSpace(placeholder))
        {
            sb.Append(" placeholder=\"");
            sb.Append(Encode(placeholder));
            sb.Append('"');
        }

        sb.Append("></textarea>\n                        </label>\n");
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
            return prop.ValueKind switch
            {
                JsonValueKind.Null => null,
                JsonValueKind.String => prop.GetString(),
                JsonValueKind.True => "true",
                JsonValueKind.False => "false",
                _ => prop.GetRawText()
            };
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
}
