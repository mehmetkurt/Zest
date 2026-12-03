namespace codeislife.Zest.Core.Sites;

/// <summary>
/// Site kataloğu — çok müşteri tek DB / Orchard Shell değil; hostname→site iskeleti.
/// </summary>
public interface IZestSiteCatalog
{
    IReadOnlyList<ZestSite> Sites { get; }

    ZestSite DefaultSite { get; }

    ZestSite? FindById(string? id);

    ZestSite? FindByHost(string? hostName);
}
