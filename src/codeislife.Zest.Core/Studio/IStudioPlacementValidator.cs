using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Core.Studio;

/// <summary>Studio drop / palette yerleşim doğrulaması.</summary>
public interface IStudioPlacementValidator
{
    bool AllowsArea(ZestWidgetManifest? manifest, string area);

    bool AllowsParent(ZestWidgetManifest? manifest, string? parentWidgetType);

    /// <summary>Area × parent kuralları; ihlalde false.</summary>
    bool CanDrop(ZestWidgetManifest? manifest, string area, string? parentWidgetType);
}

/// <summary>Varsayılan politika — <see cref="ZestWidgetPlacement"/> delegasyonu.</summary>
public sealed class StudioDropPolicy : IStudioPlacementValidator
{
    public bool AllowsArea(ZestWidgetManifest? manifest, string area) =>
        ZestWidgetPlacement.AllowsArea(manifest, area);

    public bool AllowsParent(ZestWidgetManifest? manifest, string? parentWidgetType) =>
        ZestWidgetPlacement.AllowsParent(manifest, parentWidgetType);

    public bool CanDrop(ZestWidgetManifest? manifest, string area, string? parentWidgetType) =>
        AllowsArea(manifest, area) && AllowsParent(manifest, parentWidgetType);
}
