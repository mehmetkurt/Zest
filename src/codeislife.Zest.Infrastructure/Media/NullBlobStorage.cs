using codeislife.Zest.Core.Media;

namespace codeislife.Zest.Infrastructure.Media;

/// <summary>No-op blob storage — test / kapalı senaryolar.</summary>
public sealed class NullBlobStorage : IBlobStorage
{
    public Task<bool> ExistsAsync(string path, CancellationToken cancellationToken = default)
        => Task.FromResult(false);

    public Task WriteAsync(string path, Stream content, CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    public Task<Stream?> OpenReadAsync(string path, CancellationToken cancellationToken = default)
        => Task.FromResult<Stream?>(null);

    public Task DeleteAsync(string path, CancellationToken cancellationToken = default)
        => Task.CompletedTask;
}
