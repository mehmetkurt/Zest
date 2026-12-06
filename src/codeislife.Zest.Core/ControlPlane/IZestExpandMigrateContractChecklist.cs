namespace codeislife.Zest.Core.ControlPlane;

/// <summary>Expand–Migrate–Contract checklist sonucu (ZD-EMC).</summary>
public sealed record ZestExpandMigrateContractResult(
    bool Passed,
    IReadOnlyList<string> Messages,
    IReadOnlyList<string> ChecklistItems);

/// <summary>
/// ZD §7 Expand–Migrate–Contract otomasyon/checklist.
/// Release preflight’a bağlanır; Contract varsayılan fail.
/// </summary>
public interface IZestExpandMigrateContractChecklist
{
    Task<ZestExpandMigrateContractResult> EvaluateAsync(
        ZestReleaseManifest manifest,
        CancellationToken cancellationToken = default);
}
