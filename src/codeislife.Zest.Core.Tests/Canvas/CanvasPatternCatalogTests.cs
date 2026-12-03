using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Infrastructure.Canvas;
using codeislife.Zest.Infrastructure.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Canvas;

public sealed class CanvasPatternCatalogTests
{
    [Fact]
    public void Stub_lists_phase7_and_phase8_builtin_patterns()
    {
        var catalog = new StubZestCanvasPatternCatalog();
        Assert.Equal(6, catalog.Patterns.Count);
        Assert.NotNull(catalog.Find("hero-tiles"));
        Assert.NotNull(catalog.Find("testimonial-trust"));
        Assert.NotNull(catalog.Find("project-gallery-cta"));
        Assert.NotNull(catalog.Find("article-list-stub"));
        Assert.All(catalog.Patterns, p => Assert.Equal("builtin", p.Source));
    }

    [Fact]
    public void Infrastructure_registers_pattern_catalog()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestInfrastructureStubs();
        using var provider = services.BuildServiceProvider();
        var catalog = provider.GetRequiredService<IZestCanvasPatternCatalog>();
        Assert.IsType<StubZestCanvasPatternCatalog>(catalog);
        Assert.Contains(catalog.Patterns, p => p.Id == "faq-quote");
    }
}
