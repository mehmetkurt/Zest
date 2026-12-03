using codeislife.Zest.Core.Auth;

namespace codeislife.Zest.Infrastructure.Auth;

/// <summary>
/// In-memory admin kullanıcı stub'ı — CookieStub varsayılan path.
/// Prod IdP (OIDC) / ASP.NET Identity: <c>Zest:Auth:Mode</c> + ClaimMappings; canlı credential CookieStub'ta gerekmez.
/// Seed: <c>editor</c> (edit+yüzeyler, publish/updates yok), <c>publisher</c> (+publish),
/// <c>admin</c> (tümü), <c>media</c> (yalnız <c>zest.media</c> — 403 smoke).
/// </summary>
public sealed class StubZestAdminUserStore : IZestAdminUserStore
{
    private static readonly IReadOnlyDictionary<string, ZestAdminUser> Users =
        new Dictionary<string, ZestAdminUser>(StringComparer.OrdinalIgnoreCase)
        {
            ["editor"] = new ZestAdminUser(
                "editor",
                "Editör",
                "editor",
                ZestPermissions.EditorDefaults),
            ["publisher"] = new ZestAdminUser(
                "publisher",
                "Yayıncı",
                "publisher",
                ZestPermissions.PublisherDefaults),
            ["admin"] = new ZestAdminUser(
                "admin",
                "Yönetici",
                "admin",
                ZestPermissions.AdminDefaults),
            ["media"] = new ZestAdminUser(
                "media",
                "Medya editörü",
                "media",
                [ZestPermissions.Media])
        };

    public ZestAdminUser? FindByUserName(string userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
            return null;

        return Users.TryGetValue(userName.Trim(), out var user) ? user : null;
    }

    public bool ValidateCredentials(string userName, string password, out ZestAdminUser? user)
    {
        user = FindByUserName(userName);
        if (user is null)
            return false;

        if (!string.Equals(user.Password, password, StringComparison.Ordinal))
        {
            user = null;
            return false;
        }

        return true;
    }
}
