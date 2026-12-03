namespace codeislife.Zest.Core.Widgets;

/// <summary>
/// Kayıtlı <see cref="IWidgetRenderingStrategy"/> çözümleyici — tip → strategy.
/// Marketplace / store yok.
/// </summary>
public interface IWidgetStrategyRegistry
{
    IReadOnlyList<IWidgetRenderingStrategy> Strategies { get; }

    IWidgetRenderingStrategy? GetStrategy(string widgetType);

    /// <summary>Kayıtlı tüm tip kimlikleri.</summary>
    IReadOnlyList<string> Types { get; }
}
