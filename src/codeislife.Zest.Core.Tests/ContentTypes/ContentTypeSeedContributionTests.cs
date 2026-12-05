using codeislife.Zest.Core.ContentTypes;
using codeislife.Zest.Modules.Contents;
using codeislife.Zest.Modules.Contents.ContentTypes;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.ContentTypes;

/// <summary>Faz G — CT seed Feature contribution; Infrastructure hard-code yok.</summary>
public sealed class ContentTypeSeedContributionTests
{
    [Fact]
    public void Contents_feature_registers_catalog_type_seed_contributor()
    {
        var services = new ServiceCollection();
        new ContentsFeature().ConfigureServices(services);
        using var provider = services.BuildServiceProvider();

        var contributors = provider.GetServices<IContentTypeSeedContributor>().ToList();
        Assert.Contains(contributors, c => c is ContentsContentTypeSeedContributor);

        var seeds = contributors
            .OfType<ContentsContentTypeSeedContributor>()
            .Single()
            .ContributeSeeds();

        Assert.Contains(seeds, s => s.Alias == ZestCatalogAliases.Product && s.IsSystem);
        Assert.Contains(seeds, s => s.Alias == ZestCatalogAliases.ProductCategory && s.IsSystem);
        Assert.Contains(seeds, s => s.Alias == ZestCatalogAliases.Project && s.IsSystem);
        Assert.Contains(seeds, s => s.Alias == ZestCatalogAliases.Article && s.IsSystem);
        Assert.DoesNotContain(seeds, s => s.Alias == "page");
    }

    [Fact]
    public void Infrastructure_catalog_type_seeds_file_removed()
    {
        var root = FindRepoRoot();
        var legacy = Path.Combine(
            root,
            "src",
            "codeislife.Zest.Infrastructure",
            "ContentTypes",
            "ZestCatalogTypeSeeds.cs");
        Assert.False(File.Exists(legacy));

        var featureSeeds = Path.Combine(
            root,
            "src",
            "Modules",
            "codeislife.Zest.Modules.Contents",
            "ContentTypes",
            "ContentsCatalogTypeSeeds.cs");
        Assert.True(File.Exists(featureSeeds));
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "codeislife.Zest.slnx")))
                return dir.FullName;
            dir = dir.Parent;
        }

        throw new InvalidOperationException("Repo root not found.");
    }
}
