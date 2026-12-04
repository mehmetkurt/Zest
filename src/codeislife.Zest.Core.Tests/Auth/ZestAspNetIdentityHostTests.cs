using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Infrastructure.Auth;
using codeislife.Zest.Infrastructure.Auth.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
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
            Assert.True(user.IsEnabled);

            Assert.True(store.SetUserEnabled("wiretest", false));
            Assert.False(store.FindByUserName("wiretest")!.IsEnabled);
            Assert.False(store.ValidateCredentials("wiretest", "WireTest1!", out _));
            Assert.True(store.SetUserEnabled("wiretest", true));
            Assert.True(store.ValidateCredentials("wiretest", "WireTest1!", out _));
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
    public void Password_and_lockout_options_apply_to_identity_builder()
    {
        var dbPath = Path.Combine(Path.GetTempPath(), $"zest-id-opts-{Guid.NewGuid():N}.db");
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
                PasswordRequiredLength = 10,
                LockoutMaxFailedAccessAttempts = 3,
                LockoutDefaultMinutes = 30
            };

            var services = new ServiceCollection();
            services.AddLogging();
            services.AddSingleton<IConfiguration>(config);
            services.AddZestAspNetIdentityStore(config, identityOptions);
            services.AddAuthentication().AddCookie();
            services.AddHttpContextAccessor();

            using var provider = services.BuildServiceProvider();
            var opts = provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<IdentityOptions>>().Value;
            Assert.Equal(10, opts.Password.RequiredLength);
            Assert.Equal(3, opts.Lockout.MaxFailedAccessAttempts);
            Assert.Equal(TimeSpan.FromMinutes(30), opts.Lockout.DefaultLockoutTimeSpan);
            Assert.Same(identityOptions, provider.GetRequiredService<ZestAspNetIdentityOptions>());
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

    [Fact]
    public void AddZestAspNetIdentityStore_postgresql_registers_npgsql()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:ZestIdentity"] =
                    "Host=127.0.0.1;Database=zest_identity;Username=zest;Password=zest",
                ["Zest:Auth:AspNetIdentity:Provider"] = "PostgreSql"
            })
            .Build();

        var identityOptions = new ZestAspNetIdentityOptions
        {
            HostWiringComplete = true,
            Provider = ZestPersistenceProvider.PostgreSql,
            ConnectionStringName = "ZestIdentity"
        };

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(config);
        services.AddZestAspNetIdentityStore(config, identityOptions);
        services.AddAuthentication().AddCookie();
        services.AddHttpContextAccessor();

        using var sp = services.BuildServiceProvider();
        using var scope = sp.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ZestIdentityDbContext>();
        Assert.Equal("Npgsql.EntityFrameworkCore.PostgreSQL", db.Database.ProviderName);
    }

    [Fact]
    public void ResolveProvider_inherits_zest_persistence_when_identity_provider_unset()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Zest:Persistence:Provider"] = "PostgreSql"
            })
            .Build();

        var resolved = ZestIdentityServiceCollectionExtensions.ResolveProvider(
            config,
            new ZestAspNetIdentityOptions());
        Assert.Equal(ZestPersistenceProvider.PostgreSql, resolved);
    }

    [Fact]
    public void ResolveRelationalProvider_coerces_mongo_persistence_to_sqlite_for_path_a()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Zest:Persistence:Provider"] = "MongoDb"
            })
            .Build();

        var resolved = ZestIdentityServiceCollectionExtensions.ResolveRelationalProvider(
            config,
            new ZestAspNetIdentityOptions());
        Assert.Equal(ZestPersistenceProvider.Sqlite, resolved);
    }

    [Fact]
    public void AddZestAspNetIdentityStore_explicit_mongodb_provider_fails_with_guidance()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:ZestIdentity"] = "Data Source=:memory:"
            })
            .Build();

        var identityOptions = new ZestAspNetIdentityOptions
        {
            HostWiringComplete = true,
            Provider = ZestPersistenceProvider.MongoDb
        };

        var services = new ServiceCollection();
        var ex = Assert.Throws<InvalidOperationException>(
            () => services.AddZestAspNetIdentityStore(config, identityOptions));
        Assert.Contains("IdentityStore=Mongo", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void AddZestIdentityStore_mongo_registers_document_admin_store()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Zest"] = "mongodb://localhost:27017/zest_identity_di",
                ["Zest:Auth:IdentityStore"] = "Mongo"
            })
            .Build();

        var identityOptions = new ZestAspNetIdentityOptions { HostWiringComplete = true };
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestIdentityStore(config, identityOptions, ZestIdentityStoreKind.Mongo);

        using var provider = services.BuildServiceProvider();
        Assert.IsType<codeislife.Zest.Infrastructure.Auth.Identity.Mongo.MongoZestAdminUserStore>(
            provider.GetRequiredService<IZestAdminUserStore>());
        Assert.Null(provider.GetService<UserManager<ZestIdentityUser>>());
        Assert.Null(provider.GetService<ZestIdentityDbContext>());
    }

    [Fact]
    public void Auth_options_default_identity_store_is_relational()
    {
        var options = new ZestAuthOptions
        {
            Mode = ZestAuthMode.AspNetIdentity,
            AspNetIdentity = new ZestAspNetIdentityOptions { HostWiringComplete = true }
        };
        options.Validate();
        Assert.Equal(ZestIdentityStoreKind.Relational, options.IdentityStore);
    }

    [Fact]
    public void AddZestAspNetIdentityStore_postgres_missing_connection_string_fails()
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection().Build();
        var identityOptions = new ZestAspNetIdentityOptions
        {
            HostWiringComplete = true,
            Provider = ZestPersistenceProvider.PostgreSql
        };

        var services = new ServiceCollection();
        var ex = Assert.Throws<InvalidOperationException>(
            () => services.AddZestAspNetIdentityStore(config, identityOptions));
        Assert.Contains("connection string", ex.Message, StringComparison.OrdinalIgnoreCase);
    }
}
