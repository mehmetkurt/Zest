namespace codeislife.Zest.Core.Themes;

/// <summary>
/// <c>zest.theme.json</c> karşılığı.
/// </summary>
public sealed class ZestThemeManifest
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Version { get; init; }
    public IReadOnlyList<string> Zones { get; init; } = ["Header", "Content", "Footer"];
}
