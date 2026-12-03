namespace codeislife.Zest.Core.Forms;

/// <summary>
/// Forms Notify overlay kalıcılığı — Admin kaydet → runtime oku (restart-free).
/// Yoksa <c>Zest:Forms:Notify</c> appsettings baseline.
/// </summary>
public interface IZestFormsNotifySettingsStore
{
    /// <summary>Kayıtlı overlay; yoksa <c>null</c> (appsettings).</summary>
    ZestFormsNotifyOptions? GetOverlay();

    /// <summary>Overlay upsert (tam belge).</summary>
    void SaveOverlay(ZestFormsNotifyOptions overlay);
}
