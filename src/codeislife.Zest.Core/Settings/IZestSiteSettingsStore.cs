namespace codeislife.Zest.Core.Settings;

/// <summary>
/// Site kimliği / chrome overlay kalıcılığı — Admin→Public, restart-free (ActiveTheme kalıbı).
/// </summary>
public interface IZestSiteSettingsStore
{
    /// <summary>Kayıtlı overlay; yoksa <c>null</c> (gömülü defaults).</summary>
    ZestSiteSettingsOverlay? GetOverlay();

    /// <summary>Overlay upsert.</summary>
    void SaveOverlay(ZestSiteSettingsOverlay overlay);
}
