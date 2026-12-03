namespace codeislife.Zest.Core.Auth;

/// <summary>
/// Admin kullanıcı deposu — CookieStub seed + yönetim yüzeyi.
/// OIDC modunda IdP birincildir (bu arayüz teşhis/list için kalır; yazma CookieStub’a özgüdür).
/// AspNetIdentity modunda gerçek UserManager host wiring’i birincildir (<c>HostWiringComplete</c>).
/// Paralel auth stack yok.
/// </summary>
public interface IZestAdminUserStore
{
    ZestAdminUser? FindByUserName(string userName);

    bool ValidateCredentials(string userName, string password, out ZestAdminUser? user);

    /// <summary>Kayıtlı kullanıcılar (şifre alanı store içi; UI/API özetine sızdırılmaz).</summary>
    IReadOnlyList<ZestAdminUser> ListUsers();

    /// <summary>Yeni kullanıcı / davet (CookieStub). Çakışmada <see cref="InvalidOperationException"/>.</summary>
    ZestAdminUser CreateUser(ZestAdminUserCreateInput input);

    /// <summary>Görünen ad / şifre / yetki güncelle. Yoksa false.</summary>
    bool UpdateUser(string userName, ZestAdminUserUpdateInput input);

    /// <summary>Kullanıcı sil. Yoksa false. Son yönetici silinemez.</summary>
    bool DeleteUser(string userName);

    /// <summary>
    /// Hesabı aç/kapat (CookieStub bayrak; Identity → lockout end).
    /// Yoksa false. Oturumdaki kullanıcı kendini kapatamaz (controller).
    /// </summary>
    bool SetUserEnabled(string userName, bool enabled);
}

/// <summary>CookieStub kullanıcı oluşturma / davet girdisi.</summary>
public sealed class ZestAdminUserCreateInput
{
    public required string UserName { get; init; }
    public required string DisplayName { get; init; }
    public required string Password { get; init; }
    public required IReadOnlyList<string> Permissions { get; init; }
}

/// <summary>CookieStub kullanıcı güncelleme girdisi.</summary>
public sealed class ZestAdminUserUpdateInput
{
    public string? DisplayName { get; init; }

    /// <summary>Boş / null → şifre değişmez.</summary>
    public string? Password { get; init; }

    /// <summary>Null → yetkiler değişmez.</summary>
    public IReadOnlyList<string>? Permissions { get; init; }
}
