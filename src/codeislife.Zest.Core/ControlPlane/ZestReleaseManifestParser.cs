using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace codeislife.Zest.Core.ControlPlane;

/// <summary>Release manifest JSON parse + opsiyonel checksum doğrulama.</summary>
public static class ZestReleaseManifestParser
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    public static ZestReleaseManifest Parse(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);
        var manifest = JsonSerializer.Deserialize<ZestReleaseManifest>(json, JsonOptions)
            ?? throw new InvalidOperationException("Release manifest JSON boş veya geçersiz.");

        if (string.IsNullOrWhiteSpace(manifest.ReleaseId))
            throw new InvalidOperationException("releaseId zorunlu.");
        if (string.IsNullOrWhiteSpace(manifest.HostVersion))
            throw new InvalidOperationException("hostVersion zorunlu.");

        return manifest;
    }

    public static ZestReleaseManifest ParseFile(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        return Parse(File.ReadAllText(path));
    }

    /// <summary>
    /// modules+widgets id@version sıralı birleşiminin SHA-256 hex’i.
    /// Manifest <c>checksum</c> doluysa karşılaştırma için kullanılır.
    /// </summary>
    public static string ComputeContentChecksum(ZestReleaseManifest manifest)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        var sb = new StringBuilder();
        foreach (var pin in manifest.Modules
                     .OrderBy(m => m.Id, StringComparer.OrdinalIgnoreCase)
                     .ThenBy(m => m.Version, StringComparer.OrdinalIgnoreCase))
        {
            sb.Append("m:").Append(pin.Id).Append('@').Append(pin.Version).Append('\n');
        }

        foreach (var pin in manifest.Widgets
                     .OrderBy(w => w.Id, StringComparer.OrdinalIgnoreCase)
                     .ThenBy(w => w.Version, StringComparer.OrdinalIgnoreCase))
        {
            sb.Append("w:").Append(pin.Id).Append('@').Append(pin.Version).Append('\n');
        }

        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(sb.ToString()));
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    public static bool ChecksumMatches(ZestReleaseManifest manifest)
    {
        if (string.IsNullOrWhiteSpace(manifest.Checksum))
            return true;

        return string.Equals(
            manifest.Checksum.Trim(),
            ComputeContentChecksum(manifest),
            StringComparison.OrdinalIgnoreCase);
    }
}
