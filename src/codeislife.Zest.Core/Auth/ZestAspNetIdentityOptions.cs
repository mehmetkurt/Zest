namespace codeislife.Zest.Core.Auth;

/// <summary>
/// ASP.NET Identity host ayarları (<c>Zest:Auth:AspNetIdentity</c>).
/// Mode <see cref="ZestAuthMode.AspNetIdentity"/> + <see cref="HostWiringComplete"/> = gerçek
/// <c>AddIdentity</c> + EF SQLite store (<c>ZestIdentityDbContext</c>). CookieStub varsayılan kalır.
/// </summary>
public sealed class ZestAspNetIdentityOptions
{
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
}
