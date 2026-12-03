using codeislife.Zest.Core.Auth;
using codeislife.Zest.Infrastructure.Auth;
using codeislife.Zest.Infrastructure.Auth.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Auth;

/// <summary>Phase 7 · AspNetIdentity host wiring — AddIdentity + EF store + HostWiringComplete yolu.</summary>
public sealed class ZestAspNetIdentityHostTests
{
    [Fact]
    public async Task AddZestAspNetIdentityStore_registers_user_manager_and_admin_store()
    {
        var dbPath = Path.Combine(Path.GetTempPath(), $"zest-id-test-{Guid.NewGuid():N}.db");
        try
        {
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:ZestIdentity"] = $"Data Source={dbPath}"
                })
                .Build();

            var identityOptions = new ZestAspNetIdentityOptions
            {
                HostWiringComplete = true,
                ConnectionStringName = "ZestIdentity",
                RequireConfirmedAccount = false
            };

            var services = new ServiceCollection();
            services.AddLogging();
            services.AddSingleton<IConfiguration>(config);
            services.AddZestAspNetIdentityStore(config, identityOptions);
            // Cookie scheme for AddIdentity SignInManager resolve path
            services.AddAuthentication().AddCookie();
            services.AddHttpContextAccessor();

            await using var provider = services.BuildServiceProvider();
            await using var scope = provider.CreateAsyncScope();

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ZestIdentityUser>>();
            var store = scope.ServiceProvider.GetRequiredService<IZestAdminUserStore>();
            Assert.IsType<ZestIdentityAdminUserStore>(store);

            var db = scope.ServiceProvider.GetRequiredService<ZestIdentityDbContext>();
            await db.Database.EnsureCreatedAsync();

            var created = await userManager.CreateAsync(
                new ZestIdentityUser
                {
                    UserName = "wiretest",
                    Email = "wiretest@zest.local",
                    EmailConfirmed = true,
                    DisplayName = "Wire Test"
                },
                "WireTest1!");
            Assert.True(created.Succeeded, string.Join("; ", created.Errors.Select(e => e.Description)));

            await userManager.AddClaimAsync(
                (await userManager.FindByNameAsync("wiretest"))!,
                new System.Security.Claims.Claim(ZestClaimTypes.Permission, ZestPermissions.Edit));

            Assert.True(store.ValidateCredentials("wiretest", "WireTest1!", out var user));
            Assert.NotNull(user);
            Assert.Equal("wiretest", user!.UserName);
            Assert.Contains(ZestPermissions.Edit, user.Permissions);
        }
        finally
        {
            try
            {
                if (File.Exists(dbPath))
                    File.Delete(dbPath);
            }
            catch
            {
                // ignore
            }
        }
    }

    [Fact]
    public void HostWiringComplete_false_still_validates_only_via_options()
    {
        var options = new ZestAuthOptions
        {
            Mode = ZestAuthMode.AspNetIdentity,
            AspNetIdentity = new ZestAspNetIdentityOptions { HostWiringComplete = false }
        };
        Assert.Throws<InvalidOperationException>(options.Validate);

        options.AspNetIdentity.HostWiringComplete = true;
        options.Validate();
        Assert.Equal("ZestIdentity", options.AspNetIdentity.ConnectionStringName);
    }

    [Fact]
    public void Stub_store_remains_available_without_identity_registration()
    {
        var services = new ServiceCollection();
        services.AddSingleton<IZestAdminUserStore, StubZestAdminUserStore>();
        using var provider = services.BuildServiceProvider();
        Assert.IsType<StubZestAdminUserStore>(provider.GetRequiredService<IZestAdminUserStore>());
        Assert.Null(provider.GetService<UserManager<ZestIdentityUser>>());
    }
}
