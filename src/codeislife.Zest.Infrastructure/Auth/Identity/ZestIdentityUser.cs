using Microsoft.AspNetCore.Identity;

namespace codeislife.Zest.Infrastructure.Auth.Identity;

/// <summary>ASP.NET Identity admin kullanıcısı — DisplayName + zest_permission claim’leri.</summary>
public sealed class ZestIdentityUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
}
