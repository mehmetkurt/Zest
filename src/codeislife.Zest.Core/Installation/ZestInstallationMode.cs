namespace codeislife.Zest.Core.Installation;

/// <summary>
/// Installation akış modu — <c>Zest:Installation:Mode</c>.
/// </summary>
public enum ZestInstallationMode
{
    /// <summary>
    /// Marker yoksa first-run gate / wizard (sonraki fazlar).
    /// Bugün salt okuma teşhis; yazma yok.
    /// </summary>
    Interactive = 0,

    /// <summary>
    /// Env/appsettings yeterli sayılır; gate kapalı (veya yalnızca teşhis).
    /// Preconfigured bootstrap sonraki faz.
    /// </summary>
    Preconfigured = 1
}
