using codeislife.Zest.Core.Auth;

namespace codeislife.Zest.Infrastructure.Auth;

/// <summary>
/// In-memory admin kullanıcı stub'ı — cookie auth için; prod IdP / Identity sonra.
/// Seed: <c>editor</c> (yalnız edit), <c>publisher</c> / <c>admin</c> (edit+publish).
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
                [ZestPermissions.Edit]),
            ["publisher"] = new ZestAdminUser(
                "publisher",
                "Yayıncı",
                "publisher",
                [ZestPermissions.Edit, ZestPermissions.Publish]),
            ["admin"] = new ZestAdminUser(
                "admin",
                "Yönetici",
                "admin",
                [ZestPermissions.Edit, ZestPermissions.Publish])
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
