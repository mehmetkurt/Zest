namespace codeislife.Zest.Core.Seo;

/// <summary>sitemap.xml loc satırı.</summary>
public sealed class ZestSitemapEntry
{
    public required string Loc { get; init; }

    public DateTimeOffset? LastModUtc { get; init; }

    public string? ChangeFreq { get; init; }

    public decimal? Priority { get; init; }
}
