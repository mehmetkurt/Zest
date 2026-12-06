using codeislife.Zest.Core.Features;

namespace codeislife.Zest.Core.ControlPlane;

/// <summary>
/// Control Plane facade — Catalog + Registry + Lifecycle okuma.
/// Asset upstream CP4 · Release/preflight CP6 · Readiness CP7; mevcut Feature/Widget API bozulmaz.
/// Process Blue-Green birincil; in-process hot-swap OUT.
/// </summary>
public interface IZestPackageControlPlane : IZestPackageCatalog
{
    /// <summary>
    /// Module: Activated|Draining (live) · Widget: kayıtlı ve enablement açık · Theme: aktif tema.
    /// Bilinmeyen id → <c>false</c>.
    /// </summary>
    bool IsActive(string id);

    /// <summary>Module yaşam döngüsü durumu; module değilse veya yoksa <c>null</c>.</summary>
    ZestFeatureState? GetModuleState(string id);

    /// <summary>Module Draining mi?</summary>
    bool IsDraining(string id);

    /// <summary>Catalog sürümü; yoksa <c>null</c>.</summary>
    string? ActiveVersion(string id);

    /// <summary>
    /// Widget enablement köprüsü — store yoksa kayıtlı widget’lar etkin sayılır.
    /// Widget değilse / yoksa <c>false</c>.
    /// </summary>
    bool IsWidgetEnabled(string widgetType);
}
