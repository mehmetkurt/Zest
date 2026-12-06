using Microsoft.Data.Sqlite;

namespace codeislife.Zest.Infrastructure.Persistence;

/// <summary>
/// SQLite <c>Data Source</c> göreli yollarını ContentRoot’a çözer;
/// legacy per-host <c>zest.db</c> → shared <c>../../zest.shared.db</c> (veya repo kök mutlak).
/// Process CWD’ye bağlı kalırsa Admin/Public ayrı DB dosyası açabilir → Public Studio GUID 404.
/// </summary>
public static class ZestSqliteConnectionString
{
    /// <summary>Eski per-host varsayılan dosya adı (ContentRoot altında drift).</summary>
    public const string LegacyPerHostFileName = "zest.db";

    /// <summary>Repo-kök shared dosya adı (Admin∥Public).</summary>
    public const string SharedFileName = "zest.shared.db";

    /// <summary>
    /// Boş CS, bare/relative <c>zest.db</c>, ContentRoot altındaki mutlak per-host
    /// <c>…/Web.Admin|Web.Public/zest.db</c> → drift. Nested bilinçli yollar
    /// (<c>data/zest.db</c>) ve custom mutlak yollar dokunulmaz.
    /// </summary>
    public static bool IsLegacyPerHost(string? connectionString, string? contentRoot = null)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            return true;

        string dataSource;
        try
        {
            dataSource = new SqliteConnectionStringBuilder(connectionString).DataSource?.Trim() ?? "";
        }
        catch (ArgumentException)
        {
            return false;
        }
        catch (FormatException)
        {
            return false;
        }

        if (dataSource.Length == 0)
            return true;

        if (IsMemoryOrSpecial(dataSource))
            return false;

        var fileName = Path.GetFileName(dataSource.Replace('\\', '/').TrimEnd('/'));
        if (!string.Equals(fileName, LegacyPerHostFileName, StringComparison.OrdinalIgnoreCase))
            return false;

        if (!string.IsNullOrWhiteSpace(contentRoot)
            && PointsAtContentRootLegacy(dataSource, contentRoot))
            return true;

        if (Path.IsPathRooted(dataSource))
            return LooksLikeHostProjectLegacyPath(dataSource);

        var normalized = dataSource.Replace('\\', '/').Trim();
        while (normalized.StartsWith("./", StringComparison.Ordinal))
            normalized = normalized[2..];

        // Nested bilinçli yol (data/zest.db) — legacy değil.
        if (normalized.Contains('/', StringComparison.Ordinal))
            return false;

        return string.Equals(normalized, LegacyPerHostFileName, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Boş/legacy per-host → shared default.
    /// <paramref name="contentRoot"/> varsa repo-kök <c>zest.shared.db</c> mutlak CS;
    /// yoksa göreli <see cref="ZestPersistenceServiceCollectionExtensions.DefaultSqliteConnection"/>.
    /// </summary>
    public static string CoerceSharedDefault(string? connectionString, string? contentRoot = null)
    {
        if (!IsLegacyPerHost(connectionString, contentRoot))
            return connectionString!.Trim();

        if (!string.IsNullOrWhiteSpace(contentRoot))
            return AbsoluteSharedConnection(contentRoot);

        return ZestPersistenceServiceCollectionExtensions.DefaultSqliteConnection;
    }

    /// <summary>
    /// ContentRoot’tan repo kökündeki <c>zest.shared.db</c> mutlak connection string.
    /// </summary>
    public static string AbsoluteSharedConnection(string contentRoot)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentRoot);
        var absolute = Path.GetFullPath(Path.Combine(contentRoot, "..", "..", SharedFileName));
        return new SqliteConnectionStringBuilder { DataSource = absolute }.ConnectionString;
    }

    /// <summary>
    /// Legacy coerce + göreli Data Source → <paramref name="contentRoot"/> altında mutlak yol.
    /// Mutlak shared / <c>:memory:</c> / paylaşımlı bellek olduğu gibi kalır.
    /// Silinmeyen per-host <c>zest.db</c> dosyası path override ile yok sayılır.
    /// </summary>
    public static string ResolveForHost(string? connectionString, string contentRoot)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentRoot);
        return Resolve(CoerceSharedDefault(connectionString, contentRoot), contentRoot);
    }

    /// <summary>
    /// Göreli Data Source → <paramref name="contentRoot"/> altında mutlak yol.
    /// Mutlak / <c>:memory:</c> / paylaşımlı bellek olduğu gibi kalır.
    /// </summary>
    public static string Resolve(string connectionString, string contentRoot)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentRoot);

        var builder = new SqliteConnectionStringBuilder(connectionString);
        var dataSource = builder.DataSource?.Trim() ?? "";
        if (dataSource.Length == 0)
            return connectionString;

        if (IsMemoryOrSpecial(dataSource) || Path.IsPathRooted(dataSource))
            return connectionString;

        builder.DataSource = Path.GetFullPath(Path.Combine(contentRoot, dataSource));
        return builder.ConnectionString;
    }

    private static bool PointsAtContentRootLegacy(string dataSource, string contentRoot)
    {
        var legacyAbsolute = Path.GetFullPath(Path.Combine(contentRoot, LegacyPerHostFileName));
        string candidate;
        if (Path.IsPathRooted(dataSource))
            candidate = Path.GetFullPath(dataSource);
        else
            candidate = Path.GetFullPath(Path.Combine(contentRoot, dataSource));

        return string.Equals(candidate, legacyAbsolute, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Overlay’de diğer host’un mutlak <c>…/Web.Admin|Web.Public/zest.db</c> yolu.
    /// </summary>
    private static bool LooksLikeHostProjectLegacyPath(string dataSource)
    {
        var full = Path.GetFullPath(dataSource);
        var parent = Path.GetFileName(Path.GetDirectoryName(full) ?? "");
        if (string.IsNullOrEmpty(parent))
            return false;

        return parent.Contains("Web.Admin", StringComparison.OrdinalIgnoreCase)
               || parent.Contains("Web.Public", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsMemoryOrSpecial(string dataSource) =>
        string.Equals(dataSource, ":memory:", StringComparison.OrdinalIgnoreCase)
        || dataSource.StartsWith("file:", StringComparison.OrdinalIgnoreCase)
        || dataSource.Contains("mode=memory", StringComparison.OrdinalIgnoreCase);
}
