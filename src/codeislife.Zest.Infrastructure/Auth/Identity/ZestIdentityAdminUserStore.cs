using codeislife.Zest.Core.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace codeislife.Zest.Infrastructure.Auth.Identity;

/// <summary>
/// Identity <see cref="UserManager{TUser}"/> üzerinden <see cref="IZestAdminUserStore"/>.
/// CookieStub ile paralel auth stack yok — yalnızca Mode=AspNetIdentity.
/// </summary>
public sealed class ZestIdentityAdminUserStore(
    UserManager<ZestIdentityUser> users,
    IPasswordHasher<ZestIdentityUser> passwordHasher) : IZestAdminUserStore
{
    public ZestAdminUser? FindByUserName(string userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
            return null;

        var entity = users.Users.AsNoTracking()
            .FirstOrDefault(u => u.UserName == userName.Trim());
        return entity is null ? null : ToAdminUser(entity, password: null);
    }

    public bool ValidateCredentials(string userName, string password, out ZestAdminUser? user)
    {
        user = null;
        if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
            return false;

        var entity = users.Users.FirstOrDefault(u => u.UserName == userName.Trim());
        if (entity is null)
            return false;

        if (IsLockedOut(entity))
            return false;

        var result = passwordHasher.VerifyHashedPassword(entity, entity.PasswordHash ?? string.Empty, password);
        if (result == PasswordVerificationResult.Failed)
            return false;

        user = ToAdminUser(entity, password: null);
        return true;
    }

    public IReadOnlyList<ZestAdminUser> ListUsers()
    {
        return users.Users.AsNoTracking()
            .OrderBy(u => u.UserName)
            .AsEnumerable()
            .Select(u => ToAdminUser(u, password: null))
            .ToList();
    }

    public ZestAdminUser CreateUser(ZestAdminUserCreateInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var userName = Require(input.UserName, nameof(input.UserName));
        var displayName = Require(input.DisplayName, nameof(input.DisplayName));
        var password = Require(input.Password, nameof(input.Password));
        var permissions = NormalizePermissions(input.Permissions);

        var entity = new ZestIdentityUser
        {
            UserName = userName,
            Email = userName.Contains('@', StringComparison.Ordinal) ? userName : $"{userName}@zest.local",
            EmailConfirmed = true,
            DisplayName = displayName
        };

        var create = users.CreateAsync(entity, password).GetAwaiter().GetResult();
        if (!create.Succeeded)
            throw new InvalidOperationException(string.Join("; ", create.Errors.Select(e => e.Description)));

        SetPermissionClaims(entity, permissions);
        return ToAdminUser(entity, password: null);
    }

    public bool UpdateUser(string userName, ZestAdminUserUpdateInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (string.IsNullOrWhiteSpace(userName))
            return false;

        var entity = users.Users.FirstOrDefault(u => u.UserName == userName.Trim());
        if (entity is null)
            return false;

        if (!string.IsNullOrWhiteSpace(input.DisplayName))
            entity.DisplayName = input.DisplayName.Trim();

        if (!string.IsNullOrWhiteSpace(input.Password))
        {
            var token = users.GeneratePasswordResetTokenAsync(entity).GetAwaiter().GetResult();
            var reset = users.ResetPasswordAsync(entity, token, input.Password).GetAwaiter().GetResult();
            if (!reset.Succeeded)
                throw new InvalidOperationException(string.Join("; ", reset.Errors.Select(e => e.Description)));
        }

        var update = users.UpdateAsync(entity).GetAwaiter().GetResult();
        if (!update.Succeeded)
            throw new InvalidOperationException(string.Join("; ", update.Errors.Select(e => e.Description)));

        if (input.Permissions is not null)
            SetPermissionClaims(entity, NormalizePermissions(input.Permissions));

        return true;
    }

    public bool DeleteUser(string userName)
    {
        if (string.IsNullOrWhiteSpace(userName))
            return false;

        var entity = users.Users.FirstOrDefault(u => u.UserName == userName.Trim());
        if (entity is null)
            return false;

        if (users.Users.Count() <= 1)
            throw new InvalidOperationException("Son yönetici silinemez.");

        var result = users.DeleteAsync(entity).GetAwaiter().GetResult();
        return result.Succeeded;
    }

    public bool SetUserEnabled(string userName, bool enabled)
    {
        if (string.IsNullOrWhiteSpace(userName))
            return false;

        var entity = users.Users.FirstOrDefault(u => u.UserName == userName.Trim());
        if (entity is null)
            return false;

        if (!enabled)
        {
            var managers = users.Users.AsEnumerable()
                .Count(u => !IsLockedOut(u) && HasUsersCapability(u));
            if (HasUsersCapability(entity) && managers <= 1)
            {
                throw new InvalidOperationException(
                    "Son etkin kullanıcı yöneticisi kapatılamaz.");
            }

            users.SetLockoutEnabledAsync(entity, true).GetAwaiter().GetResult();
            var lockResult = users.SetLockoutEndDateAsync(entity, DateTimeOffset.UtcNow.AddYears(100))
                .GetAwaiter().GetResult();
            return lockResult.Succeeded;
        }

        users.SetLockoutEndDateAsync(entity, null).GetAwaiter().GetResult();
        return true;
    }

    private bool HasUsersCapability(ZestIdentityUser entity)
    {
        var claims = users.GetClaimsAsync(entity).GetAwaiter().GetResult();
        return claims.Any(c =>
            c.Type == ZestClaimTypes.Permission
            && string.Equals(c.Value, ZestPermissions.Users, StringComparison.Ordinal));
    }

    private static bool IsLockedOut(ZestIdentityUser entity) =>
        entity.LockoutEnd.HasValue && entity.LockoutEnd.Value > DateTimeOffset.UtcNow;

    private void SetPermissionClaims(ZestIdentityUser entity, IReadOnlyList<string> permissions)
    {
        var existing = users.GetClaimsAsync(entity).GetAwaiter().GetResult()
            .Where(c => c.Type == ZestClaimTypes.Permission)
            .ToList();
        if (existing.Count > 0)
            users.RemoveClaimsAsync(entity, existing).GetAwaiter().GetResult();

        foreach (var permission in permissions)
            users.AddClaimAsync(entity, new System.Security.Claims.Claim(ZestClaimTypes.Permission, permission))
                .GetAwaiter().GetResult();

        var displayClaims = users.GetClaimsAsync(entity).GetAwaiter().GetResult()
            .Where(c => c.Type == ZestClaimTypes.DisplayName)
            .ToList();
        if (displayClaims.Count > 0)
            users.RemoveClaimsAsync(entity, displayClaims).GetAwaiter().GetResult();
        users.AddClaimAsync(
                entity,
                new System.Security.Claims.Claim(ZestClaimTypes.DisplayName, entity.DisplayName))
            .GetAwaiter().GetResult();
    }

    private ZestAdminUser ToAdminUser(ZestIdentityUser entity, string? password)
    {
        var permissions = users.GetClaimsAsync(entity).GetAwaiter().GetResult()
            .Where(c => c.Type == ZestClaimTypes.Permission)
            .Select(c => c.Value)
            .Distinct(StringComparer.Ordinal)
            .ToArray();

        return new ZestAdminUser(
            entity.UserName ?? entity.Id,
            string.IsNullOrWhiteSpace(entity.DisplayName) ? entity.UserName ?? entity.Id : entity.DisplayName,
            password ?? string.Empty,
            permissions,
            IsEnabled: !IsLockedOut(entity));
    }

    private static string Require(string value, string name)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException($"{name} gerekli.", name);
        return value.Trim();
    }

    private static IReadOnlyList<string> NormalizePermissions(IReadOnlyList<string> permissions)
    {
        var list = permissions
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Select(p => p.Trim())
            .Distinct(StringComparer.Ordinal)
            .Where(p => ZestPermissions.All.Contains(p, StringComparer.Ordinal))
            .ToArray();
        if (list.Length == 0)
            throw new ArgumentException("En az bir geçerli zest.* yetkisi gerekli.", nameof(permissions));
        return list;
    }
}
