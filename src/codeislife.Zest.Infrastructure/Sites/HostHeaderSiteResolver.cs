using codeislife.Zest.Core.Sites;

namespace codeislife.Zest.Infrastructure.Sites;

/// <summary>
/// Öncelik: explicit site id → hostname → varsayılan site.
/// </summary>
public sealed class HostHeaderSiteResolver : IZestSiteResolver
{
    private readonly IZestSiteCatalog _catalog;

    public HostHeaderSiteResolver(IZestSiteCatalog catalog)
    {
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
    }

    public ZestSite Resolve(ZestSiteResolveRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var byId = _catalog.FindById(request.ExplicitSiteId);
        if (byId is not null)
            return byId;

        var byHost = _catalog.FindByHost(request.HostName);
        if (byHost is not null)
            return byHost;

        return _catalog.DefaultSite;
    }
}
