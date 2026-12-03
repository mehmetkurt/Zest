using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Infrastructure.ContentTypes;
using Xunit;

namespace codeislife.Zest.Core.Tests.ContentTypes;

/// <summary>Ürün detay omurga — video embed + related/PDF hook kuralları.</summary>
public sealed class CatalogDetailHtmlTests
{
    [Theory]
    [InlineData("https://www.youtube.com/watch?v=dQw4w9WgXcQ", "https://www.youtube-nocookie.com/embed/dQw4w9WgXcQ")]
    [InlineData("https://youtu.be/dQw4w9WgXcQ", "https://www.youtube-nocookie.com/embed/dQw4w9WgXcQ")]
    [InlineData("https://www.youtube.com/embed/dQw4w9WgXcQ", "https://www.youtube-nocookie.com/embed/dQw4w9WgXcQ")]
    [InlineData("https://vimeo.com/123456789", "https://player.vimeo.com/video/123456789")]
    public void TryBuildVideoEmbedSrc_maps_known_hosts(string input, string expected)
    {
        Assert.Equal(expected, CatalogPublicHtmlRenderer.TryBuildVideoEmbedSrc(input));
    }

    [Theory]
    [InlineData("https://example.com/video.mp4")]
    [InlineData("not-a-url")]
    [InlineData("")]
    [InlineData(null)]
    public void TryBuildVideoEmbedSrc_unknown_returns_null(string? input)
    {
        Assert.Null(CatalogPublicHtmlRenderer.TryBuildVideoEmbedSrc(input));
    }

    [Fact]
    public void ParseRelatedSlugs_still_works()
    {
        var fromJson = CatalogPublicHtmlRenderer.ParseRelatedSlugs("""["a","b"]""");
        Assert.Equal(2, fromJson.Count);
    }
}
