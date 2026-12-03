namespace codeislife.Zest.Core.Canvas;

/// <summary>
/// Canvas pattern katalog sözleşmesi — FE island kayıtlarıyla id/label hizası.
/// Satır gövdesi FE’de; host yalnızca teşhis/iskelet. Marketplace store OUT.
/// </summary>
public interface IZestCanvasPatternCatalog
{
    IReadOnlyList<ZestCanvasPatternInfo> Patterns { get; }

    ZestCanvasPatternInfo? Find(string? id);
}

/// <summary>Pattern metadata — blueprint satırları FE <c>registerCanvasPattern</c>.</summary>
public sealed class ZestCanvasPatternInfo
{
    public required string Id { get; init; }
    public required string Label { get; init; }
    public string? Description { get; init; }
    public required string Source { get; init; }
}
