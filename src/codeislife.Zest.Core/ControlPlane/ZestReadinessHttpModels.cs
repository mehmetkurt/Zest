namespace codeislife.Zest.Core.ControlPlane;

/// <summary>Proxy/LB için sade ready/not-ready gövdesi (CPH-R1 — 503 hassas detay yok).</summary>
public sealed record ZestReadinessPublicResponse(
    string Status,
    string? Reason = null);

/// <summary>Public response yardımcıları.</summary>
public static class ZestReadinessHttp
{
    public static ZestReadinessPublicResponse Ok() => new("ready");

    public static ZestReadinessPublicResponse NotReady(string? reason = null) =>
        new("not-ready", string.IsNullOrWhiteSpace(reason) ? "not ready" : Truncate(reason!));

    private static string Truncate(string value) =>
        value.Length <= 120 ? value : value[..117] + "...";
}
