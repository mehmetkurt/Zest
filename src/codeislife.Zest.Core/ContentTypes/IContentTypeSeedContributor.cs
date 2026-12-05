namespace codeislife.Zest.Core.ContentTypes;

/// <summary>
/// Headless content-type seed contribution — Feature paketleri sistem CT şemalarını kaydeder.
/// Core layout / Infrastructure ürün varsayımı yok; menü/help contributor kalıbı.
/// </summary>
public interface IContentTypeSeedContributor
{
    /// <summary>Katkı sırası (düşük önce).</summary>
    int Order => 0;

    /// <summary>Kaydedilecek tip şemaları (alias benzersiz; Ensure merge).</summary>
    IReadOnlyList<ContentTypeSeedDefinition> ContributeSeeds();
}
