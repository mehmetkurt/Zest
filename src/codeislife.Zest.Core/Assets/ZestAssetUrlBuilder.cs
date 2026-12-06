namespace codeislife.Zest.Core.Assets;

/// <inheritdoc cref="IZestAssetUrlBuilder" />
public sealed class ZestAssetUrlBuilder : IZestAssetUrlBuilder
{
    /// <inheritdoc />
    public string BuildUrl(string assemblyName, string path, string? manifestVersion)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        string url;
        if (path.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith('/'))
        {
            url = path;
        }
        else
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(assemblyName);
            url = ZestAssetConventions.BuildStaticWebAssetUrl(assemblyName, path);
        }

        return ZestAssetConventions.AppendVersionQuery(url, manifestVersion);
    }
}
