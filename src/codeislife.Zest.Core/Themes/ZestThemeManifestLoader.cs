using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Themes;

/// <summary>
/// <c>zest.theme.json</c> okuyucu — gömülü (EmbeddedResource) veya dosya akışı.
/// </summary>
public static class ZestThemeManifestLoader
{
    public const string ManifestFileName = "zest.theme.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static ZestThemeManifest Parse(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);
        var manifest = JsonSerializer.Deserialize<ZestThemeManifest>(json, JsonOptions)
            ?? throw new InvalidOperationException("zest.theme.json deserialize null döndü.");
        Validate(manifest);
        return manifest;
    }

    public static ZestThemeManifest LoadFromStream(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        var manifest = JsonSerializer.Deserialize<ZestThemeManifest>(stream, JsonOptions)
            ?? throw new InvalidOperationException("zest.theme.json deserialize null döndü.");
        Validate(manifest);
        return manifest;
    }

    /// <summary>
    /// Assembly’ye gömülü <c>zest.theme.json</c> kaynağını yükler.
    /// </summary>
    public static ZestThemeManifest LoadFromAssembly(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        var resourceName = assembly.GetManifestResourceNames()
            .FirstOrDefault(n => n.EndsWith(ManifestFileName, StringComparison.OrdinalIgnoreCase));

        if (resourceName is null)
        {
            throw new InvalidOperationException(
                $"Embedded '{ManifestFileName}' bulunamadı: {assembly.GetName().Name}. " +
                "csproj içinde EmbeddedResource olarak işaretleyin.");
        }

        using var stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Manifest stream açılamadı: {resourceName}");
        return LoadFromStream(stream);
    }

    private static void Validate(ZestThemeManifest manifest)
    {
        if (string.IsNullOrWhiteSpace(manifest.Id))
            throw new InvalidOperationException("zest.theme.json: 'id' zorunlu.");
        if (string.IsNullOrWhiteSpace(manifest.Name))
            throw new InvalidOperationException("zest.theme.json: 'name' zorunlu.");
        if (string.IsNullOrWhiteSpace(manifest.Version))
            throw new InvalidOperationException("zest.theme.json: 'version' zorunlu.");
        if (manifest.Zones is null || manifest.Zones.Count == 0)
            throw new InvalidOperationException("zest.theme.json: en az bir zone zorunlu.");

        foreach (var zone in manifest.Zones)
        {
            if (string.IsNullOrWhiteSpace(zone.Id))
                throw new InvalidOperationException("zest.theme.json: zone 'id' zorunlu.");
        }

        if (!manifest.Zones.Any(z => z.Role == ZestThemeZoneRole.Content))
            throw new InvalidOperationException("zest.theme.json: Content rolünde bir zone zorunlu.");

        foreach (var asset in manifest.Assets)
        {
            if (string.IsNullOrWhiteSpace(asset.Path))
                throw new InvalidOperationException("zest.theme.json: asset 'path' zorunlu.");
        }
    }
}
