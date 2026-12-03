using System.Collections.Concurrent;
using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Infrastructure.Widgets;

/// <summary>
/// In-memory widget enable/disable — Feature Activate/Deactivate ruhu; marketplace yok.
/// Varsayılan: tüm kayıtlı tipler etkin.
/// </summary>
public sealed class InMemoryWidgetEnablementStore : IWidgetEnablementStore
{
    private readonly ConcurrentDictionary<string, byte> _disabled =
        new(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyCollection<string> DisabledTypes =>
        _disabled.Keys.OrderBy(k => k, StringComparer.OrdinalIgnoreCase).ToArray();

    public bool IsEnabled(string widgetType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(widgetType);
        return !_disabled.ContainsKey(widgetType.Trim());
    }

    public void SetEnabled(string widgetType, bool enabled)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(widgetType);
        var key = widgetType.Trim();

        if (enabled)
            _disabled.TryRemove(key, out _);
        else
            _disabled[key] = 0;
    }
}
