using codeislife.Zest.Core.Widgets;

namespace codeislife.Zest.Infrastructure.Widgets;

/// <summary>
/// Tip → <see cref="IWidgetRenderingStrategy"/> kaydı; marketplace yok.
/// </summary>
public sealed class ZestWidgetStrategyRegistry : IWidgetStrategyRegistry
{
    private readonly Dictionary<string, IWidgetRenderingStrategy> _byType =
        new(StringComparer.OrdinalIgnoreCase);

    public ZestWidgetStrategyRegistry(IEnumerable<IWidgetRenderingStrategy> strategies)
    {
        ArgumentNullException.ThrowIfNull(strategies);
        foreach (var strategy in strategies)
            Register(strategy);
    }

    public IReadOnlyList<IWidgetRenderingStrategy> Strategies => _byType.Values.ToArray();

    public IReadOnlyList<string> Types => _byType.Keys.OrderBy(k => k, StringComparer.OrdinalIgnoreCase).ToArray();

    public IWidgetRenderingStrategy? GetStrategy(string widgetType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(widgetType);
        return _byType.TryGetValue(widgetType, out var strategy) ? strategy : null;
    }

    public void Register(IWidgetRenderingStrategy strategy)
    {
        ArgumentNullException.ThrowIfNull(strategy);
        var type = strategy.WidgetType?.Trim()
                   ?? throw new InvalidOperationException("Widget strategy WidgetType boş olamaz.");
        if (string.IsNullOrWhiteSpace(type))
            throw new InvalidOperationException("Widget strategy WidgetType boş olamaz.");

        if (_byType.ContainsKey(type))
        {
            throw new InvalidOperationException(
                $"Widget strategy zaten kayıtlı: {type}");
        }

        _byType[type] = strategy;
    }
}
