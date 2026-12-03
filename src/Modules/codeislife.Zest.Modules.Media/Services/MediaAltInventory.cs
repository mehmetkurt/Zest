using codeislife.Zest.Core.Media;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Modules.Media.Services;

/// <summary>Kütüphane taraması — alt-eksik görseller; publish soft/hard tavsiye.</summary>
public sealed class MediaAltInventory(
    IMediaLibrary library,
    IOptions<ZestMediaOptions> options) : IMediaAltInventory
{
    public async Task<IReadOnlyList<MediaAssetDocument>> ListMissingAltAsync(
        CancellationToken cancellationToken = default)
    {
        var assets = await library.ListAsync(cancellationToken).ConfigureAwait(false);
        return assets.Where(a => a.AltMissing).ToList();
    }

    public async Task<MediaAltPublishAdvice> AdvisePublishAsync(
        CancellationToken cancellationToken = default)
    {
        var missing = await ListMissingAltAsync(cancellationToken).ConfigureAwait(false);
        if (missing.Count == 0)
            return MediaAltPublishAdvice.Ok;

        var block = options.Value.BlockPublishOnMissingAlt;
        var path = "/admin/media?altMissing=1";
        if (block)
        {
            return new MediaAltPublishAdvice
            {
                MissingCount = missing.Count,
                ShouldBlock = true,
                Message =
                    $"Yayın engellendi: {missing.Count} görselde alt metin eksik. Envanter: {path} (Zest:Media:BlockPublishOnMissingAlt).",
                InventoryPath = path
            };
        }

        return new MediaAltPublishAdvice
        {
            MissingCount = missing.Count,
            ShouldBlock = false,
            Message =
                $"{missing.Count} görselde alt metin eksik (envanter soft uyarı). Düzelt: {path}",
            InventoryPath = path
        };
    }
}
