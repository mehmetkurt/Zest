using System.Security.Claims;
using codeislife.Zest.Core.Auth;
using codeislife.Zest.Infrastructure.Auth;
using Microsoft.Extensions.Options;
using Xunit;

namespace codeislife.Zest.Core.Tests.Auth;

/// <summary>
/// Phase 8 madde 9 — OIDC challenge sonrası role → zest_permission (OnTokenValidated / transformation).
/// Canlı IdP yok; CookieStub varsayılan kalır.
/// </summary>
public sealed class OidcClaimMappingSmokeTests
{
    [Fact]
    public void OnTokenValidated_path_enriches_role_editor_to_edit_and_media()
    {
        var options = new ZestAuthOptions
        {
            Mode = ZestAuthMode.OpenIdConnect,
            OpenIdConnect =
            {
                Authority = "https://idp.example.test/",
                ClientId = "zest-admin"
            },
            ClaimMappings = ZestClaimMappingExamples.RecommendedRoleMappings.ToList()
        };
        options.Validate();

        var mapper = new ConfigurableZestPermissionClaimMapper(Options.Create(options));
        var idpPrincipal = new ClaimsPrincipal(new ClaimsIdentity(
            [
                new Claim("role", "editor"),
                new Claim("name", "oidc-editor"),
                new Claim("sub", "user-1")
            ],
            authenticationType: "OpenIdConnect"));

        // Host: OpenIdConnectEvents.OnTokenValidated → EnrichWithPermissions
        // (+ IClaimsTransformation aynı mapper’ı çağırır)
        var enriched = mapper.EnrichWithPermissions(idpPrincipal);

        Assert.True(enriched.CanEdit());
        Assert.True(enriched.CanManageMedia());
        Assert.True(enriched.CanManageForms());
        Assert.False(enriched.CanPublish());
        Assert.False(enriched.CanManageUsers());
        Assert.Contains(
            enriched.FindAll(ZestClaimTypes.Permission).Select(c => c.Value),
            p => p == ZestPermissions.Edit);
    }

    [Fact]
    public void Publisher_role_maps_edit_and_publish()
    {
        var options = new ZestAuthOptions
        {
            ClaimMappings =
            [
                new ZestClaimMappingRule
                {
                    SourceClaimType = "role",
                    SourceValue = "publisher",
                    Permission = ZestPermissions.Publish
                },
                new ZestClaimMappingRule
                {
                    SourceClaimType = "role",
                    SourceValue = "publisher",
                    Permission = ZestPermissions.Edit
                }
            ]
        };

        var mapper = new ConfigurableZestPermissionClaimMapper(Options.Create(options));
        var principal = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim("role", "publisher")],
            "OpenIdConnect"));

        var enriched = mapper.EnrichWithPermissions(principal);
        Assert.True(enriched.CanPublish());
        Assert.True(enriched.CanEdit());
    }

    [Fact]
    public void Recommended_examples_include_passthrough_and_admin_users()
    {
        var examples = ZestClaimMappingExamples.RecommendedRoleMappings;
        Assert.Contains(examples, r =>
            r.SourceClaimType == ZestClaimTypes.Permission
            && r.SourceValue == "*"
            && r.Permission == "*");
        Assert.Contains(examples, r =>
            r.SourceValue == "admin" && r.Permission == ZestPermissions.Users);
        Assert.True(examples.Count >= 10);
    }

    [Fact]
    public void OpenIdConnect_validate_still_requires_authority_and_client()
    {
        var incomplete = new ZestAuthOptions { Mode = ZestAuthMode.OpenIdConnect };
        Assert.Throws<InvalidOperationException>(() => incomplete.Validate());

        var ok = new ZestAuthOptions
        {
            Mode = ZestAuthMode.OpenIdConnect,
            OpenIdConnect = { Authority = "https://idp.test", ClientId = "c" },
            ClaimMappings = [.. ZestClaimMappingExamples.RecommendedRoleMappings]
        };
        ok.Validate();
    }
}
