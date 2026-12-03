namespace codeislife.Zest.Core.Sites;

/// <summary>
/// Host header / site id ile site çözümleme.
/// </summary>
public interface IZestSiteResolver
{
    ZestSite Resolve(ZestSiteResolveRequest request);
}

/// <param name="HostName">HTTP Host (port hariç tercih).</param>
/// <param name="ExplicitSiteId">Query veya header ile verilen site id.</param>
public sealed record ZestSiteResolveRequest(string? HostName, string? ExplicitSiteId);
