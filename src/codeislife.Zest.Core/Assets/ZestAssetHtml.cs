using System.Net;
using System.Text;

namespace codeislife.Zest.Core.Assets;

/// <summary>Catalog asset → HTML tag üretimi.</summary>
internal static class ZestAssetHtml
{
    public static string RenderCss(IEnumerable<ZestCatalogAsset> assets, string indent)
    {
        var sb = new StringBuilder();
        foreach (var item in assets.Where(a => a.Asset.Kind == ZestAssetKind.Css))
        {
            sb.Append(indent)
                .Append("<link rel=\"stylesheet\" href=\"")
                .Append(WebUtility.HtmlEncode(item.Url))
                .Append("\" data-zest-asset-source=\"")
                .Append(WebUtility.HtmlEncode(item.SourceKind))
                .Append(':')
                .Append(WebUtility.HtmlEncode(item.SourceId))
                .Append("\" />\n");
        }

        return sb.ToString();
    }

    public static string RenderJs(
        IEnumerable<ZestCatalogAsset> assets,
        string indent,
        bool moduleScript)
    {
        var sb = new StringBuilder();
        foreach (var item in assets.Where(a => a.Asset.Kind == ZestAssetKind.Js))
        {
            sb.Append(indent).Append("<script ");
            if (moduleScript)
                sb.Append("type=\"module\" ");
            else
                sb.Append("defer ");
            sb.Append("src=\"")
                .Append(WebUtility.HtmlEncode(item.Url))
                .Append("\" data-zest-asset-source=\"")
                .Append(WebUtility.HtmlEncode(item.SourceKind))
                .Append(':')
                .Append(WebUtility.HtmlEncode(item.SourceId))
                .Append("\"></script>\n");
        }

        return sb.ToString();
    }
}
