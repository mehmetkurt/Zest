namespace codeislife.Zest.Core.Features;

/// <summary>
/// Ödeme Feature alt tipi — sağlayıcı kimliği + yetenek bayrakları (headless).
/// Canlı gateway credential zorunlu değil; cart/marketplace OUT.
/// </summary>
public interface IZestPaymentModule : IZestFeature
{
    /// <summary>Benzersiz sağlayıcı anahtarı (ör. <c>stub</c>, <c>iyzico</c>).</summary>
    string ProviderId { get; }

    /// <summary>Görünen ad (Admin).</summary>
    string DisplayName { get; }

    /// <summary>Kart / havale / kapıda vb. yetenek etiketleri (serbest string).</summary>
    IReadOnlyList<string> Capabilities { get; }
}
