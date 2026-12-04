namespace codeislife.Zest.Core.Installation;

/// <summary>
/// Probe sonucu — JSON API / setup UI.
/// </summary>
public sealed class ZestInstallationProbeResult
{
    public bool Ok { get; init; }
    public string? PersistenceProvider { get; init; }
    public bool PersistenceOk { get; init; }
    public string? PersistenceMessage { get; init; }
    public bool IdentityChecked { get; init; }
    public bool? IdentityOk { get; init; }
    public string? IdentityMessage { get; init; }
    public bool IdentityLooksLikeMongo { get; init; }
    public IReadOnlyList<string> Errors { get; init; } = [];
}
