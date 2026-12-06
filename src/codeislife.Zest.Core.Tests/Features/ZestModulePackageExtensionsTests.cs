using codeislife.Zest.Core.Features;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Features;

public sealed class ZestModulePackageExtensionsTests
{
    [Fact]
    public void AddZestBaseModulePackage_registers_mvc_part_when_manager_present()
    {
        var services = new ServiceCollection();
        var manager = new ApplicationPartManager();
        services.AddSingleton(manager);

        var assembly = typeof(ZestModulePackageExtensionsTests).Assembly;
        services.AddZestBaseModulePackage(assembly, registerAdminMvcPart: true);

        Assert.Contains(manager.ApplicationParts.OfType<AssemblyPart>(), p => p.Assembly == assembly);
    }

    [Fact]
    public void AddZestWidgetModulePackage_skips_mvc_by_default()
    {
        var services = new ServiceCollection();
        var manager = new ApplicationPartManager();
        services.AddSingleton(manager);

        services.AddZestWidgetModulePackage(typeof(ZestModulePackageExtensionsTests).Assembly);

        Assert.Empty(manager.ApplicationParts);
    }
}
