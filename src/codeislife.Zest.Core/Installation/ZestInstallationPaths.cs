namespace codeislife.Zest.Core.Installation;

/// <summary>
/// Installation DataDir / overlay / marker path çözümleyici (D2 + D6).
/// </summary>
public static class ZestInstallationPaths
{
    /// <summary>
    /// Paylaşılan data dir — göreli ise <paramref name="contentRoot"/> altına çözülür.
    /// </summary>
    public static string ResolveDataDir(string? dataDir, string contentRoot)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentRoot);
        var configured = string.IsNullOrWhiteSpace(dataDir)
            ? ZestInstallationOptions.DefaultDataDir
            : dataDir.Trim();

        return Path.IsPathRooted(configured)
            ? Path.GetFullPath(configured)
            : Path.GetFullPath(Path.Combine(contentRoot, configured));
    }

    /// <summary>Marker path — mutlak ise olduğu gibi; göreli → DataDir.</summary>
    public static string ResolveMarkerPath(ZestInstallationOptions options, string contentRoot)
    {
        ArgumentNullException.ThrowIfNull(options);
        var name = string.IsNullOrWhiteSpace(options.StatePath)
            ? "zest-installation.json"
            : options.StatePath.Trim();

        if (Path.IsPathRooted(name))
            return Path.GetFullPath(name);

        var dataDir = ResolveDataDir(options.DataDir, contentRoot);
        return Path.GetFullPath(Path.Combine(dataDir, name));
    }

    /// <summary>Overlay path — mutlak ise olduğu gibi; göreli → DataDir.</summary>
    public static string ResolveOverlayPath(ZestInstallationOptions options, string contentRoot)
    {
        ArgumentNullException.ThrowIfNull(options);
        var name = string.IsNullOrWhiteSpace(options.OverlayFileName)
            ? ZestInstallationOptions.DefaultOverlayFileName
            : options.OverlayFileName.Trim();

        if (Path.IsPathRooted(name))
            return Path.GetFullPath(name);

        var dataDir = ResolveDataDir(options.DataDir, contentRoot);
        return Path.GetFullPath(Path.Combine(dataDir, name));
    }

    /// <summary>
    /// Host boot — config’ten overlay yolu (options henüz bind edilmeden).
    /// </summary>
    public static string ResolveOverlayPathFromConfiguration(
        string? dataDir,
        string? overlayFileName,
        string contentRoot)
    {
        var options = new ZestInstallationOptions
        {
            DataDir = string.IsNullOrWhiteSpace(dataDir)
                ? ZestInstallationOptions.DefaultDataDir
                : dataDir,
            OverlayFileName = string.IsNullOrWhiteSpace(overlayFileName)
                ? ZestInstallationOptions.DefaultOverlayFileName
                : overlayFileName
        };
        return ResolveOverlayPath(options, contentRoot);
    }
}
