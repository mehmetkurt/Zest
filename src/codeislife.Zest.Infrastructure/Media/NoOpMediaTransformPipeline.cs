using codeislife.Zest.Core.Media;

namespace codeislife.Zest.Infrastructure.Media;

/// <summary>Transform kapalı — boş varyant listesi (test / fallback).</summary>
public sealed class NoOpMediaTransformPipeline : IMediaTransformPipeline
{
    public bool Supports(string contentType) => false;

    public Task<IReadOnlyList<MediaTransformResult>> GenerateAsync(
        Stream source,
        string contentType,
        IReadOnlyList<MediaVariantSpec>? specs = null,
        CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<MediaTransformResult>>([]);
}
