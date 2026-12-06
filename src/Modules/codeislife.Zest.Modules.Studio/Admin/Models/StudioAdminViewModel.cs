namespace codeislife.Zest.Modules.Studio.Admin.Models;

/// <summary>Page Studio hub görünüm modeli.</summary>
public sealed class StudioAdminViewModel
{
    public required string FeatureId { get; init; }
    public required string FeatureName { get; init; }
    public required string Version { get; init; }
    public bool IsRegistered { get; init; }
    public bool IsActive { get; init; }
    public required string PagesUrl { get; init; }
    public required string CanvasPackage { get; init; }
    public required string CanvasVersion { get; init; }
}
