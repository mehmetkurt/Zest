namespace codeislife.Zest.Core.Features;

/// <summary>
/// <c>zest.module.json</c> karşılığı — Feature keşif / uyumluluk sözleşmesi.
/// </summary>
public sealed class ZestModuleManifest
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Version { get; init; }
    public string RequiresZest { get; init; } = ">=0.1.0";
    public IReadOnlyList<string> Dependencies { get; init; } = [];
    public string? Description { get; init; }
}
