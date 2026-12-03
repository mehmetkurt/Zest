namespace codeislife.Zest.Core.Auth;

/// <summary>
/// ASP.NET Identity iskelet ayarları (<c>Zest:Auth:AspNetIdentity</c>).
/// Mode <see cref="ZestAuthMode.AspNetIdentity"/> seçildiğinde options bağlanır;
/// gerçek <c>AddIdentity</c> + EF/<c>IUserStore</c> host tarafında tamamlanır.
/// Canlı Identity DB / seed bu iskelette zorunlu değildir.
/// </summary>
public sealed class ZestAspNetIdentityOptions
{
    /// <summary>E-posta onayı zorunlu mu (IdentityOptions.SignIn).</summary>
    public bool RequireConfirmedAccount { get; set; }

    /// <summary>Identity kullanıcı tabloları için connection string adı (host EF store).</summary>
    public string ConnectionStringName { get; set; } = "Zest";

    /// <summary>
    /// Host Identity wiring tamamlandı mı?
    /// <c>false</c> iken Mode=AspNetIdentity startup'ta net hata verir (kör yarı-kimlik yok).
    /// </summary>
    public bool HostWiringComplete { get; set; }
}
