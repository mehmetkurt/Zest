namespace codeislife.Zest.Core.Persistence;

/// <summary>
/// CMS kalıcılık sağlayıcısı — <c>Zest:Persistence:Provider</c>.
/// First-class: <see cref="PostgreSql"/> · <see cref="MongoDb"/>; <see cref="Sqlite"/> dev/opsiyonel.
/// </summary>
public enum ZestPersistenceProvider
{
    /// <summary>EF Core + SQLite — local/dev varsayılan; prod first-class değil.</summary>
    Sqlite = 0,

    /// <summary>EF Core + PostgreSQL — relational first-class (Phase 9).</summary>
    PostgreSql = 1,

    /// <summary>MongoDB document store — first-class (Phase 9); EF kullanılmaz.</summary>
    MongoDb = 2
}
