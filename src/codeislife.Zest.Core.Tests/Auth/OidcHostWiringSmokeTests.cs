using Xunit;

namespace codeislife.Zest.Core.Tests.Auth;

/// <summary>
/// Phase 8 madde 15 — Admin host OIDC wiring smoke (AddZestAdminAuth → AddOpenIdConnectAuth).
/// Canlı IdP yok; Web.Admin kaynak sözleşmesi.
/// </summary>
public sealed class OidcHostWiringSmokeTests
{
    [Fact]
    public void Admin_auth_extensions_wire_oidc_challenge_and_token_validated_enrichment()
    {
        var root = FindRepoRoot();
        var extensions = Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Auth", "ZestAdminAuthExtensions.cs");
        var program = Path.Combine(
            root, "src", "codeislife.Zest.Web.Admin", "Program.cs");

        Assert.True(File.Exists(extensions));
        Assert.True(File.Exists(program));

        var host = File.ReadAllText(extensions);
        Assert.Contains("AddZestAdminAuth", host, StringComparison.Ordinal);
        Assert.Contains("ZestAuthMode.OpenIdConnect", host, StringComparison.Ordinal);
        Assert.Contains("AddOpenIdConnectAuth", host, StringComparison.Ordinal);
        Assert.Contains("AddOpenIdConnect", host, StringComparison.Ordinal);
        Assert.Contains("DefaultChallengeScheme = OpenIdConnectScheme", host, StringComparison.Ordinal);
        Assert.Contains("OnTokenValidated", host, StringComparison.Ordinal);
        Assert.Contains("EnrichWithPermissions", host, StringComparison.Ordinal);
        Assert.Contains("IZestPermissionClaimMapper", host, StringComparison.Ordinal);
        Assert.Contains("ChallengeOpenIdConnectAsync", host, StringComparison.Ordinal);
        Assert.Contains("SignOutAsync(OpenIdConnectScheme)", host, StringComparison.Ordinal);

        Assert.Contains("AddZestAdminAuth", File.ReadAllText(program), StringComparison.Ordinal);
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "codeislife.Zest.slnx")))
                return dir.FullName;
            dir = dir.Parent;
        }

        throw new InvalidOperationException("Repo kökü bulunamadı.");
    }
}
