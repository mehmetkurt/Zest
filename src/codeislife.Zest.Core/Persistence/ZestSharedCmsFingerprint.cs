namespace codeislife.Zest.Core.Persistence;

/// <summary>
/// Provider + connection string → karşılaştırılabilir fingerprint (şifre/path normalize).
/// Admin∥Public aynı CMS store’u paylaştığını doğrulamak için (CPH-DB0).
/// </summary>
public static class ZestSharedCmsFingerprint
{
    /// <summary>
    /// Efektif fingerprint: <c>Provider|normalized-target</c>.
    /// Sqlite göreli Data Source → ContentRoot mutlak yol; Postgres Host/Database; Mongo host/db.
    /// </summary>
    public static string Compute(
        ZestPersistenceProvider provider,
        string connectionString,
        string? contentRoot = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        var target = provider switch
        {
            ZestPersistenceProvider.Sqlite => NormalizeSqlite(connectionString, contentRoot),
            ZestPersistenceProvider.PostgreSql => NormalizePostgres(connectionString),
            ZestPersistenceProvider.MongoDb => NormalizeMongo(connectionString),
            _ => connectionString.Trim().ToLowerInvariant()
        };

        return $"{provider}|{target}";
    }

    /// <summary>İki fingerprint eşit mi (ordinal, case-sensitive — hedef zaten normalize).</summary>
    public static bool EqualsNormalized(string? left, string? right) =>
        string.Equals(left, right, StringComparison.Ordinal);

    private static string NormalizeSqlite(string connectionString, string? contentRoot)
    {
        // Basit parse — Microsoft.Data.Sqlite Core’da yok; "Data Source=" anahtarını elle çöz.
        var dataSource = ExtractKey(connectionString, "Data Source")
                         ?? ExtractKey(connectionString, "DataSource")
                         ?? connectionString.Trim();

        dataSource = dataSource.Trim().Trim('"');
        if (IsMemoryOrSpecial(dataSource))
            return dataSource.ToLowerInvariant();

        if (!Path.IsPathRooted(dataSource) && !string.IsNullOrWhiteSpace(contentRoot))
            dataSource = Path.GetFullPath(Path.Combine(contentRoot, dataSource));
        else if (Path.IsPathRooted(dataSource))
            dataSource = Path.GetFullPath(dataSource);

        return dataSource.Replace('\\', '/').ToLowerInvariant();
    }

    private static string NormalizePostgres(string connectionString)
    {
        var host = ExtractKey(connectionString, "Host") ?? ExtractKey(connectionString, "Server") ?? "";
        var database = ExtractKey(connectionString, "Database") ?? ExtractKey(connectionString, "Initial Catalog") ?? "";
        var port = ExtractKey(connectionString, "Port") ?? "5432";
        return $"pg://{host.ToLowerInvariant()}:{port}/{database.ToLowerInvariant()}";
    }

    private static string NormalizeMongo(string connectionString)
    {
        var raw = connectionString.Trim();
        if (!Uri.TryCreate(raw, UriKind.Absolute, out var uri))
            return raw.ToLowerInvariant();

        var db = uri.AbsolutePath.Trim('/');
        if (string.IsNullOrEmpty(db))
            db = "_default";
        return $"mongo://{uri.Host.ToLowerInvariant()}:{uri.Port}/{db.ToLowerInvariant()}";
    }

    private static string? ExtractKey(string connectionString, string key)
    {
        foreach (var part in connectionString.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var eq = part.IndexOf('=');
            if (eq <= 0)
                continue;
            var k = part[..eq].Trim();
            if (string.Equals(k, key, StringComparison.OrdinalIgnoreCase))
                return part[(eq + 1)..].Trim();
        }

        return null;
    }

    private static bool IsMemoryOrSpecial(string dataSource) =>
        string.Equals(dataSource, ":memory:", StringComparison.OrdinalIgnoreCase)
        || dataSource.StartsWith("file:", StringComparison.OrdinalIgnoreCase)
        || dataSource.Contains("mode=memory", StringComparison.OrdinalIgnoreCase);
}
