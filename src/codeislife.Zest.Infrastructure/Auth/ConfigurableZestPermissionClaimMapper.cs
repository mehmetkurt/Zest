using System.Security.Claims;
using codeislife.Zest.Core.Auth;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Infrastructure.Auth;

/// <summary>
/// <c>Zest:Auth:ClaimMappings</c> + mevcut <c>zest_permission</c> claim passthrough.
/// Cookie stub principal'ları zaten permission taşır; OIDC/Identity için mapping uygular.
/// </summary>
public sealed class ConfigurableZestPermissionClaimMapper(IOptions<ZestAuthOptions> options)
    : IZestPermissionClaimMapper
{
    private readonly ZestAuthOptions _options = options.Value;

    public IReadOnlyList<string> MapPermissions(ClaimsPrincipal principal)
    {
        ArgumentNullException.ThrowIfNull(principal);

        var permissions = new HashSet<string>(StringComparer.Ordinal);

        foreach (var existing in principal.FindAll(ZestClaimTypes.Permission))
        {
            if (!string.IsNullOrWhiteSpace(existing.Value))
                permissions.Add(existing.Value);
        }

        foreach (var rule in _options.ClaimMappings)
        {
            if (string.IsNullOrWhiteSpace(rule.SourceClaimType))
                continue;

            var isPassthrough = string.Equals(rule.Permission, "*", StringComparison.Ordinal)
                || (string.Equals(rule.SourceClaimType, ZestClaimTypes.Permission, StringComparison.Ordinal)
                    && string.Equals(rule.SourceValue, "*", StringComparison.Ordinal)
                    && string.IsNullOrWhiteSpace(rule.Permission));

            foreach (var claim in principal.FindAll(rule.SourceClaimType))
            {
                if (string.IsNullOrWhiteSpace(claim.Value))
                    continue;

                var valueMatches = string.Equals(rule.SourceValue, "*", StringComparison.Ordinal)
                    || string.Equals(rule.SourceValue, claim.Value, StringComparison.Ordinal);

                if (!valueMatches)
                    continue;

                if (isPassthrough
                    || (string.Equals(rule.SourceClaimType, ZestClaimTypes.Permission, StringComparison.Ordinal)
                        && string.Equals(rule.Permission, "*", StringComparison.Ordinal)))
                {
                    permissions.Add(claim.Value);
                    continue;
                }

                if (!string.IsNullOrWhiteSpace(rule.Permission))
                    permissions.Add(rule.Permission);
            }
        }

        return permissions
            .OrderBy(v => v, StringComparer.Ordinal)
            .ToArray();
    }

    public ClaimsPrincipal EnrichWithPermissions(ClaimsPrincipal principal)
    {
        ArgumentNullException.ThrowIfNull(principal);

        var mapped = MapPermissions(principal);
        if (mapped.Count == 0)
            return principal;

        var existing = new HashSet<string>(
            principal.FindAll(ZestClaimTypes.Permission).Select(c => c.Value),
            StringComparer.Ordinal);

        var missing = mapped.Where(p => !existing.Contains(p)).ToArray();
        if (missing.Length == 0)
            return principal;

        var identity = principal.Identities.FirstOrDefault(i => i.IsAuthenticated)
            ?? principal.Identity as ClaimsIdentity
            ?? new ClaimsIdentity();

        var clone = new ClaimsIdentity(identity);
        foreach (var permission in missing)
            clone.AddClaim(new Claim(ZestClaimTypes.Permission, permission));

        return new ClaimsPrincipal(clone);
    }
}
