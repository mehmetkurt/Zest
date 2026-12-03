using System.Net;
using System.Text;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Core.Seo;
using codeislife.Zest.Core.Settings;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Infrastructure.Themes;

namespace codeislife.Zest.Infrastructure.ContentTypes;

/// <summary>
/// Public proje HTML — liste/detay; galeri JSON + PDF kancaları; sepet yok.
/// </summary>
public sealed class ProjectPublicHtmlRenderer(
    IThemePageRenderer themePageRenderer,
    IPaneRegionAssignmentStore paneAssignments,
    IZestSettings? settings = null)
{
    public async Task<string> RenderListAsync(
        IReadOnlyList<CatalogEntryDocument> projects,
        IZestTheme theme,
        ZestSeoMeta? seo = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(projects);
        ArgumentNullException.ThrowIfNull(theme);

        var ordered = projects
            .OrderBy(ParseSort)
            .ThenBy(p => p.Title, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var sb = new StringBuilder();
        sb.Append("""
            <main class="zest-site-content zest-catalog zest-project" id="zest-content" data-project="list">
              <header class="zest-catalog-header">
                <p class="zest-catalog-eyebrow">Projeler</p>
                <h1>Projeler</h1>
                <p class="zest-catalog-lead">Referans kurulumlar — sepet yok.</p>
              </header>
            """);

        if (ordered.Count == 0)
        {
            sb.Append("  <p class=\"zest-catalog-empty\">Henüz proje yok.</p>\n");
        }
        else
        {
            sb.Append("  <ul class=\"zest-catalog-grid\">\n");
            foreach (var project in ordered)
            {
                sb.Append("    <li class=\"zest-catalog-card\">\n");
                sb.Append("      <a class=\"zest-catalog-card-link\" href=\"/projeler/");
                sb.Append(Encode(project.Slug));
                sb.Append("\">\n");
                AppendImage(sb, project, compact: true);
                sb.Append("        <h2 class=\"zest-catalog-card-title\">");
                sb.Append(Encode(project.Title));
                sb.Append("</h2>\n");
                var summary = Get(project, ZestCatalogFieldKeys.Summary);
                if (!string.IsNullOrWhiteSpace(summary))
                {
                    sb.Append("        <p class=\"zest-catalog-card-summary\">");
                    sb.Append(Encode(summary));
                    sb.Append("</p>\n");
                }

                sb.Append("      </a>\n    </li>\n");
            }

            sb.Append("  </ul>\n");
        }

        sb.Append("</main>\n");
        return await WrapThemeAsync(theme, sb.ToString(), "Projeler", seo, cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<string> RenderDetailAsync(
        CatalogEntryDocument project,
        IZestTheme theme,
        ZestSeoMeta? seo = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentNullException.ThrowIfNull(theme);

        var seoTitle = Get(project, ZestCatalogFieldKeys.SeoTitle);
        var documentTitle = string.IsNullOrWhiteSpace(seoTitle) ? project.Title : seoTitle!;
        var seoDescription = Get(project, ZestCatalogFieldKeys.SeoDescription);
        var summary = Get(project, ZestCatalogFieldKeys.Summary);
        var body = Get(project, ZestCatalogFieldKeys.Body);
        var pdfUrl = Get(project, ZestCatalogFieldKeys.PdfUrl);
        var gallery = ProjectGalleryJson.Parse(Get(project, ZestCatalogFieldKeys.GalleryJson));

        var sb = new StringBuilder();
        sb.Append("""
            <main class="zest-site-content zest-catalog zest-project zest-catalog-detail" id="zest-content" data-project="detail" data-project-slug="
            """);
        sb.Append(Encode(project.Slug));
        sb.Append("""
            ">
              <header class="zest-catalog-detail-header">
                <p class="zest-catalog-eyebrow"><a href="/projeler">← Projeler</a></p>
                <h1>
            """);
        sb.Append(Encode(project.Title));
        sb.Append("</h1>\n");
        if (!string.IsNullOrWhiteSpace(seoDescription) || !string.IsNullOrWhiteSpace(summary))
        {
            sb.Append("    <p class=\"zest-catalog-lead\">");
            sb.Append(Encode(string.IsNullOrWhiteSpace(seoDescription) ? summary! : seoDescription!));
            sb.Append("</p>\n");
        }

        sb.Append("  </header>\n");
        AppendImage(sb, project, compact: false);

        if (gallery.Count > 0)
        {
            sb.Append("  <section class=\"zest-catalog-related\" data-project-hook=\"gallery\" aria-label=\"Proje galerisi\">\n");
            sb.Append("    <h2>Galeri</h2>\n    <ul class=\"zest-catalog-grid zest-catalog-grid--related\">\n");
            foreach (var item in gallery)
            {
                sb.Append("      <li class=\"zest-catalog-card zest-catalog-card--related\">\n");
                if (!string.IsNullOrWhiteSpace(item.Href))
                {
                    sb.Append("        <a class=\"zest-catalog-card-link\" href=\"");
                    sb.Append(Encode(item.Href));
                    sb.Append("\">\n");
                }
                else
                {
                    sb.Append("        <div class=\"zest-catalog-card-link\">\n");
                }

                if (!string.IsNullOrWhiteSpace(item.ImageSrc))
                {
                    sb.Append("          <img class=\"zest-catalog-card-media\" src=\"");
                    sb.Append(Encode(item.ImageSrc));
                    sb.Append("\" alt=\"");
                    sb.Append(Encode(string.IsNullOrWhiteSpace(item.ImageAlt) ? item.Title : item.ImageAlt));
                    sb.Append("\" width=\"800\" height=\"600\" loading=\"lazy\" decoding=\"async\" />\n");
                }

                if (!string.IsNullOrWhiteSpace(item.Title))
                {
                    sb.Append("          <h3 class=\"zest-catalog-card-title\">");
                    sb.Append(Encode(item.Title));
                    sb.Append("</h3>\n");
                }

                if (!string.IsNullOrWhiteSpace(item.Caption))
                {
                    sb.Append("          <p class=\"zest-catalog-card-summary\">");
                    sb.Append(Encode(item.Caption));
                    sb.Append("</p>\n");
                }

                sb.Append(!string.IsNullOrWhiteSpace(item.Href) ? "        </a>\n" : "        </div>\n");
                sb.Append("      </li>\n");
            }

            sb.Append("    </ul>\n  </section>\n");
        }

        if (!string.IsNullOrWhiteSpace(body))
        {
            sb.Append("  <section class=\"zest-catalog-body\" data-project-hook=\"body\">\n    <p>");
            sb.Append(Encode(body));
            sb.Append("</p>\n  </section>\n");
        }

        if (!string.IsNullOrWhiteSpace(pdfUrl))
        {
            sb.Append("  <section class=\"zest-catalog-media-hooks\" data-project-hook=\"pdf\" aria-label=\"Doküman\">\n");
            sb.Append("    <p class=\"zest-catalog-pdf-wrap\"><a class=\"zest-catalog-pdf\" href=\"");
            sb.Append(Encode(pdfUrl));
            sb.Append("\" rel=\"noopener\" target=\"_blank\" download>PDF indir</a></p>\n");
            sb.Append("  </section>\n");
        }

        sb.Append("</main>\n");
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

    private static void AppendImage(StringBuilder sb, CatalogEntryDocument project, bool compact)
    {
        var image = Get(project, ZestCatalogFieldKeys.Image);
        if (string.IsNullOrWhiteSpace(image))
            return;

        var css = compact ? "zest-catalog-card-media" : "zest-catalog-detail-media";
        var indent = compact ? "        " : "  ";
        var loading = compact ? "lazy" : "eager";
        var fetchPriority = compact ? string.Empty : " fetchpriority=\"high\"";
        sb.Append(indent);
        sb.Append("<img class=\"");
        sb.Append(css);
        sb.Append("\" src=\"");
        sb.Append(Encode(image));
        sb.Append("\" alt=\"");
        sb.Append(Encode(project.Title));
        sb.Append("\" width=\"800\" height=\"600\" loading=\"");
        sb.Append(loading);
        sb.Append("\" decoding=\"async\"");
        sb.Append(fetchPriority);
        sb.Append(" />\n");
    }

    private static int ParseSort(CatalogEntryDocument entry)
    {
        var raw = Get(entry, ZestCatalogFieldKeys.SortOrder);
        return int.TryParse(raw, out var n) ? n : int.MaxValue;
    }

    private static string? Get(CatalogEntryDocument entry, string key)
        => entry.Values.TryGetValue(key, out var value) ? value : null;

    private static string Encode(string value) => WebUtility.HtmlEncode(value);
}
