using codeislife.Zest.Core.Sites;

namespace codeislife.Zest.Infrastructure.Sites;

/// <summary>
/// Stub site kataloğu — varsayılan site + örnek hostname eşlemesi.
/// Çok müşteri / ayrı shell DB yok.
/// </summary>
public sealed class StubZestSiteCatalog : IZestSiteCatalog
{
    private readonly IReadOnlyList<ZestSite> _sites;
    private readonly Dictionary<string, ZestSite> _byId;
    private readonly Dictionary<string, ZestSite> _byHost;

    public StubZestSiteCatalog()
    {
        var primary = new ZestSite(
            id: "default",
            name: "Zest Default",
            defaultCultureName: "tr-TR",
            hostName: null,
            isDefault: true);

        // Hostname smoke — gerçek multi-tenant shell değil
        var demo = new ZestSite(
            id: "demo",
            name: "Zest Demo",
            defaultCultureName: "en-US",
            hostName: "demo.localhost",
            isDefault: false);

        _sites = [primary, demo];
        DefaultSite = primary;

        _byId = new Dictionary<string, ZestSite>(StringComparer.OrdinalIgnoreCase);
        _byHost = new Dictionary<string, ZestSite>(StringComparer.OrdinalIgnoreCase);
        foreach (var site in _sites)
        {
            _byId[site.Id] = site;
            if (site.HostName is not null)
                _byHost[site.HostName] = site;
        }
    }

    public IReadOnlyList<ZestSite> Sites => _sites;

    public ZestSite DefaultSite { get; }

    public ZestSite? FindById(string? id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return null;

        return _byId.TryGetValue(id.Trim(), out var site) ? site : null;
    }

    public ZestSite? FindByHost(string? hostName)
    {
        var normalized = NormalizeHost(hostName);
        if (normalized is null)
            return null;

        return _byHost.TryGetValue(normalized, out var site) ? site : null;
    }

    internal static string? NormalizeHost(string? hostName)
    {
        if (string.IsNullOrWhiteSpace(hostName))
            return null;

        var host = hostName.Trim().ToLowerInvariant();
        var colon = host.IndexOf(':');
        if (colon > 0)
            host = host[..colon];

        return string.IsNullOrWhiteSpace(host) ? null : host;
    }
}
