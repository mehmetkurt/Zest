using codeislife.Zest.Core.Auth;
using codeislife.Zest.Infrastructure.Auth;
using Xunit;

namespace codeislife.Zest.Core.Tests.Auth;

public sealed class StubZestAdminUserStoreTests
{
    private readonly StubZestAdminUserStore _store = new();

    [Fact]
    public void Editor_has_surface_caps_without_publish_or_updates()
    {
        Assert.True(_store.ValidateCredentials("editor", "editor", out var user));
        Assert.NotNull(user);
        Assert.Equal(ZestPermissions.EditorDefaults, user!.Permissions);
        Assert.Contains(ZestPermissions.Edit, user.Permissions);
        Assert.Contains(ZestPermissions.Media, user.Permissions);
        Assert.Contains(ZestPermissions.Forms, user.Permissions);
        Assert.Contains(ZestPermissions.ContentTypes, user.Permissions);
        Assert.Contains(ZestPermissions.Panes, user.Permissions);
        Assert.DoesNotContain(ZestPermissions.Publish, user.Permissions);
        Assert.DoesNotContain(ZestPermissions.Updates, user.Permissions);
    }

    [Fact]
    public void Publisher_has_edit_surfaces_and_publish()
    {
        Assert.True(_store.ValidateCredentials("publisher", "publisher", out var user));
        Assert.NotNull(user);
        Assert.Equal(ZestPermissions.PublisherDefaults, user!.Permissions);
        Assert.Contains(ZestPermissions.Publish, user.Permissions);
        Assert.DoesNotContain(ZestPermissions.Updates, user.Permissions);
    }

    [Fact]
    public void Admin_has_all_capabilities()
    {
        Assert.True(_store.ValidateCredentials("admin", "admin", out var user));
        Assert.NotNull(user);
        Assert.Equal(ZestPermissions.AdminDefaults, user!.Permissions);
        foreach (var permission in ZestPermissions.All)
            Assert.Contains(permission, user.Permissions);
    }

    [Fact]
    public void Media_user_has_media_only()
    {
        Assert.True(_store.ValidateCredentials("media", "media", out var user));
        Assert.NotNull(user);
        Assert.Equal([ZestPermissions.Media], user!.Permissions);
        Assert.DoesNotContain(ZestPermissions.Edit, user.Permissions);
        Assert.DoesNotContain(ZestPermissions.Publish, user.Permissions);
    }

    [Fact]
    public void Invalid_password_fails()
    {
        Assert.False(_store.ValidateCredentials("admin", "wrong", out var user));
        Assert.Null(user);
    }

    [Fact]
    public void Principal_editor_separates_publish_and_updates()
    {
        Assert.True(_store.ValidateCredentials("editor", "editor", out var user));
        var principal = ZestAdminPrincipalFactory.Create(user!);

        Assert.True(principal.CanEdit());
        Assert.True(principal.CanManageMedia());
        Assert.True(principal.CanManageForms());
        Assert.True(principal.CanManageContentTypes());
        Assert.True(principal.CanManagePanes());
        Assert.False(principal.CanPublish());
        Assert.False(principal.CanRunUpdates());
        Assert.Equal("Editör", principal.GetZestDisplayName());
        Assert.Equal("editor", principal.Identity?.Name);
    }

    [Fact]
    public void Principal_media_cannot_edit_pages_or_run_updates()
    {
        Assert.True(_store.ValidateCredentials("media", "media", out var user));
        var principal = ZestAdminPrincipalFactory.Create(user!);

        Assert.True(principal.CanManageMedia());
        Assert.False(principal.CanEdit());
        Assert.False(principal.CanPublish());
        Assert.False(principal.CanManageForms());
        Assert.False(principal.CanManageContentTypes());
        Assert.False(principal.CanManagePanes());
        Assert.False(principal.CanRunUpdates());
        Assert.Equal([ZestPermissions.Media], principal.GetZestPermissions());
    }

    [Fact]
    public void Principal_publisher_can_publish_but_not_updates()
    {
        Assert.True(_store.ValidateCredentials("publisher", "publisher", out var user));
        var principal = ZestAdminPrincipalFactory.Create(user!);

        Assert.True(principal.CanEdit());
        Assert.True(principal.CanPublish());
        Assert.True(principal.CanManageMedia());
        Assert.False(principal.CanRunUpdates());
    }

    [Fact]
    public void Principal_admin_can_run_updates()
    {
        Assert.True(_store.ValidateCredentials("admin", "admin", out var user));
        var principal = ZestAdminPrincipalFactory.Create(user!);

        Assert.True(principal.CanPublish());
        Assert.True(principal.CanRunUpdates());
        Assert.Equal(ZestPermissions.All.OrderBy(v => v, StringComparer.Ordinal), principal.GetZestPermissions());
    }

    [Fact]
    public void Permission_and_policy_constants_are_stable()
    {
        Assert.Equal("zest.edit", ZestPermissions.Edit);
        Assert.Equal("zest.publish", ZestPermissions.Publish);
        Assert.Equal("zest.media", ZestPermissions.Media);
        Assert.Equal("zest.forms", ZestPermissions.Forms);
        Assert.Equal("zest.content-types", ZestPermissions.ContentTypes);
        Assert.Equal("zest.panes", ZestPermissions.Panes);
        Assert.Equal("zest.updates", ZestPermissions.Updates);

        Assert.Equal("ZestCanEdit", ZestAuthPolicies.CanEdit);
        Assert.Equal("ZestCanPublish", ZestAuthPolicies.CanPublish);
        Assert.Equal("ZestCanManageMedia", ZestAuthPolicies.CanManageMedia);
        Assert.Equal("ZestCanManageForms", ZestAuthPolicies.CanManageForms);
        Assert.Equal("ZestCanManageContentTypes", ZestAuthPolicies.CanManageContentTypes);
        Assert.Equal("ZestCanManagePanes", ZestAuthPolicies.CanManagePanes);
        Assert.Equal("ZestCanRunUpdates", ZestAuthPolicies.CanRunUpdates);
        Assert.Equal("zest_permission", ZestClaimTypes.Permission);

        Assert.Equal(7, ZestPermissions.All.Count);
    }
}
