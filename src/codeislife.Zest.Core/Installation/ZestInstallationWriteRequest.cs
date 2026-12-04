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

    /// <summary>
    /// Opsiyonel AspNetIdentity seed admin şifresi (overlay’e yazılır; marker’a yazılmaz).
    /// </summary>
    public string? SeedAdminPassword { get; set; }

    /// <summary>
    /// Wizard recipe checkbox — <c>true</c> ise <see cref="RecipeName"/> marker
    /// <c>PendingRecipe</c> olur; restart sonrası hook
    /// <see cref="codeislife.Zest.Core.Recipes.IZestRecipeExecutor"/> ile bir kez uygular (D4: varsayılan false).
    /// </summary>
    public bool ApplyRecipe { get; set; }

    /// <summary>Seçilen recipe id (ör. <c>baseline</c>). Varsayılan unchecked.</summary>
    public string? RecipeName { get; set; }
}
