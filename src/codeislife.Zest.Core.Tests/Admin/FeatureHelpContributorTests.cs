using codeislife.Zest.Core.Admin.Help;
using codeislife.Zest.Core.Features;
using codeislife.Zest.Modules.Contents;
using codeislife.Zest.Modules.Forms;
using codeislife.Zest.Modules.Media;
using codeislife.Zest.Modules.PageBuilder;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Admin;

/// <summary>Help Faz 2–3 — Contents/Media/Forms Feature contributor + culture fallback.</summary>
public sealed class FeatureHelpContributorTests
{
    [Theory]
    [InlineData("pages")]
    [InlineData("products")]
    [InlineData("content-types")]
    [InlineData("media")]
    [InlineData("forms")]
    [InlineData("forms-inbox")]
    [InlineData("page-builder")]
    public void Feature_help_resolves_tr_and_en(string pageId)
    {
        using var provider = BuildProvider();
        var help = provider.GetRequiredService<IZestAdminHelpRegistry>();

        var tr = help.Resolve(pageId, "tr-TR");
        var en = help.Resolve(pageId, "en-US");
        var fallback = help.Resolve(pageId, "de-DE");

        Assert.NotNull(tr);
        Assert.Equal(pageId, tr!.PageId);
        Assert.Equal("tr-TR", tr.Culture);
        Assert.NotEmpty(tr.Sections);

        Assert.NotNull(en);
        Assert.Equal("en-US", en!.Culture);

        Assert.NotNull(fallback);
        Assert.Equal("tr-TR", fallback!.Culture);
    }

    [Fact]
    public void Contents_products_help_mentions_publish_or_catalog()
    {
        using var provider = BuildProvider();
        var help = provider.GetRequiredService<IZestAdminHelpRegistry>();
        var tr = help.Resolve("products", "tr-TR");

        Assert.NotNull(tr);
        var body = string.Join('\n', tr!.Sections.Select(s => s.BodyMarkdown));
        Assert.True(
            body.Contains("yayın", StringComparison.OrdinalIgnoreCase)
            || body.Contains("katalog", StringComparison.OrdinalIgnoreCase)
            || body.Contains("Publish", StringComparison.OrdinalIgnoreCase),
            "Products help should mention publish or catalog.");
    }

    [Fact]
    public void Help_contributors_registered_via_feature_configure_services()
    {
        using var provider = BuildProvider();
        var contributors = provider.GetServices<IZestAdminHelpContributor>().ToList();

        Assert.Contains(contributors, c => c is ContentsHelpContributor);
        Assert.Contains(contributors, c => c is MediaHelpContributor);
        Assert.Contains(contributors, c => c is FormsHelpContributor);
        Assert.Contains(contributors, c => c is PageBuilderHelpContributor);
    }

    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestFeaturesFromAssemblies(
            typeof(ContentsFeature).Assembly,
            typeof(MediaFeature).Assembly,
            typeof(FormsFeature).Assembly,
            typeof(PageBuilderFeature).Assembly);
        services.AddZestAdminHelp();
        return services.BuildServiceProvider();
    }
}
