using codeislife.Zest.Core.Installation;
using Xunit;

namespace codeislife.Zest.Core.Tests.Installation;

public sealed class ZestInstallationWizardStepsTests
{
    [Fact]
    public void Next_skips_admin_password_when_not_aspnetidentity()
    {
        Assert.Equal(
            ZestInstallationWizardSteps.Recipe,
            ZestInstallationWizardSteps.Next(ZestInstallationWizardSteps.Auth, "CookieStub"));
        Assert.Equal(
            ZestInstallationWizardSteps.AdminPassword,
            ZestInstallationWizardSteps.Next(ZestInstallationWizardSteps.Auth, "AspNetIdentity"));
    }

    [Fact]
    public void Previous_skips_admin_password_when_not_aspnetidentity()
    {
        Assert.Equal(
            ZestInstallationWizardSteps.Auth,
            ZestInstallationWizardSteps.Previous(ZestInstallationWizardSteps.Recipe, "OpenIdConnect"));
        Assert.Equal(
            ZestInstallationWizardSteps.AdminPassword,
            ZestInstallationWizardSteps.Previous(ZestInstallationWizardSteps.Recipe, "AspNetIdentity"));
    }

    [Theory]
    [InlineData("AspNetIdentity", true)]
    [InlineData("aspnetidentity", true)]
    [InlineData("CookieStub", false)]
    [InlineData(null, false)]
    public void IsAspNetIdentity(string? mode, bool expected) =>
        Assert.Equal(expected, ZestInstallationWizardSteps.IsAspNetIdentity(mode));
}
