using System.Text.Json.Serialization;
using codeislife.Zest.Core.Admin;
using codeislife.Zest.Core.Assets;

namespace codeislife.Zest.Core.Features;

/// <summary>
/// <c>zest.module.json</c> karşılığı — Feature keşif / uyumluluk sözleşmesi.
/// Opsiyonel <see cref="AdminMenu"/> — headless Admin nav contribution.
/// Opsiyonel <see cref="Assets"/> — ortak asset sözleşmesi (admin|public|both).
/// </summary>
public sealed class ZestModuleManifest
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonPropertyName("version")]
    public required string Version { get; init; }

    [JsonPropertyName("requiresZest")]
    public string RequiresZest { get; init; } = ">=0.1.0";

    [JsonPropertyName("dependencies")]
    public IReadOnlyList<string> Dependencies { get; init; } = [];

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Alt tip: <c>base</c> (varsayılan) · <c>payment</c> · <c>widget</c>.
    /// Theme Feature değildir.
    /// </summary>
    [JsonPropertyName("kind")]
    public string Kind { get; init; } = ZestModuleKinds.Base;

    /// <summary>Admin sidebar katkıları — shell hard-code yerine modül kaydı.</summary>
    [JsonPropertyName("adminMenu")]
    public IReadOnlyList<ZestAdminMenuItem> AdminMenu { get; init; } = [];

    /// <summary>
    /// Paket static asset’leri — <c>wwwroot</c> göreli path + surface/kind/order.
    /// Bilinmeyen kind güvenli skip.
    /// </summary>
    [JsonPropertyName("assets")]
    [JsonConverter(typeof(ZestAssetDocumentListConverter))]
    public IReadOnlyList<ZestAssetDocument> Assets { get; init; } = [];

    /// <summary>Parse edilmiş <see cref="Kind"/>.</summary>
    [JsonIgnore]
    public ZestModuleKind KindEnum => ZestModuleKinds.Parse(Kind);
}
