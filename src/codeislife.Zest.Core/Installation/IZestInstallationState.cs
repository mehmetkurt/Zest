namespace codeislife.Zest.Core.Installation;

/// <summary>
/// Installation disk marker oku/yaz. Config overlay / wizard / gate sonraki fazlar.
/// </summary>
public interface IZestInstallationState
{
    /// <summary>Çözülmüş marker dosya yolu (teşhis).</summary>
    string ResolvedPath { get; }

    /// <summary>
    /// Marker yoksa <c>null</c>. Bozuk JSON fail-fast (InvalidOperationException).
    /// </summary>
    Task<ZestInstallationMarker?> ReadAsync(CancellationToken cancellationToken = default);

    /// <summary>Marker yazar (atomik temp + replace). Secret alanları yazılmaz.</summary>
    Task WriteAsync(ZestInstallationMarker marker, CancellationToken cancellationToken = default);

    /// <summary>
    /// Tamamlanmış kurulum var mı? Marker <see cref="ZestInstallationMarker.IsCompleted"/>.
    /// </summary>
    Task<bool> IsInstalledAsync(CancellationToken cancellationToken = default);
}
