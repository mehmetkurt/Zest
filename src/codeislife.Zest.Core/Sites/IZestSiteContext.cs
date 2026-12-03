namespace codeislife.Zest.Core.Sites;

/// <summary>
/// İstek kapsamındaki aktif site.
/// </summary>
public interface IZestSiteContext
{
    ZestSite Current { get; }
}
