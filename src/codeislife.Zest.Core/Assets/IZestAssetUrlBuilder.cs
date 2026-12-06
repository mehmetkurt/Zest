namespace codeislife.Zest.Core.Assets;

/// <summary>
/// Asset URL tek kaynağı — SWA <c>/_content/…</c> + version query; legacy mutlak/URL geçiş.
/// </summary>
public interface IZestAssetUrlBuilder
{
    /// <summary>
    /// wwwroot göreli path → SWA URL; <c>/</c> veya <c>http(s)</c> path olduğu gibi (+ opsiyonel <c>?v=</c>).
    /// </summary>
    string BuildUrl(string assemblyName, string path, string? manifestVersion);
}
