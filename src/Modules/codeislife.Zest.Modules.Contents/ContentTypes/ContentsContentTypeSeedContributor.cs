using codeislife.Zest.Core.ContentTypes;

namespace codeislife.Zest.Modules.Contents.ContentTypes;

/// <summary>
/// Contents Feature CT seed contribution — article/product/product-category/project.
/// </summary>
public sealed class ContentsContentTypeSeedContributor : IContentTypeSeedContributor
{
    public int Order => 100;

    public IReadOnlyList<ContentTypeSeedDefinition> ContributeSeeds()
        => ContentsCatalogTypeSeeds.All();
}
