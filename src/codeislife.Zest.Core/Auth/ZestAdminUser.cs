namespace codeislife.Zest.Core.Auth;

/// <summary>Admin stub kullanıcısı — prod IdP değil; cookie/JWT veya Identity stub için.</summary>
public sealed record ZestAdminUser(
    string UserName,
    string DisplayName,
    string Password,
    IReadOnlyList<string> Permissions,
    bool IsEnabled = true);
