using codeislife.Zest.Core.Features;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Features;

public sealed class ZestFeatureMvcPartExtensionsTests
{
    [Fact]
    public void AddZestFeatureMvcPart_is_noop_without_application_part_manager()
    {
        var services = new ServiceCollection();
        var added = services.AddZestFeatureMvcPart(typeof(ZestFeatureMvcPartExtensionsTests).Assembly);

        Assert.False(added);
        Assert.DoesNotContain(services, sd => sd.ServiceType == typeof(ApplicationPartManager));
    }

    [Fact]
    public void AddZestFeatureMvcPart_registers_assembly_part_once()
    {
        var services = new ServiceCollection();
        var manager = new ApplicationPartManager();
        services.AddSingleton(manager);

        var assembly = typeof(ZestFeatureMvcPartExtensionsTests).Assembly;
        Assert.True(services.AddZestFeatureMvcPart(assembly));
        Assert.False(services.AddZestFeatureMvcPart(assembly));

        Assert.Single(manager.ApplicationParts.OfType<AssemblyPart>(), p => p.Assembly == assembly);
    }
}
