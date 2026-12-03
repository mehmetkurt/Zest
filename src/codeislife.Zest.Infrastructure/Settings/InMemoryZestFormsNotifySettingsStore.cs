using codeislife.Zest.Core.Forms;

namespace codeislife.Zest.Infrastructure.Settings;

/// <summary>Bellek Forms Notify overlay — test / EF öncesi fallback.</summary>
public sealed class InMemoryZestFormsNotifySettingsStore : IZestFormsNotifySettingsStore
{
    private readonly object _gate = new();
    private ZestFormsNotifyOptions? _overlay;

    public ZestFormsNotifyOptions? GetOverlay()
    {
        lock (_gate)
            return _overlay?.Clone();
    }

    public void SaveOverlay(ZestFormsNotifyOptions overlay)
    {
        ArgumentNullException.ThrowIfNull(overlay);
        lock (_gate)
            _overlay = overlay.Clone();
    }
}
