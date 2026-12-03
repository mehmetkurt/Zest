namespace codeislife.Zest.Core.Sites;

/// <summary>Admin site kataloğu güncelleme girdisi — Id / IsDefault değiştirilemez.</summary>
public sealed class ZestSiteUpdateInput
{
    public string? Name { get; init; }

    /// <summary>Boş string → hostname temizlenir (catch-all / yalnızca Id).</summary>
    public string? HostName { get; init; }

    public string? DefaultCultureName { get; init; }
}
