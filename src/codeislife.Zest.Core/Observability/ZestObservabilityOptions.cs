namespace codeislife.Zest.Core.Observability;

/// <summary>
/// Observability iskelet (CPH-O1). Yapılandırma: <c>Zest:Observability</c>.
/// </summary>
public sealed class ZestObservabilityOptions
{
    public const string SectionName = "Zest:Observability";

    /// <summary>Log scope / release etiketi (Blue-Green slot release id).</summary>
    public string ReleaseId { get; set; } = "dev";

    /// <summary>Slot adı (blue/green/admin/public) — log scope.</summary>
    public string Slot { get; set; } = "";
}
