using codeislife.Zest.Core.Auth;
using codeislife.Zest.Infrastructure.Auth;
using Xunit;

namespace codeislife.Zest.Core.Tests.Auth;

public sealed class StubZestAdminUserStoreTests
{
    private readonly StubZestAdminUserStore _store = new();

    [Fact]
    public void Editor_has_edit_only()
    {
        Assert.True(_store.ValidateCredentials("editor", "editor", out var user));
        Assert.NotNull(user);
        Assert.Contains(ZestPermissions.Edit, user!.Permissions);
        Assert.DoesNotContain(ZestPermissions.Publish, user.Permissions);
    }

    [Fact]
    public void Publisher_has_edit_and_publish()
    {
        Assert.True(_store.ValidateCredentials("publisher", "publisher", out var user));
        Assert.NotNull(user);
        Assert.Contains(ZestPermissions.Edit, user!.Permissions);
        Assert.Contains(ZestPermissions.Publish, user.Permissions);
    }

    [Fact]
    public void Invalid_password_fails()
    {
        Assert.False(_store.ValidateCredentials("admin", "wrong", out var user));
        Assert.Null(user);
    }

    [Fact]
    public void Principal_edit_without_publish_separates_capabilities()
    {
        Assert.True(_store.ValidateCredentials("editor", "editor", out var user));
        var principal = ZestAdminPrincipalFactory.Create(user!);

        Assert.True(principal.CanEdit());
        Assert.False(principal.CanPublish());
        Assert.Equal("Editör", principal.GetZestDisplayName());
        Assert.Equal("editor", principal.Identity?.Name);
        Assert.True(principal.HasClaim(ZestClaimTypes.Permission, ZestPermissions.Edit));
        Assert.False(principal.HasClaim(ZestClaimTypes.Permission, ZestPermissions.Publish));
    }

    [Fact]
    public void Principal_publisher_can_publish()
    {
        Assert.True(_store.ValidateCredentials("publisher", "publisher", out var user));
        var principal = ZestAdminPrincipalFactory.Create(user!);

        Assert.True(principal.CanEdit());
        Assert.True(principal.CanPublish());
    }

    [Fact]
    public void Permission_and_policy_constants_are_stable()
    {
        Assert.Equal("zest.edit", ZestPermissions.Edit);
        Assert.Equal("zest.publish", ZestPermissions.Publish);
        Assert.Equal("ZestCanEdit", ZestAuthPolicies.CanEdit);
        Assert.Equal("ZestCanPublish", ZestAuthPolicies.CanPublish);
        Assert.Equal("zest_permission", ZestClaimTypes.Permission);
    }
}
