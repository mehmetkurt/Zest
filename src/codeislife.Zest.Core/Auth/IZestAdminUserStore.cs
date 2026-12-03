namespace codeislife.Zest.Core.Auth;

/// <summary>Admin kullanıcı deposu — MVP stub (ASP.NET Identity / dış IdP sonra).</summary>
public interface IZestAdminUserStore
{
    ZestAdminUser? FindByUserName(string userName);

    bool ValidateCredentials(string userName, string password, out ZestAdminUser? user);
}
