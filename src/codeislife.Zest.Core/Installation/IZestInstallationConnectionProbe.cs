namespace codeislife.Zest.Core.Installation;

/// <summary>
/// Persistence + Identity connection probe (Faz 4).
/// Restart öncesi fail-fast sürprizini azaltır.
/// </summary>
public interface IZestInstallationConnectionProbe
{
    /// <summary>
    /// Sqlite yol / Npgsql ping / Mongo ping + Identity CS mongo-vs-relational ayrımı.
    /// </summary>
    Task<ZestInstallationProbeResult> ProbeAsync(
        ZestInstallationProbeRequest request,
        CancellationToken cancellationToken = default);
}
