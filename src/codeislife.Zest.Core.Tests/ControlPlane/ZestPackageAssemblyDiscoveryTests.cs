using codeislife.Zest.Core.ControlPlane;
using codeislife.Zest.Modules.Contents;
using codeislife.Zest.Theme.Default;
using codeislife.Zest.Widget.Callout;
using Xunit;

namespace codeislife.Zest.Core.Tests.ControlPlane;

public sealed class ZestPackageAssemblyDiscoveryTests
{
    [Fact]
    public void Discover_from_base_directory_finds_module_widget_theme()
    {
        // Force-load ProjectReference çıktıları (lazy load öncesi).
        _ = typeof(ContentsFeature);
        _ = typeof(CalloutWidgetStrategy);
        _ = typeof(DefaultZestTheme);

        var discovered = ZestPackageAssemblyDiscovery.Discover(
            new ZestPackageDiscoveryOptions
            {
                IncludeBaseDirectory = true,
                PluginDirectories = []
            });

        Assert.Contains(
            discovered.Features,
            a => a.GetName().Name == typeof(ContentsFeature).Assembly.GetName().Name);
        Assert.Contains(
            discovered.Widgets,
            a => a.GetName().Name == typeof(CalloutWidgetStrategy).Assembly.GetName().Name);
        Assert.Contains(
            discovered.Themes,
            a => a.GetName().Name == typeof(DefaultZestTheme).Assembly.GetName().Name);

        Assert.True(discovered.Features.Length >= 7, $"Features={discovered.Features.Length}");
        Assert.True(discovered.Widgets.Length >= 10, $"Widgets={discovered.Widgets.Length}");
        Assert.True(discovered.Themes.Length >= 3, $"Themes={discovered.Themes.Length}");
    }

    [Fact]
    public void Discover_plugin_subdirectory_loads_via_alc()
    {
        var contentsDll = typeof(ContentsFeature).Assembly.Location;
        Assert.False(string.IsNullOrWhiteSpace(contentsDll));

        var temp = Directory.CreateDirectory(
            Path.Combine(Path.GetTempPath(), "zest-plugin-disc-" + Guid.NewGuid().ToString("N")));
        try
        {
            var pluginSub = Directory.CreateDirectory(Path.Combine(temp.FullName, "Contents"));
            var dest = Path.Combine(pluginSub.FullName, Path.GetFileName(contentsDll));
            File.Copy(contentsDll, dest, overwrite: true);

            var discovered = ZestPackageAssemblyDiscovery.Discover(
                new ZestPackageDiscoveryOptions
                {
                    IncludeBaseDirectory = false,
                    PluginDirectories = [temp.FullName]
                },
                contentRootPath: temp.FullName);

            // Aynı assembly adı zaten Default’ta yüklüyse mevcut instance döner — yine Features’ta olmalı.
            Assert.Contains(
                discovered.Features,
                a => string.Equals(
                    a.GetName().Name,
                    typeof(ContentsFeature).Assembly.GetName().Name,
                    StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            try { Directory.Delete(temp.FullName, recursive: true); } catch { /* best-effort */ }
        }
    }

    [Fact]
    public void Shared_host_assembly_names_are_recognized()
    {
        Assert.True(ZestPluginLoadContext.IsSharedHostAssembly("codeislife.Zest.Core"));
        Assert.True(ZestPluginLoadContext.IsSharedHostAssembly("Microsoft.Extensions.DependencyInjection"));
        Assert.False(ZestPluginLoadContext.IsSharedHostAssembly("codeislife.Zest.Modules.Contents"));
    }
}
