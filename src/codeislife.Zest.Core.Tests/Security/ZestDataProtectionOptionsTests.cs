using codeislife.Zest.Core.Security;
using codeislife.Zest.Infrastructure.Security;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Xunit;

namespace codeislife.Zest.Core.Tests.Security;

public sealed class ZestDataProtectionOptionsTests
{
    [Fact]
    public void AddZestDataProtection_sets_application_name_and_key_path()
    {
        var keyDir = Path.Combine(Path.GetTempPath(), "zest-dp-" + Guid.NewGuid().ToString("N"));
        var contentRoot = Path.Combine(Path.GetTempPath(), "zest-dp-root-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(contentRoot);

        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Zest:DataProtection:Enabled"] = "true",
                ["Zest:DataProtection:ApplicationName"] = "Zest.Shared",
                ["Zest:DataProtection:KeyPath"] = keyDir
            })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        var env = new FakeEnv(contentRoot);
        services.AddSingleton<IHostEnvironment>(env);
        services.AddZestDataProtection(config, env);
        using var sp = services.BuildServiceProvider();

        var opts = sp.GetRequiredService<IOptions<ZestDataProtectionOptions>>().Value;
        Assert.Equal("Zest.Shared", opts.ApplicationName);
        Assert.True(Directory.Exists(keyDir));

        var protector = sp.GetRequiredService<IDataProtectionProvider>()
            .CreateProtector("test");
        var once = protector.Protect("ping");
        Assert.Equal("ping", protector.Unprotect(once));
    }

    private sealed class FakeEnv(string contentRoot) : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;
        public string ApplicationName { get; set; } = "Zest.Test";
        public string ContentRootPath { get; set; } = contentRoot;
        public IFileProvider ContentRootFileProvider { get; set; } =
            new PhysicalFileProvider(contentRoot);
    }
}
