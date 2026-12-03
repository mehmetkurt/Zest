using codeislife.Zest.Core.Settings;

namespace codeislife.Zest.Infrastructure.Settings;

/// <summary>Bellek overlay — test / EF öncesi fallback.</summary>
public sealed class InMemoryZestSiteSettingsStore : IZestSiteSettingsStore
{
    private readonly object _gate = new();
    private ZestSiteSettingsOverlay? _overlay;

    public ZestSiteSettingsOverlay? GetOverlay()
    {
        lock (_gate)
            return _overlay;
    }

    public void SaveOverlay(ZestSiteSettingsOverlay overlay)
    {
        ArgumentNullException.ThrowIfNull(overlay);
        lock (_gate)
            _overlay = overlay;
    }
}
