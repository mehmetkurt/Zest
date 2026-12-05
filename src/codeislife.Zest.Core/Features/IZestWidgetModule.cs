namespace codeislife.Zest.Core.Features;

/// <summary>
/// Widget Feature alt tipi — <see cref="IZestFeature"/> yaşam döngüsü +
/// <see cref="Widgets.IWidgetRenderingStrategy"/> DI contribution.
/// Ayrı <c>Widgets/*</c> paketleri coexist; marketplace OUT.
/// </summary>
public interface IZestWidgetModule : IZestFeature;
