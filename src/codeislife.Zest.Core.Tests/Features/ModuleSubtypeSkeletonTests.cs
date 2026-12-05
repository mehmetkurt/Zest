using codeislife.Zest.Core.Features;
using codeislife.Zest.Modules.Contents;
using codeislife.Zest.Modules.Forms;
using codeislife.Zest.Modules.Media;
using codeislife.Zest.Modules.PageBuilder;
using codeislife.Zest.Modules.Payments;
using codeislife.Zest.Modules.WidgetKit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Xunit;

namespace codeislife.Zest.Core.Tests.Features;

/// <summary>Faz 1 — Base/Payment/Widget alt tip iskelet + kind filtre.</summary>
public sealed class ModuleSubtypeSkeletonTests
{
    [Fact]
    public void Manifest_kind_defaults_to_base_and_parses_payment_widget()
    {
        Assert.Equal(ZestModuleKind.Base, ZestModuleKinds.Parse(null));
        Assert.Equal(ZestModuleKind.Base, ZestModuleKinds.Parse("unknown"));
        Assert.Equal(ZestModuleKind.Payment, ZestModuleKinds.Parse("payment"));
        Assert.Equal(ZestModuleKind.Widget, ZestModuleKinds.Parse("WIDGET"));

        var payments = new PaymentsStubFeature();
        Assert.Equal("payment", payments.Manifest.Kind);
        Assert.Equal(ZestModuleKind.Payment, payments.Manifest.KindEnum);
        Assert.Equal("stub", payments.ProviderId);

        var kit = new WidgetKitFeature();
        Assert.Equal(ZestModuleKind.Widget, kit.Manifest.KindEnum);

        var contents = new ContentsFeature();
        Assert.Equal(ZestModuleKind.Base, contents.Manifest.KindEnum);
    }

    [Fact]
    public void Registry_filters_by_kind_and_subtype()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestFeaturesFromAssemblies(
            typeof(ContentsFeature).Assembly,
            typeof(MediaFeature).Assembly,
            typeof(FormsFeature).Assembly,
            typeof(PageBuilderFeature).Assembly,
            typeof(PaymentsStubFeature).Assembly,
            typeof(WidgetKitFeature).Assembly);
        using var provider = services.BuildServiceProvider();
        var registry = provider.GetRequiredService<IZestFeatureRegistry>();

        Assert.Contains(registry.GetByKind(ZestModuleKind.Payment), f => f.Manifest.Id == "Zest.Payments.Stub");
        Assert.Contains(registry.GetByKind(ZestModuleKind.Widget), f => f.Manifest.Id == "Zest.WidgetKit");
        Assert.Contains(registry.GetPaymentModules(), p => p.ProviderId == "stub");
        Assert.Contains(registry.GetWidgetModules(), w => w.Manifest.Id == "Zest.WidgetKit");
        Assert.Empty(registry.GetBaseModules()); // Contents henüz IZestBaseModule değil
    }

    [Fact]
    public async Task Payment_and_widget_activate_with_contents()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestFeaturesFromAssemblies(
            typeof(ContentsFeature).Assembly,
            typeof(PaymentsStubFeature).Assembly,
            typeof(WidgetKitFeature).Assembly);
        await using var provider = services.BuildServiceProvider();

        var lifecycle = provider.GetServices<IHostedService>()
            .OfType<ZestFeatureLifecycleHostedService>()
            .Single();
        await lifecycle.StartAsync(CancellationToken.None);

        var registry = provider.GetRequiredService<IZestFeatureRegistry>();
        Assert.NotNull(registry.GetFeature("Zest.Contents"));
        Assert.NotNull(registry.GetFeature("Zest.Payments.Stub"));
        Assert.NotNull(registry.GetFeature("Zest.WidgetKit"));

        var payment = provider.GetRequiredService<IZestPaymentModule>();
        Assert.True(payment is ZestFeatureBase { IsActive: true });
    }
}
