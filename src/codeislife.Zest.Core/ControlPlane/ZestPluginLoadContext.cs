using System.Reflection;
using System.Runtime.Loader;

namespace codeislife.Zest.Core.ControlPlane;

/// <summary>
/// Plugin DLL yükleme bağlamı. <b>Non-collectible</b> — process restart birincil; in-process unload/hot-swap OUT.
/// Shared host sözleşmeleri (<c>codeislife.Zest.Core</c> vb.) Default ALC’den çözülür.
/// </summary>
public sealed class ZestPluginLoadContext : AssemblyLoadContext
{
    private readonly AssemblyDependencyResolver _resolver;

    public ZestPluginLoadContext(string pluginMainAssemblyPath)
        : base(name: $"zest-plugin:{Path.GetFileNameWithoutExtension(pluginMainAssemblyPath)}", isCollectible: false)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(pluginMainAssemblyPath);
        _resolver = new AssemblyDependencyResolver(pluginMainAssemblyPath);
    }

    protected override Assembly? Load(AssemblyName assemblyName)
    {
        ArgumentNullException.ThrowIfNull(assemblyName);

        // Host / shared contracts → Default context (tip kimliği tek olsun).
        if (IsSharedHostAssembly(assemblyName.Name))
            return null;

        var path = _resolver.ResolveAssemblyToPath(assemblyName);
        return path is null ? null : LoadFromAssemblyPath(path);
    }

    protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
    {
        var path = _resolver.ResolveUnmanagedDllToPath(unmanagedDllName);
        return path is null ? IntPtr.Zero : LoadUnmanagedDllFromPath(path);
    }

    public static bool IsSharedHostAssembly(string? name)
    {
        if (string.IsNullOrEmpty(name))
            return false;

        return name.Equals("codeislife.Zest.Core", StringComparison.OrdinalIgnoreCase)
               || name.Equals("codeislife.Zest.Domain", StringComparison.OrdinalIgnoreCase)
               || name.Equals("codeislife.Zest.Infrastructure", StringComparison.OrdinalIgnoreCase)
               || name.StartsWith("Microsoft.", StringComparison.OrdinalIgnoreCase)
               || name.StartsWith("System.", StringComparison.OrdinalIgnoreCase)
               || name.Equals("netstandard", StringComparison.OrdinalIgnoreCase);
    }
}
