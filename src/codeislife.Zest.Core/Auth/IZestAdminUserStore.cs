namespace codeislife.Zest.Core.Auth;

/// <summary>
/// Admin kullanıcı deposu — CookieStub seed.
/// OIDC / ASP.NET Identity modlarında IdP veya Identity store birincildir; bu arayüz stub/teşhis için kalır.
/// </summary>
public interface IZestAdminUserStore
{
    ZestAdminUser? FindByUserName(string userName);

    bool ValidateCredentials(string userName, string password, out ZestAdminUser? user);
}
