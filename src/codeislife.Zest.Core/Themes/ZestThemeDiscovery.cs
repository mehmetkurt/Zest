using System.Reflection;

namespace codeislife.Zest.Core.Themes;

/// <summary>
/// Assembly tarayarak <see cref="IZestTheme"/> uygulamalarını keşfeder.
/// </summary>
public static class ZestThemeDiscovery
{
    public static IReadOnlyList<Type> DiscoverThemeTypes(params Assembly[] assemblies)
    {
        ArgumentNullException.ThrowIfNull(assemblies);
        var results = new List<Type>();
        foreach (var assembly in assemblies)
        {
            ArgumentNullException.ThrowIfNull(assembly);
            foreach (var type in assembly.GetTypes())
            {
                if (!typeof(IZestTheme).IsAssignableFrom(type))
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
}
