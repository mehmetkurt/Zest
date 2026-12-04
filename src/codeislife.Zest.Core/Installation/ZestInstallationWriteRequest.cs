namespace codeislife.Zest.Core.Installation;

/// <summary>
/// Installation overlay yazma isteği (POST /admin/api/settings/installation).
/// Secret / seed şifreleri marker’a yazılmaz; CS overlay’e gider.
/// </summary>
public sealed class ZestInstallationWriteRequest
{
    /// <summary><c>Sqlite</c> · <c>PostgreSql</c> · <c>MongoDb</c></summary>
    public string? PersistenceProvider { get; set; }

    /// <summary>CMS connection string (<c>ConnectionStrings:Zest</c>).</summary>
    public string? ConnectionString { get; set; }

    /// <summary>Varsayılan <c>Zest</c>.</summary>
    public string? ConnectionStringName { get; set; }

    /// <summary><c>CookieStub</c> · <c>OpenIdConnect</c> · <c>AspNetIdentity</c></summary>
    public string? AuthMode { get; set; }

    /// <summary><c>Relational</c> · <c>Mongo</c> (AspNetIdentity).</summary>
    public string? IdentityStore { get; set; }

    /// <summary>Opsiyonel Identity CS (<c>ConnectionStrings:ZestIdentity</c>).</summary>
    public string? IdentityConnectionString { get; set; }

    /// <summary>Varsayılan <c>ZestIdentity</c>.</summary>
    public string? IdentityConnectionStringName { get; set; }
}
