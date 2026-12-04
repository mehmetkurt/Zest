using codeislife.Zest.Core.Auth;
using codeislife.Zest.Infrastructure.Auth.Identity;
using codeislife.Zest.Infrastructure.Auth.Identity.Mongo;
using EphemeralMongo;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Xunit;

namespace codeislife.Zest.Core.Tests.Auth;

public sealed class MongoZestAdminUserStoreTests
{
    [Fact]
    public async Task Mongo_admin_store_crud_and_credentials_round_trip()
    {
        await using var harness = await MongoIdentityHarness.CreateAsync(runInitializer: true);

        var store = harness.Services.GetRequiredService<IZestAdminUserStore>();
        Assert.IsType<MongoZestAdminUserStore>(store);

        Assert.True(store.ValidateCredentials("admin", ZestAspNetIdentityOptions.DefaultSeedAdminPassword, out var admin));
        Assert.NotNull(admin);
        Assert.Contains(ZestPermissions.Users, admin!.Permissions);

        var created = store.CreateUser(new ZestAdminUserCreateInput
        {
            UserName = "ops",
            DisplayName = "Ops",
            Password = "OpsPass1!",
            Permissions = [ZestPermissions.Edit, ZestPermissions.Media]
        });
        Assert.Equal("ops", created.UserName);
        Assert.True(store.ValidateCredentials("OPS", "OpsPass1!", out var loaded));
        Assert.Equal("Ops", loaded!.DisplayName);

        Assert.True(store.UpdateUser("ops", new ZestAdminUserUpdateInput
        {
            DisplayName = "Ops Updated",
            Permissions = [ZestPermissions.Edit, ZestPermissions.Media, ZestPermissions.Forms]
        }));
        Assert.Equal("Ops Updated", store.FindByUserName("ops")!.DisplayName);

        Assert.True(store.SetUserEnabled("ops", false));
        Assert.False(store.ValidateCredentials("ops", "OpsPass1!", out _));
        Assert.True(store.SetUserEnabled("ops", true));
        Assert.True(store.ValidateCredentials("ops", "OpsPass1!", out _));

        Assert.True(store.DeleteUser("ops"));
        Assert.Null(store.FindByUserName("ops"));
    }

    private sealed class MongoIdentityHarness : IAsyncDisposable
    {
        private readonly IMongoRunner _runner;
        public required ServiceProvider Services { get; init; }

        private MongoIdentityHarness(IMongoRunner runner) => _runner = runner;

        public static async Task<MongoIdentityHarness> CreateAsync(bool runInitializer = false)
        {
            var runner = await MongoRunner.RunAsync().ConfigureAwait(false);
            var cs = $"{runner.ConnectionString.TrimEnd('/')}/zest_identity_tests";

            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:Zest"] = cs,
                    ["Zest:Auth:IdentityStore"] = "Mongo"
                })
                .Build();

            var identityOptions = new ZestAspNetIdentityOptions
            {
                HostWiringComplete = true,
                ConnectionStringName = "Zest"
            };

            var services = new ServiceCollection();
            services.AddLogging();
            services.AddSingleton<IHostEnvironment>(new FakeHostEnvironment());
            services.AddZestMongoAdminUserStore(config, identityOptions);

            var provider = services.BuildServiceProvider();
            if (runInitializer)
            {
                var initializer = new MongoZestAdminUserInitializer(
                    provider.GetRequiredService<IServiceScopeFactory>(),
                    identityOptions,
                    provider.GetRequiredService<IHostEnvironment>(),
                    provider.GetRequiredService<ILogger<MongoZestAdminUserInitializer>>());
                await initializer.StartAsync(CancellationToken.None).ConfigureAwait(false);
            }

            return new MongoIdentityHarness(runner) { Services = provider };
        }

        public async ValueTask DisposeAsync()
        {
            await Services.DisposeAsync().ConfigureAwait(false);
            _runner.Dispose();
        }
    }

    private sealed class FakeHostEnvironment : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;
        public string ApplicationName { get; set; } = "Zest.Tests";
        public string ContentRootPath { get; set; } = AppContext.BaseDirectory;
        public Microsoft.Extensions.FileProviders.IFileProvider ContentRootFileProvider { get; set; } =
            new Microsoft.Extensions.FileProviders.NullFileProvider();
    }
}
