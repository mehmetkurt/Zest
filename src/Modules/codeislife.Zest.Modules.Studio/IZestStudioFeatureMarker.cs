namespace codeislife.Zest.Modules.Studio;

/// <summary>
/// Host/Admin’in Studio Feature DI kaydını ve aktifliğini görmesi için marker.
/// Yoksa düz designer (fallback) mount edilir.
/// </summary>
public interface IZestStudioFeatureMarker
{
    /// <summary>Feature lifecycle aktif mi.</summary>
    bool IsActive { get; }
}
