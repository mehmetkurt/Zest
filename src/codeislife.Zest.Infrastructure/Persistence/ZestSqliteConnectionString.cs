using Microsoft.Data.Sqlite;

namespace codeislife.Zest.Infrastructure.Persistence;

/// <summary>
/// SQLite <c>Data Source</c> göreli yollarını ContentRoot’a çözer;
/// legacy per-host <c>zest.db</c> → shared <c>../../zest.shared.db</c>.
/// Process CWD’ye bağlı kalırsa Admin/Public ayrı DB dosyası açabilir → Public Studio GUID 404.
/// </summary>
public static class ZestSqliteConnectionString
{
    /// <summary>Eski per-host varsayılan dosya adı (ContentRoot altında drift).</summary>
    public const string LegacyPerHostFileName = "zest.db";

    /// <summary>
    /// Boş CS veya yalnız dosya adı <c>zest.db</c> / <c>./zest.db</c> → Admin∥Public ContentRoot drift.
    /// </summary>
    public static bool IsLegacyPerHost(string? connectionString)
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

        // Mutlak yollar (bilinçli deploy) dokunulmaz; yalnız bare/relative zest.db.
        if (Path.IsPathRooted(dataSource))
            return false;

        var normalized = dataSource.Replace('\\', '/').Trim();
        while (normalized.StartsWith("./", StringComparison.Ordinal))
            normalized = normalized[2..];

        if (normalized.Contains('/', StringComparison.Ordinal))
            return false;

        return string.Equals(normalized, LegacyPerHostFileName, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Boş/legacy per-host → <see cref="ZestPersistenceServiceCollectionExtensions.DefaultSqliteConnection"/>;
    /// aksi halde trim’lenmiş orijinal.
    /// </summary>
    public static string CoerceSharedDefault(string? connectionString)
    {
        if (IsLegacyPerHost(connectionString))
            return ZestPersistenceServiceCollectionExtensions.DefaultSqliteConnection;

        return connectionString!.Trim();
    }

    /// <summary>
    /// Legacy coerce + göreli Data Source → <paramref name="contentRoot"/> altında mutlak yol.
    /// Mutlak / <c>:memory:</c> / paylaşımlı bellek olduğu gibi kalır.
    /// </summary>
    public static string ResolveForHost(string? connectionString, string contentRoot)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(contentRoot);
        return Resolve(CoerceSharedDefault(connectionString), contentRoot);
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

    private static bool IsMemoryOrSpecial(string dataSource) =>
        string.Equals(dataSource, ":memory:", StringComparison.OrdinalIgnoreCase)
        || dataSource.StartsWith("file:", StringComparison.OrdinalIgnoreCase)
        || dataSource.Contains("mode=memory", StringComparison.OrdinalIgnoreCase);
}
