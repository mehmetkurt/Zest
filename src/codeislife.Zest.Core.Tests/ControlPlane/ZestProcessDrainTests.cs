using codeislife.Zest.Core.ControlPlane;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.ControlPlane;

public sealed class ZestProcessDrainTests
{
    [Fact]
    public async Task Stopping_marks_readiness_not_ready()
    {
        var services = new ServiceCollection();
        services.AddZestPackageControlPlane();
        services.Configure<ZestReadinessOptions>(o =>
        {
            o.RequireDbPing = false;
            o.WarmupHttpGet = false;
        });
        services.Configure<ZestDrainOptions>(o => o.GracePeriodMs = 0);
        await using var sp = services.BuildServiceProvider();

        var drain = sp.GetRequiredService<IZestProcessDrainState>();
        var probe = sp.GetRequiredService<IZestReadinessProbe>();

        Assert.False(drain.IsStopping);
        var before = await probe.CheckAsync();
        Assert.True(before.Ready);

        drain.MarkStopping();
        Assert.True(drain.IsStopping);
        var after = await probe.CheckAsync();
        Assert.False(after.Ready);
        Assert.Contains(after.Messages, m => m.Contains("stopping", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void MarkStopping_is_idempotent()
    {
        var state = new ZestProcessDrainState();
        state.MarkStopping();
        state.MarkStopping();
        Assert.True(state.IsStopping);
    }
}
