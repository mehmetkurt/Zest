namespace codeislife.Zest.Core.Canvas;

/// <summary>
/// PreviewHub üzerinden Admin editor → preview viewport’a giden draft anlık görüntüsü.
/// Save ≠ Publish; bu gövde yalnızca draft senkronudur, live yayını değildir.
/// </summary>
public sealed class PreviewDraftSnapshot
{
    public required string DraftToken { get; init; }
    public required string PageId { get; init; }
    public List<CanvasRow> Rows { get; init; } = [];
    public DateTimeOffset UpdatedAtUtc { get; init; }
    public string? ConnectionId { get; init; }
}
