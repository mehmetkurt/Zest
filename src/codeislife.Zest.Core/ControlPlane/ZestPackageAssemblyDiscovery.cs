using System.Reflection;
using System.Runtime.Loader;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Widgets;
using Microsoft.Extensions.Configuration;

namespace codeislife.Zest.Core.ControlPlane;

/// <summary>
/// Convention + klasör taraması ile paket assembly keşfi.
/// Sabit <c>typeof</c> listesi drift’ini bitirir; Admin/Public aynı API.
/// </summary>
public static class ZestPackageAssemblyDiscovery
{
    /// <summary>
    /// Yapılandırma + content root ile keşfet.
    /// </summary>
    public static ZestDiscoveredPackageAssemblies Discover(
        IConfiguration? configuration,
        string? contentRootPath = null)
    {
        var options = configuration?
            .GetSection(ZestPackageDiscoveryOptions.SectionName)
            .Get<ZestPackageDiscoveryOptions>()
            ?? new ZestPackageDiscoveryOptions();
        return Discover(options, contentRootPath);
    }

    /// <summary>
    /// Options ile keşfet (test / açık host wiring).
    /// </summary>
    public static ZestDiscoveredPackageAssemblies Discover(
        ZestPackageDiscoveryOptions options,
        string? contentRootPath = null)
    {
        ArgumentNullException.ThrowIfNull(options);

        var features = new Dictionary<string, Assembly>(StringComparer.OrdinalIgnoreCase);
        var widgets = new Dictionary<string, Assembly>(StringComparer.OrdinalIgnoreCase);
        var themes = new Dictionary<string, Assembly>(StringComparer.OrdinalIgnoreCase);

        foreach (var root in ResolveScanRoots(options, contentRootPath))
        {
            if (!Directory.Exists(root))
                continue;

            // BaseDirectory: düz tarama. plugins/: alt klasör (paket başına klasör) destekle.
            var recursive = IsPluginRoot(root, options, contentRootPath);
            ScanDirectory(root, options, features, widgets, themes, recursive);
        }

        return new ZestDiscoveredPackageAssemblies
        {
            Features = features.Values.OrderBy(a => a.GetName().Name, StringComparer.OrdinalIgnoreCase).ToArray(),
            Widgets = widgets.Values.OrderBy(a => a.GetName().Name, StringComparer.OrdinalIgnoreCase).ToArray(),
            Themes = themes.Values.OrderBy(a => a.GetName().Name, StringComparer.OrdinalIgnoreCase).ToArray()
        };
    }

    private static IEnumerable<string> ResolveScanRoots(
        ZestPackageDiscoveryOptions options,
        string? contentRootPath)
    {
        var roots = new List<string>();
        if (options.IncludeBaseDirectory)
            roots.Add(AppContext.BaseDirectory);

        foreach (var raw in options.PluginDirectories ?? [])
        {
            if (string.IsNullOrWhiteSpace(raw))
                continue;

            var path = Path.IsPathRooted(raw)
                ? raw
                : Path.GetFullPath(Path.Combine(
                    string.IsNullOrWhiteSpace(contentRootPath)
                        ? AppContext.BaseDirectory
                        : contentRootPath,
                    raw));

            if (!roots.Contains(path, StringComparer.OrdinalIgnoreCase))
                roots.Add(path);
        }

        return roots;
    }

    private static bool IsPluginRoot(
        string root,
        ZestPackageDiscoveryOptions options,
        string? contentRootPath)
    {
        foreach (var raw in options.PluginDirectories ?? [])
        {
            if (string.IsNullOrWhiteSpace(raw))
                continue;
            var path = Path.IsPathRooted(raw)
                ? raw
                : Path.GetFullPath(Path.Combine(
                    string.IsNullOrWhiteSpace(contentRootPath)
                        ? AppContext.BaseDirectory
                        : contentRootPath,
                    raw));
            if (string.Equals(path, root, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private static void ScanDirectory(
        string root,
        ZestPackageDiscoveryOptions options,
        Dictionary<string, Assembly> features,
        Dictionary<string, Assembly> widgets,
        Dictionary<string, Assembly> themes,
        bool recursive)
    {
        var option = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
        foreach (var dll in Directory.EnumerateFiles(root, "codeislife.Zest.*.dll", option))
        {
            var fileName = Path.GetFileNameWithoutExtension(dll);
            if (fileName.StartsWith(options.ModuleNamePrefix, StringComparison.OrdinalIgnoreCase))
            {
                TryAdd(dll, features, HasFeatureContract);
                continue;
            }

            if (fileName.StartsWith(options.WidgetNamePrefix, StringComparison.OrdinalIgnoreCase))
            {
                TryAdd(dll, widgets, HasWidgetContract);
                continue;
            }

            if (fileName.StartsWith(options.ThemeNamePrefix, StringComparison.OrdinalIgnoreCase))
            {
                TryAdd(dll, themes, HasThemeContract);
            }
        }
    }

    private static void TryAdd(
        string dllPath,
        Dictionary<string, Assembly> bucket,
        Func<Assembly, bool> predicate)
    {
        var fullPath = Path.GetFullPath(dllPath);
        try
        {
            var assembly = LoadAssembly(fullPath);
            var key = assembly.GetName().Name ?? fullPath;
            if (bucket.ContainsKey(key))
                return;
            if (!predicate(assembly))
                return;
            bucket[key] = assembly;
        }
        catch (Exception)
        {
            // Bozuk / uyumsuz DLL — keşfi düşürme; Catalog’a girmez.
        }
    }

    private static Assembly LoadAssembly(string fullPath)
    {
        var assemblyName = AssemblyName.GetAssemblyName(fullPath);
        foreach (var loaded in AssemblyLoadContext.Default.Assemblies)
        {
            var loadedName = loaded.GetName();
            if (string.Equals(loadedName.Name, assemblyName.Name, StringComparison.OrdinalIgnoreCase))
                return loaded;
        }

        // BaseDirectory ProjectReference çıktıları → Default ALC.
        var baseDir = Path.GetFullPath(AppContext.BaseDirectory)
            .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var dllDir = Path.GetFullPath(Path.GetDirectoryName(fullPath)!)
            .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

        if (string.Equals(baseDir, dllDir, StringComparison.OrdinalIgnoreCase)
            || dllDir.StartsWith(baseDir + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        {
            return AssemblyLoadContext.Default.LoadFromAssemblyPath(fullPath);
        }

        // plugins/ (veya ContentRoot dışı) → dedicated non-collectible context.
        var alc = new ZestPluginLoadContext(fullPath);
        return alc.LoadFromAssemblyPath(fullPath);
    }

    private static bool HasFeatureContract(Assembly assembly)
        => SafeGetTypes(assembly).Any(t =>
            typeof(IZestFeature).IsAssignableFrom(t)
            && t is { IsAbstract: false, IsInterface: false }
            && t.GetConstructor(Type.EmptyTypes) is not null);

    private static bool HasWidgetContract(Assembly assembly)
        => SafeGetTypes(assembly).Any(t =>
            typeof(IWidgetRenderingStrategy).IsAssignableFrom(t)
            && t is { IsAbstract: false, IsInterface: false }
            && t.GetConstructor(Type.EmptyTypes) is not null);

    private static bool HasThemeContract(Assembly assembly)
        => SafeGetTypes(assembly).Any(t =>
            typeof(IZestTheme).IsAssignableFrom(t)
            && t is { IsAbstract: false, IsInterface: false }
            && t.GetConstructor(Type.EmptyTypes) is not null);

    private static IEnumerable<Type> SafeGetTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            return ex.Types.Where(t => t is not null)!;
        }
    }
}
