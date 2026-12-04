using codeislife.Zest.Core.Persistence;

namespace codeislife.Zest.Core.Auth;

/// <summary>
/// ASP.NET Identity host ayarları (<c>Zest:Auth:AspNetIdentity</c>).
/// Mode <see cref="ZestAuthMode.AspNetIdentity"/> + <see cref="HostWiringComplete"/> =
/// store seçici (<c>Zest:Auth:IdentityStore</c>): Relational → <c>AddIdentity</c>+EF;
/// Mongo → custom <see cref="IZestAdminUserStore"/>. CookieStub varsayılan kalır.
/// </summary>
public sealed class ZestAspNetIdentityOptions
{
    public const string DefaultSeedAdminPassword = "Admin123!";
    public const string DefaultSeedEditorPassword = "Editor123!";

    /// <summary>E-posta onayı zorunlu mu (IdentityOptions.SignIn).</summary>
    public bool RequireConfirmedAccount { get; set; }

    /// <summary>
    /// Relational Identity EF provider. Boşsa <c>Zest:Persistence:Provider</c> miras alınır;
    /// Persistence=Mongo iken Relational path Sqlite’a düşer (CMS Mongo + Identity EF Path A).
    /// Yalnız <see cref="ZestPersistenceProvider.Sqlite"/> ve <see cref="ZestPersistenceProvider.PostgreSql"/>.
    /// </summary>
    public ZestPersistenceProvider? Provider { get; set; }

    /// <summary>
    /// Identity connection string adı (varsayılan <c>ZestIdentity</c>).
    /// Postgres’te ayrı DB veya aynı sunucu/farklı database önerilir; CMS <c>Zest</c> ile paylaşılabilir.
    /// </summary>
    public string ConnectionStringName { get; set; } = "ZestIdentity";

    /// <summary>
    /// Host Identity wiring tamamlandı mı?
    /// <c>true</c> → <c>AddZestAspNetIdentityStore</c> + cookie capability.
    /// <c>false</c> iken Mode=AspNetIdentity startup'ta net hata verir (kör yarı-kimlik yok).
    /// </summary>
    public bool HostWiringComplete { get; set; }

    /// <summary>
    /// <c>true</c> → <c>Database.Migrate()</c> (migration assembly gerekir).
    /// <c>false</c> → <c>EnsureCreated</c> (MVP; şema evrimi için migration’a geçin).
    /// </summary>
    public bool UseMigrations { get; set; }

    /// <summary>Minimum şifre uzunluğu (varsayılan 8 — prod hygiene).</summary>
    public int PasswordRequiredLength { get; set; } = 8;

    public bool PasswordRequireDigit { get; set; } = true;
    public bool PasswordRequireLowercase { get; set; } = true;
    public bool PasswordRequireUppercase { get; set; } = true;
    public bool PasswordRequireNonAlphanumeric { get; set; } = true;

    /// <summary>Yeni kullanıcılar için lockout açık mı?</summary>
    public bool LockoutAllowedForNewUsers { get; set; } = true;

    public int LockoutMaxFailedAccessAttempts { get; set; } = 5;

    /// <summary>Lockout süresi (dakika).</summary>
    public int LockoutDefaultMinutes { get; set; } = 15;

    /// <summary>Seed admin şifresi (boş → <see cref="DefaultSeedAdminPassword"/>). Non-Dev’de varsayılan uyarılır.</summary>
    public string? SeedAdminPassword { get; set; }

    /// <summary>Seed editor şifresi (boş → <see cref="DefaultSeedEditorPassword"/>).</summary>
    public string? SeedEditorPassword { get; set; }

    public string ResolveSeedAdminPassword() =>
        string.IsNullOrWhiteSpace(SeedAdminPassword) ? DefaultSeedAdminPassword : SeedAdminPassword.Trim();

    public string ResolveSeedEditorPassword() =>
        string.IsNullOrWhiteSpace(SeedEditorPassword) ? DefaultSeedEditorPassword : SeedEditorPassword.Trim();

    public bool UsesDefaultSeedPasswords() =>
        string.Equals(ResolveSeedAdminPassword(), DefaultSeedAdminPassword, StringComparison.Ordinal)
        && string.Equals(ResolveSeedEditorPassword(), DefaultSeedEditorPassword, StringComparison.Ordinal);
}
