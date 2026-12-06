using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.ControlPlane;

/// <summary>
/// Immutable release kaydı — zero-downtime §11.3 hizası (modules + widgets + checksum).
/// Process Blue-Green birincil; in-process hot-swap OUT.
/// </summary>
public sealed class ZestReleaseManifest
{
    [JsonPropertyName("releaseId")]
    public required string ReleaseId { get; init; }

    [JsonPropertyName("hostVersion")]
    public required string HostVersion { get; init; }

    [JsonPropertyName("contractsVersion")]
    public string ContractsVersion { get; init; } = "0.1.0";

    [JsonPropertyName("requiredSchemaVersion")]
    public string? RequiredSchemaVersion { get; init; }

    /// <summary>Expand–Migrate–Contract aşaması (ZD-EMC). Yoksa EMC checklist atlanır.</summary>
    [JsonPropertyName("schemaPhase")]
    public ZestSchemaPhase SchemaPhase { get; init; } = ZestSchemaPhase.None;

    [JsonPropertyName("checksum")]
    public string? Checksum { get; init; }

    [JsonPropertyName("modules")]
    public IReadOnlyList<ZestReleasePackagePin> Modules { get; init; } = [];

    [JsonPropertyName("widgets")]
    public IReadOnlyList<ZestReleasePackagePin> Widgets { get; init; } = [];
}

/// <summary>Release içindeki paket pin’i.</summary>
public sealed class ZestReleasePackagePin
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("version")]
    public required string Version { get; init; }

    [JsonPropertyName("entryAssembly")]
    public string? EntryAssembly { get; init; }

    [JsonPropertyName("minimumHostVersion")]
    public string? MinimumHostVersion { get; init; }

    [JsonPropertyName("dependencies")]
    public IReadOnlyList<string> Dependencies { get; init; } = [];
}
