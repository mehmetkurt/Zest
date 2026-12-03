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
        Assert.Equal("zest.settings", ZestPermissions.Settings);
        Assert.Equal("zest.users", ZestPermissions.Users);

        Assert.Equal("ZestCanEdit", ZestAuthPolicies.CanEdit);
        Assert.Equal("ZestCanPublish", ZestAuthPolicies.CanPublish);
        Assert.Equal("ZestCanManageMedia", ZestAuthPolicies.CanManageMedia);
        Assert.Equal("ZestCanManageForms", ZestAuthPolicies.CanManageForms);
        Assert.Equal("ZestCanManageContentTypes", ZestAuthPolicies.CanManageContentTypes);
        Assert.Equal("ZestCanManagePanes", ZestAuthPolicies.CanManagePanes);
        Assert.Equal("ZestCanRunUpdates", ZestAuthPolicies.CanRunUpdates);
        Assert.Equal("ZestCanManageSettings", ZestAuthPolicies.CanManageSettings);
        Assert.Equal("ZestCanManageUsers", ZestAuthPolicies.CanManageUsers);
        Assert.Equal("zest_permission", ZestClaimTypes.Permission);

        Assert.Equal(9, ZestPermissions.All.Count);
    }

    [Fact]
    public void List_create_update_delete_users_on_stub_store()
    {
        var store = new StubZestAdminUserStore();
        Assert.Equal(4, store.ListUsers().Count);

        var created = store.CreateUser(new ZestAdminUserCreateInput
        {
            UserName = "invitee",
            DisplayName = "Davetli",
            Password = "invitee",
            Permissions = [ZestPermissions.Edit, ZestPermissions.Media]
        });
        Assert.Equal("invitee", created.UserName);
        Assert.Equal(5, store.ListUsers().Count);

        Assert.True(store.UpdateUser("invitee", new ZestAdminUserUpdateInput
        {
            DisplayName = "Davetli Editör",
            Permissions = [ZestPermissions.Edit]
        }));
        Assert.Equal("Davetli Editör", store.FindByUserName("invitee")!.DisplayName);
        Assert.Equal([ZestPermissions.Edit], store.FindByUserName("invitee")!.Permissions);

        Assert.True(store.DeleteUser("invitee"));
        Assert.Null(store.FindByUserName("invitee"));
    }

    [Fact]
    public void Cannot_delete_last_users_manager()
    {
        var store = new StubZestAdminUserStore();
        var ex = Assert.Throws<InvalidOperationException>(() => store.DeleteUser("admin"));
        Assert.Contains("Son kullanıcı yöneticisi", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Disable_user_rejects_credentials_and_preserves_record()
    {
        var store = new StubZestAdminUserStore();
        Assert.True(store.SetUserEnabled("media", false));
        Assert.False(store.FindByUserName("media")!.IsEnabled);
        Assert.False(store.ValidateCredentials("media", "media", out var user));
        Assert.Null(user);

        Assert.True(store.SetUserEnabled("media", true));
        Assert.True(store.ValidateCredentials("media", "media", out user));
        Assert.NotNull(user);
    }

    [Fact]
    public void Cannot_disable_last_enabled_users_manager()
    {
        var store = new StubZestAdminUserStore();
        var ex = Assert.Throws<InvalidOperationException>(() => store.SetUserEnabled("admin", false));
        Assert.Contains("Son etkin kullanıcı yöneticisi", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Password_reset_via_update_keeps_enabled_flag()
    {
        var store = new StubZestAdminUserStore();
        Assert.True(store.SetUserEnabled("media", false));
        Assert.True(store.UpdateUser("media", new ZestAdminUserUpdateInput { Password = "media-reset" }));
        Assert.False(store.FindByUserName("media")!.IsEnabled);
        Assert.False(store.ValidateCredentials("media", "media-reset", out _));

        Assert.True(store.SetUserEnabled("media", true));
        Assert.True(store.ValidateCredentials("media", "media-reset", out _));
    }

    [Fact]
    public void Principal_admin_can_manage_settings_and_users()
    {
        Assert.True(_store.ValidateCredentials("admin", "admin", out var user));
        var principal = ZestAdminPrincipalFactory.Create(user!);

        Assert.True(principal.CanManageSettings());
        Assert.True(principal.CanManageUsers());
        Assert.False(ZestAdminPrincipalFactory.Create(_store.FindByUserName("editor")!).CanManageSettings());
        Assert.False(ZestAdminPrincipalFactory.Create(_store.FindByUserName("editor")!).CanManageUsers());
    }
}
