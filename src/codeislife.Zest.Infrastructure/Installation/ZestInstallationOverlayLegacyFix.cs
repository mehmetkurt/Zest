using System.Text.Json;
using System.Text.Json.Nodes;
using codeislife.Zest.Infrastructure.Persistence;

namespace codeislife.Zest.Infrastructure.Installation;

/// <summary>
/// Disk overlay’de legacy <c>Data Source=zest.db</c> (veya mutlak per-host)
/// → shared <c>../../zest.shared.db</c> (boot, her host).
/// </summary>
public static class ZestInstallationOverlayLegacyFix
{
    private static readonly JsonSerializerOptions WriteJsonOptions = new()
    {
        WriteIndented = true
    };

    /// <summary>
    /// Overlay varsa ve Sqlite CS boş/legacy per-host ise dosyayı shared default’a yeniden yazar.
    /// Overlay’e göreli shared yazılır (taşınabilir); runtime ContentRoot ile mutlaklaşır.
    /// </summary>
    /// <returns><c>true</c> yazıldıysa.</returns>
    public static bool TryRewriteLegacySharedSqlite(string overlayPath, string? contentRoot = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(overlayPath);
        if (!File.Exists(overlayPath))
            return false;

        JsonNode? root;
        try
        {
            var text = File.ReadAllText(overlayPath);
            root = JsonNode.Parse(text);
        }
        catch (JsonException)
        {
            return false;
        }

        if (root is null)
            return false;

        var provider = root["Zest"]?["Persistence"]?["Provider"]?.GetValue<string>();
        if (!IsSqliteOrDefault(provider))
            return false;

        var csName = root["Zest"]?["Persistence"]?["ConnectionStringName"]?.GetValue<string>();
        if (string.IsNullOrWhiteSpace(csName))
            csName = ZestPersistenceServiceCollectionExtensions.DefaultConnectionName;

        var connectionStrings = root["ConnectionStrings"] as JsonObject;
        var current = connectionStrings?[csName!]?.GetValue<string>();
        if (!ZestSqliteConnectionString.IsLegacyPerHost(current, contentRoot))
            return false;

        connectionStrings ??= new JsonObject();
        root["ConnectionStrings"] = connectionStrings;
        // Disk’te göreli shared — Admin∥Public ContentRoot’tan aynı mutlak dosya.
        connectionStrings[csName!] =
            ZestPersistenceServiceCollectionExtensions.DefaultSqliteConnection;

        var directory = Path.GetDirectoryName(overlayPath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var temp = overlayPath + ".tmp-" + Guid.NewGuid().ToString("N");
        try
        {
            File.WriteAllText(temp, root.ToJsonString(WriteJsonOptions));
            File.Move(temp, overlayPath, overwrite: true);
            return true;
        }
        catch
        {
            TryDelete(temp);
            return false;
        }
    }

    internal static bool IsSqliteOrDefault(string? provider) =>
        string.IsNullOrWhiteSpace(provider)
        || string.Equals(provider.Trim(), "Sqlite", StringComparison.OrdinalIgnoreCase);

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path))
                File.Delete(path);
        }
        catch
        {
            // best-effort
        }
    }
}
