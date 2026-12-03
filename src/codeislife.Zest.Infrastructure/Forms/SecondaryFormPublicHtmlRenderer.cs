using System.Net;
using System.Text;
using codeislife.Zest.Core.Forms;
using codeislife.Zest.Core.Seo;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Infrastructure.Themes;

namespace codeislife.Zest.Infrastructure.Forms;

/// <summary>
/// Public ikincil form HTML (<c>/partner</c>) — tanım alanlarından SSR; quote-form widget ile coexist.
/// </summary>
public sealed class SecondaryFormPublicHtmlRenderer(
    IThemePageRenderer themePageRenderer,
    IPaneRegionAssignmentStore paneAssignments,
    IZestSettings? settings = null)
{
    public async Task<string> RenderAsync(
        IZestTheme theme,
        FormDefinitionDocument definition,
        string submitAction,
        string documentTitle,
        string? lead = null,
        bool showSuccess = false,
        string? errorMessage = null,
        ZestSeoMeta? seo = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(theme);
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentException.ThrowIfNullOrWhiteSpace(submitAction);

        var sb = new StringBuilder();
        sb.Append("""
            <main class="zest-site-content zest-secondary-form-page" id="zest-content" data-secondary-form="true" data-form-slug="
            """);
        sb.Append(Encode(definition.Slug));
        sb.Append("\">\n");
        sb.Append("""
              <section class="zest-secondary-form" aria-label="
            """);
        sb.Append(Encode(definition.Name));
        sb.Append("\">\n");
        sb.Append("""
                <header class="zest-secondary-form__header">
                  <h1 class="zest-secondary-form__heading">
            """);
        sb.Append(Encode(definition.Name));
        sb.Append("</h1>\n");
        if (!string.IsNullOrWhiteSpace(lead))
        {
            sb.Append("                  <p class=\"zest-secondary-form__lead\">");
            sb.Append(Encode(lead));
            sb.Append("</p>\n");
        }
        else if (!string.IsNullOrWhiteSpace(definition.Description))
        {
            sb.Append("                  <p class=\"zest-secondary-form__lead\">");
            sb.Append(Encode(definition.Description!));
            sb.Append("</p>\n");
        }

        sb.Append("                </header>\n");

        if (showSuccess)
        {
            sb.Append("""
                <p class="zest-secondary-form__flash zest-secondary-form__flash--ok" role="status">
                  Talebiniz alındı. En kısa sürede dönüş yapacağız.
                </p>
                """);
        }

        if (!string.IsNullOrWhiteSpace(errorMessage))
        {
            sb.Append("                <p class=\"zest-secondary-form__flash zest-secondary-form__flash--error\" role=\"alert\">");
            sb.Append(Encode(errorMessage));
            sb.Append("</p>\n");
        }

        if (!showSuccess)
        {
            sb.Append("                <form class=\"zest-secondary-form__form\" method=\"post\" action=\"");
            sb.Append(Encode(submitAction));
            sb.Append("\" novalidate>\n");
            sb.Append("                  <input type=\"hidden\" name=\"formSlug\" value=\"");
            sb.Append(Encode(definition.Slug));
            sb.Append("\" />\n");

            foreach (var field in definition.Fields.OrderBy(f => f.SortOrder).ThenBy(f => f.Key, StringComparer.Ordinal))
                AppendField(sb, field);

            sb.Append("""
                      <p class="zest-secondary-form__actions">
                        <button type="submit" class="zest-secondary-form__submit">Gönder</button>
                      </p>
                    </form>
                """);
        }
        else
        {
            sb.Append("                <p class=\"zest-secondary-form__again\"><a href=\"");
            sb.Append(Encode(submitAction));
            sb.Append("\">Yeni gönderim</a></p>\n");
        }

        sb.Append("              </section>\n            </main>\n");

        return await WrapThemeAsync(theme, sb.ToString(), documentTitle, seo, cancellationToken)
            .ConfigureAwait(false);
    }

    private async Task<string> WrapThemeAsync(
        IZestTheme theme,
        string contentHtml,
        string documentTitle,
        ZestSeoMeta? seo,
        CancellationToken cancellationToken)
    {
        var assigned = await paneAssignments
            .RenderAssignedZonesAsync(theme, cancellationToken)
            .ConfigureAwait(false);
        var zones = DefaultThemeZoneContent.Build(
            theme,
            features: null,
            contentHtml: contentHtml,
            assignedZoneHtml: assigned,
            settings: settings);
        return themePageRenderer.Render(theme, zones, documentTitle: documentTitle, seo: seo, settings: settings);
    }

    private static void AppendField(StringBuilder sb, FormFieldDocument field)
    {
        var id = "zest-sf-" + field.Key;
        var requiredMark = field.Required ? " <span aria-hidden=\"true\">*</span>" : string.Empty;
        var requiredAttr = field.Required ? " required" : string.Empty;
        var placeholder = string.IsNullOrWhiteSpace(field.Placeholder)
            ? string.Empty
            : " placeholder=\"" + Encode(field.Placeholder!) + "\"";

        sb.Append("                  <div class=\"zest-secondary-form__field\" data-field=\"");
        sb.Append(Encode(field.Key));
        sb.Append("\">\n");

        switch (field.FieldType)
        {
            case FormFieldType.Checkbox:
                sb.Append("                    <label class=\"zest-secondary-form__check\" for=\"");
                sb.Append(Encode(id));
                sb.Append("\">\n");
                sb.Append("                      <input type=\"checkbox\" id=\"");
                sb.Append(Encode(id));
                sb.Append("\" name=\"");
                sb.Append(Encode(field.Key));
                sb.Append("\" value=\"on\"");
                sb.Append(requiredAttr);
                sb.Append(" />\n");
                sb.Append("                      <span>");
                sb.Append(Encode(field.Label));
                sb.Append(requiredMark);
                if (string.Equals(field.Key, "kvkk", StringComparison.OrdinalIgnoreCase))
                {
                    sb.Append(" — <a href=\"/kvkk\">aydınlatma metni</a>");
                }

                sb.Append("</span>\n                    </label>\n");
                break;

            case FormFieldType.TextArea:
                sb.Append("                    <label for=\"");
                sb.Append(Encode(id));
                sb.Append("\">");
                sb.Append(Encode(field.Label));
                sb.Append(requiredMark);
                sb.Append("</label>\n");
                sb.Append("                    <textarea id=\"");
                sb.Append(Encode(id));
                sb.Append("\" name=\"");
                sb.Append(Encode(field.Key));
                sb.Append("\" rows=\"5\"");
                sb.Append(requiredAttr);
                sb.Append(placeholder);
                sb.Append("></textarea>\n");
                break;

            case FormFieldType.Select:
                sb.Append("                    <label for=\"");
                sb.Append(Encode(id));
                sb.Append("\">");
                sb.Append(Encode(field.Label));
                sb.Append(requiredMark);
                sb.Append("</label>\n");
                sb.Append("                    <select id=\"");
                sb.Append(Encode(id));
                sb.Append("\" name=\"");
                sb.Append(Encode(field.Key));
                sb.Append('"');
                sb.Append(requiredAttr);
                sb.Append(">\n");
                sb.Append("                      <option value=\"\">Seçiniz</option>\n");
                foreach (var option in field.Options)
                {
                    sb.Append("                      <option value=\"");
                    sb.Append(Encode(option));
                    sb.Append("\">");
                    sb.Append(Encode(option));
                    sb.Append("</option>\n");
                }

                sb.Append("                    </select>\n");
                break;

            default:
                var inputType = field.FieldType switch
                {
                    FormFieldType.Email => "email",
                    FormFieldType.Number => "number",
                    _ => "text"
                };
                sb.Append("                    <label for=\"");
                sb.Append(Encode(id));
                sb.Append("\">");
                sb.Append(Encode(field.Label));
                sb.Append(requiredMark);
                sb.Append("</label>\n");
                sb.Append("                    <input type=\"");
                sb.Append(inputType);
                sb.Append("\" id=\"");
                sb.Append(Encode(id));
                sb.Append("\" name=\"");
                sb.Append(Encode(field.Key));
                sb.Append('"');
                sb.Append(requiredAttr);
                sb.Append(placeholder);
                sb.Append(" />\n");
                break;
        }

        sb.Append("                  </div>\n");
    }

    public static string Encode(string value) => WebUtility.HtmlEncode(value);
}
