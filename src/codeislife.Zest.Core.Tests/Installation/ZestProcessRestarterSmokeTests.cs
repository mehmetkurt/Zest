using codeislife.Zest.Core.Installation;
using codeislife.Zest.Infrastructure.Installation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Installation;

public sealed class ZestProcessRestarterSmokeTests
{
    [Fact]
    public void AddZestInstallation_registers_process_restarter()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<Microsoft.Extensions.Hosting.IHostApplicationLifetime, StubLifetime>();
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Zest:Installation:Mode"] = "Interactive",
            ["Zest:Installation:DataDir"] = Path.Combine(Path.GetTempPath(), "zest-restart-smoke")
        }).Build();
        services.AddSingleton<IConfiguration>(config);
        services.AddZestInstallation(config);

        using var provider = services.BuildServiceProvider();
        var restarter = provider.GetRequiredService<IZestProcessRestarter>();
        Assert.IsType<ZestProcessRestarter>(restarter);
    }

    private sealed class StubLifetime : Microsoft.Extensions.Hosting.IHostApplicationLifetime
    {
        public CancellationToken ApplicationStarted => CancellationToken.None;
        public CancellationToken ApplicationStopped => CancellationToken.None;
        public CancellationToken ApplicationStopping => CancellationToken.None;
        public void StopApplication() { }
    }
}
