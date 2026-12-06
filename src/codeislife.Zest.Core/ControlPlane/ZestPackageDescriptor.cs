using codeislife.Zest.Core.Assets;
using codeislife.Zest.Core.Features;

namespace codeislife.Zest.Core.ControlPlane;

/// <summary>
/// Keşfedilen paket özeti — module / widget / theme tek dilde.
/// Mevcut <c>zest.module.json</c> / <c>zest.widget.json</c> / <c>zest.theme.json</c> kaynaklarından türetilir.
/// </summary>
public sealed class ZestPackageDescriptor
{
    public required string Id { get; init; }

    public required ZestPackageKind Kind { get; init; }

    public required string Version { get; init; }

    public required string AssemblyName { get; init; }

    public string RequiresZest { get; init; } = ">=0.1.0";

    public IReadOnlyList<string> Dependencies { get; init; } = [];

    public IReadOnlyList<ZestAssetDocument> Assets { get; init; } = [];

    /// <summary>Görünen ad (module <c>name</c> · widget <c>label</c> · theme <c>name</c>).</summary>
    public string? DisplayName { get; init; }

    public string? Description { get; init; }

    /// <summary>Yalnız <see cref="ZestPackageKind.Module"/> — <c>base</c> / <c>payment</c> / <c>widget</c>.</summary>
    public ZestModuleKind? ModuleKind { get; init; }
}
