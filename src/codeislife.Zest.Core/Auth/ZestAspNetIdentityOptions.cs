namespace codeislife.Zest.Core.Auth;

/// <summary>
/// ASP.NET Identity host ayarları (<c>Zest:Auth:AspNetIdentity</c>).
/// Mode <see cref="ZestAuthMode.AspNetIdentity"/> + <see cref="HostWiringComplete"/> = gerçek
/// <c>AddIdentity</c> + EF SQLite store (<c>ZestIdentityDbContext</c>). CookieStub varsayılan kalır.
/// </summary>
public sealed class ZestAspNetIdentityOptions
{
    public const string DefaultSeedAdminPassword = "Admin123!";
    public const string DefaultSeedEditorPassword = "Editor123!";

    /// <summary>E-posta onayı zorunlu mu (IdentityOptions.SignIn).</summary>
    public bool RequireConfirmedAccount { get; set; }

    /// <summary>Identity kullanıcı tabloları için connection string adı (ayrı SQLite dosyası önerilir).</summary>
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
