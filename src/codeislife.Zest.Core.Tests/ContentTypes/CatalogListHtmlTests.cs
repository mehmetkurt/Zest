using System.Text;
using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Infrastructure.ContentTypes;
using Xunit;

namespace codeislife.Zest.Core.Tests.ContentTypes;

/// <summary>SSR katalog toolbar — JS zorunlu değil.</summary>
public sealed class CatalogListHtmlTests
{
    [Fact]
    public void AppendDiscoveryToolbar_emits_get_form_with_fields()
    {
        var sb = new StringBuilder();
        var categories = new List<CatalogEntryDocument>
        {
            new()
            {
                Id = Guid.NewGuid(),
                ContentTypeAlias = ZestCatalogAliases.ProductCategory,
                Title = "Alpha",
                Slug = "alpha",
                IsPublished = true,
                Values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    [ZestCatalogFieldKeys.SortOrder] = "1"
                }
            }
        };

        CatalogPublicHtmlRenderer.AppendDiscoveryToolbar(
            sb,
            categories,
            categorySlug: "alpha",
            search: "yem",
            sortKey: CatalogProductQuery.SortName);

        var html = sb.ToString();
        Assert.Contains("data-catalog=\"toolbar\"", html, StringComparison.Ordinal);
        Assert.Contains("method=\"get\"", html, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("action=\"/urunler\"", html, StringComparison.Ordinal);
        Assert.Contains("name=\"q\"", html, StringComparison.Ordinal);
        Assert.Contains("value=\"yem\"", html, StringComparison.Ordinal);
        Assert.Contains("name=\"kategori\"", html, StringComparison.Ordinal);
        Assert.Contains("name=\"sirala\"", html, StringComparison.Ordinal);
        Assert.Contains("selected", html, StringComparison.Ordinal);
        Assert.Contains(">Ad</option>", html, StringComparison.Ordinal);
        Assert.DoesNotContain("<script", html, StringComparison.OrdinalIgnoreCase);
    }
}
