namespace codeislife.Zest.Core.Media;

/// <summary>
/// Alt-eksik görsel envanteri + publish-time soft/hard tavsiye (Phase 8 madde 8).
/// S3 / auto-caption OUT.
/// </summary>
public interface IMediaAltInventory
{
    /// <summary>Yalnızca görseller — alt boş olanlar (PDF/video yok).</summary>
    Task<IReadOnlyList<MediaAssetDocument>> ListMissingAltAsync(
        CancellationToken cancellationToken = default);

    Task<MediaAltPublishAdvice> AdvisePublishAsync(CancellationToken cancellationToken = default);
}

/// <summary>Publish öncesi alt envanter sonucu.</summary>
public sealed class MediaAltPublishAdvice
{
    public static MediaAltPublishAdvice Ok { get; } = new() { MissingCount = 0 };

    public required int MissingCount { get; init; }

    /// <summary><c>BlockPublishOnMissingAlt</c> ve eksik &gt; 0.</summary>
    public bool ShouldBlock { get; init; }

    public string? Message { get; init; }

    public string InventoryPath { get; init; } = "/admin/media?altMissing=1";
}
