using codeislife.Zest.Core.Installation;
using Xunit;

namespace codeislife.Zest.Core.Tests.Installation;

public sealed class ZestInstallationGateTests
{
    [Fact]
    public void Gate_active_when_interactive_and_not_installed()
    {
        Assert.True(ZestInstallationGateEvaluator.IsGateActive(
            ZestInstallationMode.Interactive,
            envCompleted: false,
            markerCompleted: false));
    }

    [Fact]
    public void Gate_inactive_when_preconfigured()
    {
        Assert.False(ZestInstallationGateEvaluator.IsGateActive(
            ZestInstallationMode.Preconfigured,
            envCompleted: false,
            markerCompleted: false));
    }

    [Fact]
    public void Gate_inactive_when_marker_or_env_completed()
    {
        Assert.False(ZestInstallationGateEvaluator.IsGateActive(
            ZestInstallationMode.Interactive,
            envCompleted: true,
            markerCompleted: false));
        Assert.False(ZestInstallationGateEvaluator.IsGateActive(
            ZestInstallationMode.Interactive,
            envCompleted: false,
            markerCompleted: true));
    }

    [Theory]
    [InlineData("/admin/setup", true)]
    [InlineData("/admin/setup/", true)]
    [InlineData("/admin/setup/index", true)]
    [InlineData("/admin/account/login", true)]
    [InlineData("/admin/account/logout", true)]
    [InlineData("/admin/account/denied", true)]
    [InlineData("/admin/api/settings/installation", true)]
    [InlineData("/admin/api/settings/installation/probe", true)]
    [InlineData("/admin/setup/probe", true)]
    [InlineData("/admin/error", true)]
    [InlineData("/admin", false)]
    [InlineData("/admin/dashboard", false)]
    [InlineData("/admin/settings/installation", false)]
    [InlineData("/admin/api/me", false)]
    [InlineData("/admin/pages", false)]
    public void Allowed_paths(string path, bool allowed)
        => Assert.Equal(allowed, ZestInstallationGateEvaluator.IsAllowedPath(path));
}
