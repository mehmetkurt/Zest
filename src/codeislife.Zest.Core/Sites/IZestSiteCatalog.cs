namespace codeislife.Zest.Core.Sites;

/// <summary>
/// Site kataloğu — çok müşteri tek DB / Orchard Shell değil; hostname→site iskeleti.
/// Admin liste/edit; tenant marketplace OUT.
/// </summary>
public interface IZestSiteCatalog
{
    IReadOnlyList<ZestSite> Sites { get; }

    ZestSite DefaultSite { get; }

    ZestSite? FindById(string? id);

    ZestSite? FindByHost(string? hostName);

    /// <summary>
    /// Ad / hostname / varsayılan kültür güncelle. Yoksa false.
    /// Id ve IsDefault değişmez. Hostname çakışmasında <see cref="InvalidOperationException"/>.
    /// </summary>
    bool TryUpdate(string id, ZestSiteUpdateInput input);
}
