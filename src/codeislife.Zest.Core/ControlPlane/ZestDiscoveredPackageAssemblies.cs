using System.Reflection;

namespace codeislife.Zest.Core.ControlPlane;

/// <summary>
/// Startup keşfi sonucu — Admin/Public ortak; Control Plane Catalog’un assembly kaynağı.
/// </summary>
public sealed class ZestDiscoveredPackageAssemblies
{
    public required Assembly[] Features { get; init; }

    public required Assembly[] Widgets { get; init; }

    public required Assembly[] Themes { get; init; }
}
