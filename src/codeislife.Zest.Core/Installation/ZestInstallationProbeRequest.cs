namespace codeislife.Zest.Core.Installation;

/// <summary>
/// Connection / provider probe isteği (Faz 4).
/// </summary>
public sealed class ZestInstallationProbeRequest
{
    /// <summary><c>Sqlite</c> · <c>PostgreSql</c> · <c>MongoDb</c></summary>
    public string? PersistenceProvider { get; set; }

    /// <summary>CMS connection string.</summary>
    public string? ConnectionString { get; set; }

    /// <summary><c>CookieStub</c> · <c>OpenIdConnect</c> · <c>AspNetIdentity</c></summary>
    public string? AuthMode { get; set; }

    /// <summary><c>Relational</c> · <c>Mongo</c></summary>
    public string? IdentityStore { get; set; }

    /// <summary>Identity CS (AspNetIdentity).</summary>
    public string? IdentityConnectionString { get; set; }
}
