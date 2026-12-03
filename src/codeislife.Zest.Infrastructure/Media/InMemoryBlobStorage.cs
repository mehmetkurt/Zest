using System.Collections.Concurrent;
using codeislife.Zest.Core.Media;

namespace codeislife.Zest.Infrastructure.Media;

/// <summary>In-memory blob store — birim test / stub; host varsayılanı <see cref="DiskBlobStorage"/>.</summary>
public sealed class InMemoryBlobStorage : IBlobStorage
{
    private readonly ConcurrentDictionary<string, byte[]> _blobs = new(StringComparer.Ordinal);

    public Task<bool> ExistsAsync(string path, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return Task.FromResult(_blobs.ContainsKey(Normalize(path)));
    }

    public async Task WriteAsync(string path, Stream content, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(content);

        using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
        _blobs[Normalize(path)] = buffer.ToArray();
    }

    public Task<Stream?> OpenReadAsync(string path, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        if (!_blobs.TryGetValue(Normalize(path), out var bytes))
            return Task.FromResult<Stream?>(null);

        return Task.FromResult<Stream?>(new MemoryStream(bytes, writable: false));
    }

    public Task DeleteAsync(string path, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        _blobs.TryRemove(Normalize(path), out _);
        return Task.CompletedTask;
    }

    private static string Normalize(string path) => path.Trim().Replace('\\', '/');
}
