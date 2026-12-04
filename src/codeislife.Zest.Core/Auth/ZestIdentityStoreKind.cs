namespace codeislife.Zest.Core.Auth;

/// <summary>
/// AspNetIdentity kullanıcı deposu seçici (<c>Zest:Auth:IdentityStore</c>).
/// Mode=<see cref="ZestAuthMode.AspNetIdentity"/> iken A/B path’i belirler.
/// </summary>
public enum ZestIdentityStoreKind
{
    /// <summary>Path A — ASP.NET Identity EF (Sqlite / PostgreSQL). CMS Mongo ile birlikte kullanılabilir.</summary>
    Relational = 0,

    /// <summary>Path B — custom Mongo <see cref="IZestAdminUserStore"/> (EF Identity yok).</summary>
    Mongo = 1
}
