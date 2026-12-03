using System.Reflection;

namespace codeislife.Zest.Core.Features;

/// <summary>
/// Assembly tarayarak <see cref="IZestFeature"/> uygulamalarını keşfeder.
/// </summary>
public static class ZestFeatureDiscovery
{
    public static IReadOnlyList<Type> DiscoverFeatureTypes(params Assembly[] assemblies)
    {
        ArgumentNullException.ThrowIfNull(assemblies);
        var results = new List<Type>();
        foreach (var assembly in assemblies)
        {
            ArgumentNullException.ThrowIfNull(assembly);
            foreach (var type in assembly.GetTypes())
            {
                if (!typeof(IZestFeature).IsAssignableFrom(type))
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

    public static IReadOnlyList<IZestFeature> CreateFeatures(params Assembly[] assemblies)
    {
        var types = DiscoverFeatureTypes(assemblies);
        var features = new List<IZestFeature>(types.Count);
        foreach (var type in types)
        {
            features.Add((IZestFeature)Activator.CreateInstance(type)!);
        }

        return features;
    }
}
