using System.Collections.Concurrent;
using codeislife.Zest.Core.Auth;

namespace codeislife.Zest.Infrastructure.Auth;

/// <summary>
/// In-memory admin kullanıcı stub'ı — CookieStub varsayılan path + yönetim CRUD.
/// Prod IdP (OIDC) / ASP.NET Identity: <c>Zest:Auth:Mode</c> + ClaimMappings; canlı credential CookieStub'ta gerekmez.
/// Seed: <c>editor</c> (edit+yüzeyler, publish/updates/settings/users yok), <c>publisher</c> (+publish),
/// <c>admin</c> (tümü), <c>media</c> (yalnız <c>zest.media</c> — 403 smoke).
/// </summary>
public sealed class StubZestAdminUserStore : IZestAdminUserStore
{
    private readonly ConcurrentDictionary<string, ZestAdminUser> _users =
        new(StringComparer.OrdinalIgnoreCase)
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

        return _users.TryGetValue(userName.Trim(), out var user) ? user : null;
    }

    public bool ValidateCredentials(string userName, string password, out ZestAdminUser? user)
    {
        user = FindByUserName(userName);
        if (user is null)
            return false;

        if (!user.IsEnabled)
        {
            user = null;
            return false;
        }

        if (!string.Equals(user.Password, password, StringComparison.Ordinal))
        {
            user = null;
            return false;
        }

        return true;
    }

    public IReadOnlyList<ZestAdminUser> ListUsers() =>
        _users.Values
            .OrderBy(u => u.UserName, StringComparer.OrdinalIgnoreCase)
            .ToArray();

    public ZestAdminUser CreateUser(ZestAdminUserCreateInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var userName = NormalizeUserName(input.UserName);
        var displayName = RequireText(input.DisplayName, nameof(input.DisplayName));
        var password = RequireText(input.Password, nameof(input.Password));
        var permissions = NormalizePermissions(input.Permissions);

        var created = new ZestAdminUser(userName, displayName, password, permissions);
        if (!_users.TryAdd(userName, created))
        {
            throw new InvalidOperationException(
                $"Kullanıcı adı zaten kayıtlı: {userName}");
        }

        return created;
    }

    public bool UpdateUser(string userName, ZestAdminUserUpdateInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var key = NormalizeUserName(userName);

        if (!_users.TryGetValue(key, out var existing))
            return false;

        var displayName = string.IsNullOrWhiteSpace(input.DisplayName)
            ? existing.DisplayName
            : input.DisplayName.Trim();
        var password = string.IsNullOrWhiteSpace(input.Password)
            ? existing.Password
            : input.Password.Trim();
        var permissions = input.Permissions is null
            ? existing.Permissions
            : NormalizePermissions(input.Permissions);

        if (HasUsersCapability(existing.Permissions)
            && !HasUsersCapability(permissions)
            && CountUsersManagers() <= 1)
        {
            throw new InvalidOperationException(
                "Son kullanıcı yöneticisinin zest.users yetkisi kaldırılamaz.");
        }

        var updated = new ZestAdminUser(
            existing.UserName, displayName, password, permissions, existing.IsEnabled);
        return _users.TryUpdate(key, updated, existing);
    }

    public bool DeleteUser(string userName)
    {
        var key = NormalizeUserName(userName);
        if (!_users.TryGetValue(key, out var existing))
            return false;

        if (HasUsersCapability(existing.Permissions) && CountUsersManagers() <= 1)
        {
            throw new InvalidOperationException(
                "Son kullanıcı yöneticisi silinemez.");
        }

        return _users.TryRemove(key, out _);
    }

    public bool SetUserEnabled(string userName, bool enabled)
    {
        var key = NormalizeUserName(userName);
        if (!_users.TryGetValue(key, out var existing))
            return false;

        if (!enabled
            && HasUsersCapability(existing.Permissions)
            && CountEnabledUsersManagers() <= 1)
        {
            throw new InvalidOperationException(
                "Son etkin kullanıcı yöneticisi kapatılamaz.");
        }

        var updated = existing with { IsEnabled = enabled };
        return _users.TryUpdate(key, updated, existing);
    }

    private int CountUsersManagers() =>
        _users.Values.Count(u => HasUsersCapability(u.Permissions));

    private int CountEnabledUsersManagers() =>
        _users.Values.Count(u => u.IsEnabled && HasUsersCapability(u.Permissions));

    private static bool HasUsersCapability(IReadOnlyList<string> permissions) =>
        permissions.Any(p => string.Equals(p, ZestPermissions.Users, StringComparison.Ordinal));

    private static string NormalizeUserName(string userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
            throw new ArgumentException("Kullanıcı adı gerekli.", nameof(userName));

        var trimmed = userName.Trim();
        if (trimmed.Any(char.IsWhiteSpace))
            throw new ArgumentException("Kullanıcı adı boşluk içeremez.", nameof(userName));

        return trimmed;
    }

    private static string RequireText(string value, string paramName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Değer gerekli.", paramName);
        return value.Trim();
    }

    private static IReadOnlyList<string> NormalizePermissions(IReadOnlyList<string>? permissions)
    {
        if (permissions is null || permissions.Count == 0)
            return [];

        var known = new HashSet<string>(ZestPermissions.All, StringComparer.Ordinal);
        return permissions
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Select(p => p.Trim())
            .Where(known.Contains)
            .Distinct(StringComparer.Ordinal)
            .OrderBy(p => p, StringComparer.Ordinal)
            .ToArray();
    }
}
