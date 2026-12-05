namespace codeislife.Zest.Core.Features;

/// <summary>Headless sorgu — kind / subtype filtre.</summary>
public static class ZestFeatureRegistryExtensions
{
    public static ZestModuleKind GetKind(this IZestFeature feature)
    {
        ArgumentNullException.ThrowIfNull(feature);
        return feature.Manifest.KindEnum;
    }

    public static IReadOnlyList<IZestFeature> GetByKind(
        this IZestFeatureRegistry registry,
        ZestModuleKind kind)
    {
        ArgumentNullException.ThrowIfNull(registry);
        return registry.Features
            .Where(f => f.Manifest.KindEnum == kind)
            .ToArray();
    }

    public static IReadOnlyList<TFeature> OfType<TFeature>(this IZestFeatureRegistry registry)
        where TFeature : class, IZestFeature
    {
        ArgumentNullException.ThrowIfNull(registry);
        return registry.Features.OfType<TFeature>().ToArray();
    }

    public static IReadOnlyList<IZestPaymentModule> GetPaymentModules(this IZestFeatureRegistry registry)
        => registry.OfType<IZestPaymentModule>();

    public static IReadOnlyList<IZestWidgetModule> GetWidgetModules(this IZestFeatureRegistry registry)
        => registry.OfType<IZestWidgetModule>();

    public static IReadOnlyList<IZestBaseModule> GetBaseModules(this IZestFeatureRegistry registry)
        => registry.OfType<IZestBaseModule>();
}
