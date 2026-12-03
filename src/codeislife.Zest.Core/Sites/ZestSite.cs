namespace codeislife.Zest.Core.Sites;

/// <summary>
/// Site tanımı — hostname + varsayılan kültür. Tenant shell / çok müşteri DB değil.
/// </summary>
public sealed class ZestSite
{
    public ZestSite(
        string id,
        string name,
        string defaultCultureName,
        string? hostName = null,
        bool isDefault = false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(defaultCultureName);

        Id = id.Trim();
        Name = name.Trim();
        DefaultCultureName = Localization.ZestCultureInfo.Normalize(defaultCultureName);
        HostName = string.IsNullOrWhiteSpace(hostName) ? null : hostName.Trim().ToLowerInvariant();
        IsDefault = isDefault;
    }

    public string Id { get; }

    public string Name { get; }

    /// <summary>Hostname eşlemesi; <c>null</c> = catch-all / yalnızca Id ile.</summary>
    public string? HostName { get; }

    public string DefaultCultureName { get; }

    public bool IsDefault { get; }
}
