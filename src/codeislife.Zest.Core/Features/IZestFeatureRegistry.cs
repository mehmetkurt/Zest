namespace codeislife.Zest.Core.Features;

/// <summary>
/// Kayıtlı Feature’lara ve yaşam döngüsü durumlarına salt-okunur erişim.
/// </summary>
public interface IZestFeatureRegistry
{
    /// <summary>Bağımlılık sırasına göre sıralı Feature listesi.</summary>
    IReadOnlyList<IZestFeature> Features { get; }

    IZestFeature? GetFeature(string featureId);

    ZestFeatureState GetState(string featureId);

    bool IsActivated(string featureId);

    /// <summary>Activated veya Draining — process hâlâ paketi taşıyor (asset/serve).</summary>
    bool IsLive(string featureId);
}
