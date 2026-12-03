namespace codeislife.Zest.Core.Auth;

/// <summary>
/// Operatör örnek ClaimMappings — Admin teşhis yüzeyi / runbook.
/// Uygulanmaz; <c>Zest:Auth:ClaimMappings</c> appsettings’te açıkça tanımlanır.
/// </summary>
public static class ZestClaimMappingExamples
{
    /// <summary>Tipik IdP role → zest.* örnek kurallar (CookieStub varsayılanında boş kalır).</summary>
    public static IReadOnlyList<ZestClaimMappingRule> RecommendedRoleMappings { get; } =
    [
        new() { SourceClaimType = "role", SourceValue = "admin", Permission = ZestPermissions.Edit },
        new() { SourceClaimType = "role", SourceValue = "admin", Permission = ZestPermissions.Publish },
        new() { SourceClaimType = "role", SourceValue = "admin", Permission = ZestPermissions.Media },
        new() { SourceClaimType = "role", SourceValue = "admin", Permission = ZestPermissions.Forms },
        new() { SourceClaimType = "role", SourceValue = "admin", Permission = ZestPermissions.ContentTypes },
        new() { SourceClaimType = "role", SourceValue = "admin", Permission = ZestPermissions.Panes },
        new() { SourceClaimType = "role", SourceValue = "admin", Permission = ZestPermissions.Updates },
        new() { SourceClaimType = "role", SourceValue = "admin", Permission = ZestPermissions.Settings },
        new() { SourceClaimType = "role", SourceValue = "admin", Permission = ZestPermissions.Users },
        new() { SourceClaimType = "role", SourceValue = "editor", Permission = ZestPermissions.Edit },
        new() { SourceClaimType = "role", SourceValue = "editor", Permission = ZestPermissions.Media },
        new() { SourceClaimType = "role", SourceValue = "editor", Permission = ZestPermissions.Forms },
        new() { SourceClaimType = "role", SourceValue = "editor", Permission = ZestPermissions.ContentTypes },
        new() { SourceClaimType = "role", SourceValue = "editor", Permission = ZestPermissions.Panes },
        new() { SourceClaimType = "role", SourceValue = "publisher", Permission = ZestPermissions.Edit },
        new() { SourceClaimType = "role", SourceValue = "publisher", Permission = ZestPermissions.Publish },
        new() { SourceClaimType = "role", SourceValue = "publisher", Permission = ZestPermissions.Media },
        new()
        {
            SourceClaimType = ZestClaimTypes.Permission,
            SourceValue = "*",
            Permission = "*"
        }
    ];
}
