using Microsoft.Data.Sqlite;

namespace codeislife.Zest.Infrastructure.Persistence;

/// <summary>
/// SQLite <c>Data Source</c> göreli yollarını ContentRoot’a çözer.
/// Process CWD’ye bağlı kalırsa Admin/Public ayrı DB dosyası açabilir → Public Studio GUID 404.
/// </summary>
public static class ZestSqliteConnectionString
{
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
