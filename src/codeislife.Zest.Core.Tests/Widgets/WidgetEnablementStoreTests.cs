using codeislife.Zest.Infrastructure.Widgets;
using Xunit;

namespace codeislife.Zest.Core.Tests.Widgets;

public sealed class WidgetEnablementStoreTests
{
    [Fact]
    public void Defaults_to_enabled_and_toggles()
    {
        var store = new InMemoryWidgetEnablementStore();
        Assert.True(store.IsEnabled("callout"));
        Assert.Empty(store.DisabledTypes);

        store.SetEnabled("callout", false);
        Assert.False(store.IsEnabled("callout"));
        Assert.Contains("callout", store.DisabledTypes);

        store.SetEnabled("callout", true);
        Assert.True(store.IsEnabled("Callout"));
        Assert.Empty(store.DisabledTypes);
    }
}
