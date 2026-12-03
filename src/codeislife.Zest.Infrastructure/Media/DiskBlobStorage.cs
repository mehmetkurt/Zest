using codeislife.Zest.Core.Media;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Infrastructure.Media;

/// <summary>
/// Dosya tabanlı blob store — original + transform varyant baytları diskte kalır (S3 yok).
/// </summary>
public sealed class DiskBlobStorage : IBlobStorage
{
    private readonly string _rootPath;
    private readonly object _rootGate = new();
    private bool _rootEnsured;

    public DiskBlobStorage(IOptions<ZestBlobStorageOptions> options)
        : this(options?.Value?.RootPath)
    {
    }

    public DiskBlobStorage(string? rootPath)
    {
        var configured = string.IsNullOrWhiteSpace(rootPath) ? "zest-blobs" : rootPath.Trim();
        _rootPath = Path.GetFullPath(configured);
    }

    /// <summary>Çözülmüş kök dizin (test / teşhis).</summary>
    public string RootPath => _rootPath;

    public Task<bool> ExistsAsync(string path, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var full = ResolveFullPath(path);
        return Task.FromResult(File.Exists(full));
    }

    public async Task WriteAsync(string path, Stream content, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        var full = ResolveFullPath(path);
        EnsureRootExists();

        var directory = Path.GetDirectoryName(full);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var temp = full + ".tmp-" + Guid.NewGuid().ToString("N");
        try
        {
            await using (var file = new FileStream(
                             temp,
                             FileMode.Create,
                             FileAccess.Write,
                             FileShare.None,
                             bufferSize: 64 * 1024,
                             options: FileOptions.Asynchronous | FileOptions.SequentialScan))
            {
                await content.CopyToAsync(file, cancellationToken).ConfigureAwait(false);
                await file.FlushAsync(cancellationToken).ConfigureAwait(false);
            }

            File.Move(temp, full, overwrite: true);
        }
        catch
        {
            TryDelete(temp);
            throw;
        }
    }

    public Task<Stream?> OpenReadAsync(string path, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var full = ResolveFullPath(path);
        if (!File.Exists(full))
            return Task.FromResult<Stream?>(null);

        Stream stream = new FileStream(
            full,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 64 * 1024,
            options: FileOptions.Asynchronous | FileOptions.SequentialScan);

        return Task.FromResult<Stream?>(stream);
    }

    public Task DeleteAsync(string path, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var full = ResolveFullPath(path);
        TryDelete(full);

        // Boş varyant / asset klasörlerini temizle (best-effort).
        TryPruneEmptyParents(full);
        return Task.CompletedTask;
    }

    private string ResolveFullPath(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        var relative = NormalizeRelative(path);
        var combined = Path.GetFullPath(Path.Combine(_rootPath, relative));

        var rootWithSep = _rootPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                          + Path.DirectorySeparatorChar;

        if (!combined.StartsWith(rootWithSep, StringComparison.OrdinalIgnoreCase)
            && !string.Equals(combined, _rootPath, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                $"Blob path kök dışına çıkamaz: '{path}'.",
                nameof(path));
        }

        return combined;
    }

    private static string NormalizeRelative(string path)
    {
        var normalized = path.Trim().Replace('\\', '/');
        while (normalized.StartsWith('/', StringComparison.Ordinal))
            normalized = normalized[1..];

        if (normalized.Length == 0)
            throw new ArgumentException("Blob path boş olamaz.", nameof(path));

        if (Path.IsPathRooted(normalized))
            throw new ArgumentException($"Blob path mutlak olamaz: '{path}'.", nameof(path));

        var segments = normalized.Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (segments.Length == 0)
            throw new ArgumentException("Blob path boş olamaz.", nameof(path));

        foreach (var segment in segments)
        {
            if (segment is "." or "..")
                throw new ArgumentException($"Blob path geçersiz segment içeriyor: '{path}'.", nameof(path));
        }

        return string.Join(Path.DirectorySeparatorChar, segments);
    }

    private void EnsureRootExists()
    {
        if (_rootEnsured)
            return;

        lock (_rootGate)
        {
            if (_rootEnsured)
                return;
            Directory.CreateDirectory(_rootPath);
            _rootEnsured = true;
        }
    }

    private static void TryDelete(string fullPath)
    {
        try
        {
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
        catch (IOException)
        {
            // best-effort
        }
        catch (UnauthorizedAccessException)
        {
            // best-effort
        }
    }

    private void TryPruneEmptyParents(string fullFilePath)
    {
        try
        {
            var dir = Path.GetDirectoryName(fullFilePath);
            while (!string.IsNullOrEmpty(dir)
                   && !string.Equals(dir, _rootPath, StringComparison.OrdinalIgnoreCase)
                   && dir.StartsWith(_rootPath, StringComparison.OrdinalIgnoreCase))
            {
                if (Directory.Exists(dir) && !Directory.EnumerateFileSystemEntries(dir).Any())
                {
                    Directory.Delete(dir);
                    dir = Path.GetDirectoryName(dir);
                    continue;
                }

                break;
            }
        }
        catch (IOException)
        {
            // best-effort
        }
        catch (UnauthorizedAccessException)
        {
            // best-effort
        }
    }
}
