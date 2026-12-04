using System.Text.Json;
using System.Text.Json.Serialization;
using codeislife.Zest.Core.Installation;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Infrastructure.Installation;

/// <summary>
/// Disk tabanlı <see cref="IZestInstallationState"/> — ContentRoot + <c>Zest:Installation:StatePath</c>.
/// </summary>
public sealed class FileZestInstallationState : IZestInstallationState
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = true
    };

    private readonly string _resolvedPath;
    private readonly object _gate = new();

    public FileZestInstallationState(
        IOptions<ZestInstallationOptions> options,
        IHostEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(environment);

        var configured = string.IsNullOrWhiteSpace(options.Value.StatePath)
            ? "zest-installation.json"
            : options.Value.StatePath.Trim();

        _resolvedPath = Path.IsPathRooted(configured)
            ? Path.GetFullPath(configured)
            : Path.GetFullPath(Path.Combine(environment.ContentRootPath, configured));
    }

    /// <summary>Test ctor — sabit path.</summary>
    public FileZestInstallationState(string resolvedPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(resolvedPath);
        _resolvedPath = Path.GetFullPath(resolvedPath);
    }

    public string ResolvedPath => _resolvedPath;

    public async Task<ZestInstallationMarker?> ReadAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!File.Exists(_resolvedPath))
            return null;

        await using var stream = new FileStream(
            _resolvedPath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 4096,
            FileOptions.Asynchronous | FileOptions.SequentialScan);

        try
        {
            return await JsonSerializer.DeserializeAsync<ZestInstallationMarker>(
                       stream,
                       JsonOptions,
                       cancellationToken)
                   .ConfigureAwait(false);
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException(
                $"Zest installation marker bozuk veya okunamadı: '{_resolvedPath}'.", ex);
        }
    }

    public async Task WriteAsync(ZestInstallationMarker marker, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(marker);
        cancellationToken.ThrowIfCancellationRequested();

        if (marker.Version <= 0)
            marker.Version = 1;

        var directory = Path.GetDirectoryName(_resolvedPath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var temp = _resolvedPath + ".tmp-" + Guid.NewGuid().ToString("N");
        try
        {
            await using (var stream = new FileStream(
                             temp,
                             FileMode.CreateNew,
                             FileAccess.Write,
                             FileShare.None,
                             bufferSize: 4096,
                             FileOptions.Asynchronous | FileOptions.SequentialScan))
            {
                await JsonSerializer.SerializeAsync(stream, marker, JsonOptions, cancellationToken)
                    .ConfigureAwait(false);
                await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
            }

            lock (_gate)
            {
                File.Move(temp, _resolvedPath, overwrite: true);
            }
        }
        catch
        {
            TryDelete(temp);
            throw;
        }
    }

    public async Task<bool> IsInstalledAsync(CancellationToken cancellationToken = default)
    {
        var marker = await ReadAsync(cancellationToken).ConfigureAwait(false);
        return marker?.IsCompleted == true;
    }

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path))
                File.Delete(path);
        }
        catch
        {
            // best-effort temp cleanup
        }
    }
}
