using codeislife.Zest.Core.Auth;
using Microsoft.AspNetCore.Identity;
using MongoDB.Driver;

namespace codeislife.Zest.Infrastructure.Auth.Identity.Mongo;

/// <summary>
/// Path B — Mongo document <see cref="IZestAdminUserStore"/> (ASP.NET Identity EF yok).
/// Cookie scheme ile login (SignInManager yok).
/// </summary>
public sealed class MongoZestAdminUserStore(
    ZestMongoAdminUserContext mongo,
    IPasswordHasher<MongoAdminUserDocument> passwordHasher) : IZestAdminUserStore
{
    public ZestAdminUser? FindByUserName(string userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
            return null;

        var key = userName.Trim().ToLowerInvariant();
        var doc = mongo.Users.Find(x => x.UserNameLower == key).FirstOrDefault();
        return doc is null ? null : ToAdminUser(doc);
    }

    public bool ValidateCredentials(string userName, string password, out ZestAdminUser? user)
    {
        user = null;
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            return false;

        var key = userName.Trim().ToLowerInvariant();
        var doc = mongo.Users.Find(x => x.UserNameLower == key).FirstOrDefault();
        if (doc is null || !doc.IsEnabled)
            return false;

        var result = passwordHasher.VerifyHashedPassword(doc, doc.PasswordHash, password);
        if (result == PasswordVerificationResult.Failed)
            return false;

        user = ToAdminUser(doc);
        return true;
    }

    public IReadOnlyList<ZestAdminUser> ListUsers()
    {
        return mongo.Users.Find(FilterDefinition<MongoAdminUserDocument>.Empty)
            .SortBy(x => x.UserName)
            .ToEnumerable()
            .Select(ToAdminUser)
            .ToList();
    }

    public ZestAdminUser CreateUser(ZestAdminUserCreateInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var userName = NormalizeUserName(input.UserName);
        var displayName = RequireText(input.DisplayName, nameof(input.DisplayName));
        var password = RequireText(input.Password, nameof(input.Password));
        var permissions = NormalizePermissions(input.Permissions);
        if (permissions.Count == 0)
            throw new ArgumentException("En az bir geçerli zest.* yetkisi gerekli.", nameof(input.Permissions));

        var key = userName.ToLowerInvariant();
        if (mongo.Users.Find(x => x.UserNameLower == key).Any())
            throw new InvalidOperationException($"Kullanıcı adı zaten kayıtlı: {userName}");

        var now = DateTimeOffset.UtcNow;
        var doc = new MongoAdminUserDocument
        {
            Id = Guid.NewGuid().ToString("N"),
            UserName = userName,
            UserNameLower = key,
            DisplayName = displayName,
            Permissions = permissions.ToList(),
            IsEnabled = true,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
        doc.PasswordHash = passwordHasher.HashPassword(doc, password);
        mongo.Users.InsertOne(doc);
        return ToAdminUser(doc);
    }

    public bool UpdateUser(string userName, ZestAdminUserUpdateInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (string.IsNullOrWhiteSpace(userName))
            return false;

        var key = userName.Trim().ToLowerInvariant();
        var doc = mongo.Users.Find(x => x.UserNameLower == key).FirstOrDefault();
        if (doc is null)
            return false;

        if (!string.IsNullOrWhiteSpace(input.DisplayName))
            doc.DisplayName = input.DisplayName.Trim();

        if (!string.IsNullOrWhiteSpace(input.Password))
            doc.PasswordHash = passwordHasher.HashPassword(doc, input.Password.Trim());

        if (input.Permissions is not null)
        {
            var permissions = NormalizePermissions(input.Permissions);
            if (permissions.Count == 0)
                throw new ArgumentException("En az bir geçerli zest.* yetkisi gerekli.", nameof(input.Permissions));

            if (HasUsersCapability(doc.Permissions)
                && !HasUsersCapability(permissions)
                && CountUsersManagers() <= 1)
            {
                throw new InvalidOperationException(
                    "Son kullanıcı yöneticisinin zest.users yetkisi kaldırılamaz.");
            }

            doc.Permissions = permissions.ToList();
        }

        doc.UpdatedAtUtc = DateTimeOffset.UtcNow;
        mongo.Users.ReplaceOne(x => x.Id == doc.Id, doc);
        return true;
    }

    public bool DeleteUser(string userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
            return false;

        var key = userName.Trim().ToLowerInvariant();
        var doc = mongo.Users.Find(x => x.UserNameLower == key).FirstOrDefault();
        if (doc is null)
            return false;

        if (HasUsersCapability(doc.Permissions) && CountUsersManagers() <= 1)
            throw new InvalidOperationException("Son kullanıcı yöneticisi silinemez.");

        return mongo.Users.DeleteOne(x => x.Id == doc.Id).DeletedCount > 0;
    }

    public bool SetUserEnabled(string userName, bool enabled)
    {
        if (string.IsNullOrWhiteSpace(userName))
            return false;

        var key = userName.Trim().ToLowerInvariant();
        var doc = mongo.Users.Find(x => x.UserNameLower == key).FirstOrDefault();
        if (doc is null)
            return false;

        if (!enabled
            && HasUsersCapability(doc.Permissions)
            && CountEnabledUsersManagers() <= 1)
        {
            throw new InvalidOperationException("Son etkin kullanıcı yöneticisi kapatılamaz.");
        }

        doc.IsEnabled = enabled;
        doc.UpdatedAtUtc = DateTimeOffset.UtcNow;
        mongo.Users.ReplaceOne(x => x.Id == doc.Id, doc);
        return true;
    }

    private int CountUsersManagers() =>
        mongo.Users.Find(FilterDefinition<MongoAdminUserDocument>.Empty).ToEnumerable()
            .Count(u => HasUsersCapability(u.Permissions));

    private int CountEnabledUsersManagers() =>
        mongo.Users.Find(FilterDefinition<MongoAdminUserDocument>.Empty).ToEnumerable()
            .Count(u => u.IsEnabled && HasUsersCapability(u.Permissions));

    private static bool HasUsersCapability(IEnumerable<string> permissions) =>
        permissions.Any(p => string.Equals(p, ZestPermissions.Users, StringComparison.Ordinal));

    private static ZestAdminUser ToAdminUser(MongoAdminUserDocument doc) =>
        new(doc.UserName, doc.DisplayName, Password: string.Empty, doc.Permissions.ToArray(), doc.IsEnabled);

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
