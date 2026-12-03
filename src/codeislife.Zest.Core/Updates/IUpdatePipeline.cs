namespace codeislife.Zest.Core.Updates;

/// <summary>
/// Update boru hattı: Preflight → Backup → Lock → Migrate → Verify.
/// Yalnızca manuel tetik; startup / kör self-update yok.
/// </summary>
public interface IUpdatePipeline
{
    Task<UpdatePipelineResult> RunAsync(
        UpdatePipelineRequest? request = null,
        CancellationToken cancellationToken = default);

    Task<UpdatePipelineStatus> GetStatusAsync(CancellationToken cancellationToken = default);
}
