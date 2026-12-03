using System.Collections.Concurrent;
using codeislife.Zest.Core.Localization;
using codeislife.Zest.Core.Sites;

namespace codeislife.Zest.Infrastructure.Sites;

/// <summary>
/// In-memory site kataloğu — varsayılan + demo.localhost; Admin edit destekli.
/// Çok müşteri / ayrı shell DB / Orchard Shell yok.
/// </summary>
public sealed class StubZestSiteCatalog : IZestSiteCatalog
{
    private readonly ConcurrentDictionary<string, ZestSite> _byId =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly object _gate = new();

    public StubZestSiteCatalog()
    {
        var primary = new ZestSite(
            id: "default",
            name: "Zest Default",
            defaultCultureName: "tr-TR",
            hostName: null,
            isDefault: true);

        var demo = new ZestSite(
            id: "demo",
            name: "Zest Demo",
            defaultCultureName: "en-US",
            hostName: "demo.localhost",
            isDefault: false);

        _byId[primary.Id] = primary;
        _byId[demo.Id] = demo;
        DefaultSite = primary;
    }

    public IReadOnlyList<ZestSite> Sites =>
        _byId.Values
            .OrderByDescending(s => s.IsDefault)
            .ThenBy(s => s.Id, StringComparer.OrdinalIgnoreCase)
            .ToArray();

    public ZestSite DefaultSite { get; private set; }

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

        return _byId.Values.FirstOrDefault(s =>
            s.HostName is not null
            && string.Equals(s.HostName, normalized, StringComparison.OrdinalIgnoreCase));
    }

    public bool TryUpdate(string id, ZestSiteUpdateInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (string.IsNullOrWhiteSpace(id))
            return false;

        var key = id.Trim();
        lock (_gate)
        {
            if (!_byId.TryGetValue(key, out var existing))
                return false;

            var name = string.IsNullOrWhiteSpace(input.Name)
                ? existing.Name
                : input.Name.Trim();

            var culture = string.IsNullOrWhiteSpace(input.DefaultCultureName)
                ? existing.DefaultCultureName
                : ZestCultureInfo.Normalize(input.DefaultCultureName);

            string? hostName;
            if (input.HostName is null)
                hostName = existing.HostName;
            else if (string.IsNullOrWhiteSpace(input.HostName))
                hostName = null;
            else
                hostName = NormalizeHost(input.HostName);

            if (hostName is not null)
            {
                var conflict = _byId.Values.FirstOrDefault(s =>
                    !string.Equals(s.Id, existing.Id, StringComparison.OrdinalIgnoreCase)
                    && s.HostName is not null
                    && string.Equals(s.HostName, hostName, StringComparison.OrdinalIgnoreCase));
                if (conflict is not null)
                {
                    throw new InvalidOperationException(
                        $"Hostname zaten kullanılıyor: {hostName} → site '{conflict.Id}'. " +
                        "Tek DB çok müşteri tuzağına girme — Orchard Shell OUT.");
                }
            }

            var updated = new ZestSite(
                existing.Id,
                name,
                culture,
                hostName,
                existing.IsDefault);

            _byId[existing.Id] = updated;
            if (updated.IsDefault)
                DefaultSite = updated;

            return true;
        }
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
