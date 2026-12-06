using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace codeislife.Zest.Core.Features;

/// <summary>
/// <c>zest.module.json</c> okuyucu — gömülü (EmbeddedResource) veya dosya akışı.
/// </summary>
public static class ZestModuleManifestLoader
{
    public const string ManifestFileName = "zest.module.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public static ZestModuleManifest Parse(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);
        var manifest = JsonSerializer.Deserialize<ZestModuleManifest>(json, JsonOptions)
            ?? throw new InvalidOperationException("zest.module.json deserialize null döndü.");
        Validate(manifest);
        return manifest;
    }

    public static ZestModuleManifest LoadFromStream(Stream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);
        var manifest = JsonSerializer.Deserialize<ZestModuleManifest>(stream, JsonOptions)
            ?? throw new InvalidOperationException("zest.module.json deserialize null döndü.");
        Validate(manifest);
        return manifest;
    }

    /// <summary>
    /// Assembly’ye gömülü <c>zest.module.json</c> kaynağını yükler.
    /// Host çıktısında dosya adı çakışmasını önlemek için tercih edilen yol.
    /// </summary>
    public static ZestModuleManifest LoadFromAssembly(Assembly assembly)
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

    /// <summary>
    /// Assembly konumundaki <c>zest.module.json</c> dosyasını yükler (tek Feature çıktısı için).
    /// </summary>
    public static ZestModuleManifest LoadFromAssemblyDirectory(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        var dir = Path.GetDirectoryName(assembly.Location)
            ?? throw new InvalidOperationException($"Assembly dizini çözülemedi: {assembly.FullName}");
        var path = Path.Combine(dir, ManifestFileName);
        if (!File.Exists(path))
        {
            throw new FileNotFoundException(
                $"Feature manifest bulunamadı: {path}",
                path);
        }

        using var stream = File.OpenRead(path);
        return LoadFromStream(stream);
    }

    private static void Validate(ZestModuleManifest manifest)
    {
        if (string.IsNullOrWhiteSpace(manifest.Id))
            throw new InvalidOperationException("zest.module.json: 'id' zorunlu.");
        if (string.IsNullOrWhiteSpace(manifest.Name))
            throw new InvalidOperationException("zest.module.json: 'name' zorunlu.");
        if (string.IsNullOrWhiteSpace(manifest.Version))
            throw new InvalidOperationException("zest.module.json: 'version' zorunlu.");

        foreach (var asset in manifest.Assets)
        {
            if (string.IsNullOrWhiteSpace(asset.Path))
                throw new InvalidOperationException("zest.module.json: asset 'path' zorunlu.");
        }
    }
}
