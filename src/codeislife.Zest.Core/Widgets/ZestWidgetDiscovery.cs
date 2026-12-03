using System.Reflection;

namespace codeislife.Zest.Core.Widgets;

/// <summary>
/// Assembly tarayarak <see cref="IWidgetRenderingStrategy"/> uygulamalarını keşfeder.
/// </summary>
public static class ZestWidgetDiscovery
{
    public static IReadOnlyList<Type> DiscoverStrategyTypes(params Assembly[] assemblies)
    {
        ArgumentNullException.ThrowIfNull(assemblies);
        var results = new List<Type>();
        foreach (var assembly in assemblies)
        {
            ArgumentNullException.ThrowIfNull(assembly);
            foreach (var type in assembly.GetTypes())
            {
                if (!typeof(IWidgetRenderingStrategy).IsAssignableFrom(type))
                    continue;
                if (type.IsAbstract || type.IsInterface || type.IsGenericTypeDefinition)
                    continue;
                if (type.GetConstructor(Type.EmptyTypes) is null)
                    continue;

                results.Add(type);
            }
        }

        return results;
    }

    public static IReadOnlyList<IWidgetRenderingStrategy> CreateStrategies(params Assembly[] assemblies)
    {
        var types = DiscoverStrategyTypes(assemblies);
        var strategies = new List<IWidgetRenderingStrategy>(types.Count);
        foreach (var type in types)
        {
            strategies.Add((IWidgetRenderingStrategy)Activator.CreateInstance(type)!);
        }

        return strategies;
    }
}
