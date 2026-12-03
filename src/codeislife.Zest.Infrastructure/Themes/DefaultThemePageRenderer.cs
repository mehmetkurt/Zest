using System.Net;
using System.Text;
using codeislife.Zest.Core.Themes;

namespace codeislife.Zest.Infrastructure.Themes;

/// <summary>
/// Basit HTML layout renderer — zone’ları semantic section olarak basar.
/// </summary>
public sealed class DefaultThemePageRenderer : IThemePageRenderer
{
    public string Render(
        IZestTheme theme,
        IReadOnlyDictionary<string, string> zoneHtml,
        string? documentTitle = null)
    {
        ArgumentNullException.ThrowIfNull(theme);
        ArgumentNullException.ThrowIfNull(zoneHtml);

        var manifest = theme.Manifest;
        var title = string.IsNullOrWhiteSpace(documentTitle) ? manifest.Name : documentTitle.Trim();
        var sb = new StringBuilder(2048);
        sb.Append("<!DOCTYPE html>\n");
        sb.Append("<html lang=\"tr\">\n<head>\n");
        sb.Append("  <meta charset=\"utf-8\" />\n");
        sb.Append("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\" />\n");
        sb.Append("  <title>")
            .Append(Encode(title))
            .Append(" — Zest</title>\n");
        sb.Append("  <meta name=\"generator\" content=\"Zest CMS / code is life\" />\n");

        foreach (var asset in manifest.Assets.Where(a => a.Kind == ZestThemeAssetKind.Css))
        {
            sb.Append("  <link rel=\"stylesheet\" href=\"")
                .Append(Encode(asset.Path))
                .Append("\" />\n");
        }

        sb.Append("</head>\n<body class=\"zest-theme\" data-theme-id=\"")
            .Append(Encode(manifest.Id))
            .Append("\">\n");

        foreach (var zone in manifest.Zones)
        {
            zoneHtml.TryGetValue(zone.Id, out var html);
            html ??= string.Empty;
            var role = zone.Role.ToString().ToLowerInvariant();
            sb.Append("  <section class=\"zest-zone zest-zone--")
                .Append(Encode(role))
                .Append("\" data-zone-id=\"")
                .Append(Encode(zone.Id))
                .Append("\" data-zone-role=\"")
                .Append(Encode(role))
                .Append("\" aria-label=\"")
                .Append(Encode(zone.DisplayName ?? zone.Id))
                .Append("\">\n");
            sb.Append(html);
            if (!html.EndsWith('\n'))
                sb.Append('\n');
            sb.Append("  </section>\n");
        }

        foreach (var asset in manifest.Assets.Where(a => a.Kind == ZestThemeAssetKind.Js))
        {
            sb.Append("  <script src=\"")
                .Append(Encode(asset.Path))
                .Append("\" defer></script>\n");
        }

        sb.Append("</body>\n</html>\n");
        return sb.ToString();
    }

    private static string Encode(string value) => WebUtility.HtmlEncode(value);
}
