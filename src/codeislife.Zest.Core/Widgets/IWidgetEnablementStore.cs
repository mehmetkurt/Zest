namespace codeislife.Zest.Core.Widgets;

/// <summary>
/// Kayıtlı widget tiplerinin Admin enable/disable durumu (Feature Activate/Deactivate ruhu).
/// Marketplace / paket kaldırmaz; yalnızca yüzeyde kullanıma kapatır.
/// Public render zaten yerleştirilmiş widget’ı göstermeye devam edebilir — disable yeni atama/palette içindir.
/// </summary>
public interface IWidgetEnablementStore
{
    /// <summary>Varsayılan: kayıtlı tüm tipler etkin (disabled listesinde yoksa).</summary>
    bool IsEnabled(string widgetType);

    void SetEnabled(string widgetType, bool enabled);

    /// <summary>Devre dışı tip kimlikleri (küçük harf-duyarsız).</summary>
    IReadOnlyCollection<string> DisabledTypes { get; }
}
