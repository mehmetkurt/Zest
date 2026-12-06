using codeislife.Zest.Core.Features;

namespace codeislife.Zest.Core.Studio;

/// <summary>
/// Studio island mount kararı — Feature yok veya deaktif → düz designer (fallback).
/// <see cref="IZestFeatureRegistry.IsActivated"/> kayıtlı olmayan id için fırlatır; bu yardımcı güvenlidir.
/// </summary>
public static class ZestStudioAvailability
{
    /// <summary>Manifest id — <c>zest.module.json</c> ile aynı.</summary>
    public const string FeatureId = "Zest.Studio";

    /// <summary>
    /// Admin <c>data-studio="1"</c> için true. Kayıt yok / deaktif → false (fallback).
    /// Aynı draft API; Feature kaldırılınca belge bozulmaz.
    /// </summary>
    public static bool IsMountEnabled(IZestFeatureRegistry features)
    {
        ArgumentNullException.ThrowIfNull(features);
        if (features.GetFeature(FeatureId) is null)
            return false;

        return features.IsActivated(FeatureId);
    }
}
