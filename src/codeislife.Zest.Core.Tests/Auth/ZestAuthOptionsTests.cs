using codeislife.Zest.Core.Auth;
using Xunit;

namespace codeislife.Zest.Core.Tests.Auth;

public sealed class ZestAuthOptionsTests
{
    [Fact]
    public void Default_mode_is_cookie_stub_and_validates()
    {
        var options = new ZestAuthOptions();
        Assert.Equal(ZestAuthMode.CookieStub, options.Mode);
        options.Validate();
    }

    [Fact]
    public void OpenIdConnect_without_authority_throws()
    {
        var options = new ZestAuthOptions
        {
            Mode = ZestAuthMode.OpenIdConnect,
            OpenIdConnect = new ZestOpenIdConnectOptions
            {
                Authority = "",
                ClientId = "zest-admin"
            }
        };

        var ex = Assert.Throws<InvalidOperationException>(options.Validate);
        Assert.Contains("Authority", ex.Message, StringComparison.Ordinal);
        Assert.Contains("CookieStub", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void OpenIdConnect_without_client_id_throws()
    {
        var options = new ZestAuthOptions
        {
            Mode = ZestAuthMode.OpenIdConnect,
            OpenIdConnect = new ZestOpenIdConnectOptions
            {
                Authority = "https://idp.example.com/",
                ClientId = "  "
            }
        };

        var ex = Assert.Throws<InvalidOperationException>(options.Validate);
        Assert.Contains("ClientId", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void OpenIdConnect_with_authority_and_client_id_validates()
    {
        var options = new ZestAuthOptions
        {
            Mode = ZestAuthMode.OpenIdConnect,
            OpenIdConnect = new ZestOpenIdConnectOptions
            {
                Authority = "https://idp.example.com/",
                ClientId = "zest-admin"
            }
        };

        options.Validate();
    }

    [Fact]
    public void AspNetIdentity_without_host_wiring_throws()
    {
        var options = new ZestAuthOptions
        {
            Mode = ZestAuthMode.AspNetIdentity,
            AspNetIdentity = new ZestAspNetIdentityOptions { HostWiringComplete = false }
        };

        var ex = Assert.Throws<InvalidOperationException>(options.Validate);
        Assert.Contains("HostWiringComplete", ex.Message, StringComparison.Ordinal);
        Assert.Contains("CookieStub", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AspNetIdentity_with_host_wiring_validates()
    {
        var options = new ZestAuthOptions
        {
            Mode = ZestAuthMode.AspNetIdentity,
            AspNetIdentity = new ZestAspNetIdentityOptions { HostWiringComplete = true }
        };

        options.Validate();
    }

    [Fact]
    public void Section_name_is_stable()
    {
        Assert.Equal("Zest:Auth", ZestAuthOptions.SectionName);
        Assert.Equal(0, (int)ZestAuthMode.CookieStub);
        Assert.Equal(1, (int)ZestAuthMode.OpenIdConnect);
        Assert.Equal(2, (int)ZestAuthMode.AspNetIdentity);
    }
}
