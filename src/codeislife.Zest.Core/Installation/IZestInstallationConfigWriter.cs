namespace codeislife.Zest.Core.Installation;

/// <summary>
/// Installation config overlay yazar + marker <c>pending-restart</c>.
/// Self-restart OUT — operatör process recycle eder.
/// </summary>
public interface IZestInstallationConfigWriter
{
    /// <summary>Çözülmüş overlay dosya yolu.</summary>
    string OverlayPath { get; }

    /// <summary>
    /// <c>appsettings.Installation.json</c> yazar ve marker’ı <c>pending-restart</c> yapar.
    /// Geçersiz istek → <see cref="InvalidOperationException"/>.
    /// </summary>
    Task<ZestInstallationMarker> WritePendingRestartAsync(
        ZestInstallationWriteRequest request,
        CancellationToken cancellationToken = default);
}
