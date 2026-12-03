using System.Security.Claims;
using codeislife.Zest.Core.Auth;
using codeislife.Zest.Infrastructure.Auth;
using Microsoft.Extensions.Options;
using Xunit;

namespace codeislife.Zest.Core.Tests.Auth;

public sealed class ConfigurableZestPermissionClaimMapperTests
{
    [Fact]
    public void Maps_role_claims_to_zest_permissions()
    {
        var options = new ZestAuthOptions
        {
            ClaimMappings =
            [
                new ZestClaimMappingRule
                {
                    SourceClaimType = "role",
                    SourceValue = "editor",
                    Permission = ZestPermissions.Edit
                },
                new ZestClaimMappingRule
                {
                    SourceClaimType = "role",
                    SourceValue = "editor",
                    Permission = ZestPermissions.Media
                },
                new ZestClaimMappingRule
                {
                    SourceClaimType = "role",
                    SourceValue = "publisher",
                    Permission = ZestPermissions.Publish
                }
            ]
        };

        var mapper = new ConfigurableZestPermissionClaimMapper(Options.Create(options));
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim("role", "editor"),
            new Claim(ClaimTypes.Name, "alice")
        ], "oidc"));

        var permissions = mapper.MapPermissions(principal);

        Assert.Equal(
            new[] { ZestPermissions.Edit, ZestPermissions.Media }.OrderBy(v => v, StringComparer.Ordinal),
            permissions);
        Assert.DoesNotContain(ZestPermissions.Publish, permissions);
    }

    [Fact]
    public void Passthrough_existing_zest_permission_claims()
    {
        var options = new ZestAuthOptions
        {
            ClaimMappings =
            [
                new ZestClaimMappingRule
                {
                    SourceClaimType = ZestClaimTypes.Permission,
                    SourceValue = "*",
                    Permission = "*"
                }
            ]
        };

        var mapper = new ConfigurableZestPermissionClaimMapper(Options.Create(options));
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim(ZestClaimTypes.Permission, ZestPermissions.Edit),
            new Claim(ZestClaimTypes.Permission, ZestPermissions.Updates)
        ], "oidc"));

        Assert.Equal(
            new[] { ZestPermissions.Edit, ZestPermissions.Updates }.OrderBy(v => v, StringComparer.Ordinal),
            mapper.MapPermissions(principal));
    }

    [Fact]
    public void Enrich_adds_missing_permission_claims_idempotently()
    {
        var options = new ZestAuthOptions
        {
            ClaimMappings =
            [
                new ZestClaimMappingRule
                {
                    SourceClaimType = "role",
                    SourceValue = "admin",
                    Permission = ZestPermissions.Updates
                }
            ]
        };

        var mapper = new ConfigurableZestPermissionClaimMapper(Options.Create(options));
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
        [
            new Claim("role", "admin"),
            new Claim(ZestClaimTypes.Permission, ZestPermissions.Edit)
        ], authenticationType: "oidc"));

        var enriched = mapper.EnrichWithPermissions(principal);
        Assert.True(enriched.CanEdit());
        Assert.True(enriched.CanRunUpdates());

        var again = mapper.EnrichWithPermissions(enriched);
        Assert.Equal(enriched.GetZestPermissions(), again.GetZestPermissions());
    }

    [Fact]
    public void Cookie_stub_principal_unchanged_without_mappings()
    {
        var store = new StubZestAdminUserStore();
        Assert.True(store.ValidateCredentials("editor", "editor", out var user));
        var principal = ZestAdminPrincipalFactory.Create(user!);

        var mapper = new ConfigurableZestPermissionClaimMapper(Options.Create(new ZestAuthOptions()));
        var enriched = mapper.EnrichWithPermissions(principal);

        Assert.Equal(principal.GetZestPermissions(), enriched.GetZestPermissions());
        Assert.True(enriched.CanEdit());
        Assert.False(enriched.CanPublish());
    }
}
