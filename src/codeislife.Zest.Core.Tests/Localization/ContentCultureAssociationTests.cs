using codeislife.Zest.Core.Localization;
using codeislife.Zest.Infrastructure.Localization;
using codeislife.Zest.Infrastructure.Sites;
using Xunit;

namespace codeislife.Zest.Core.Tests.Localization;

public sealed class ContentCultureAssociationTests
{
    private readonly StubZestCultureCatalog _cultures = new();
    private readonly StubZestContentCultureAssociationStore _store;

    public ContentCultureAssociationTests()
    {
        _store = new StubZestContentCultureAssociationStore(_cultures);
    }

    [Fact]
    public void Seed_has_tr_en_page_and_product_rows()
    {
        Assert.True(_store.All.Count >= 6);
        Assert.NotNull(_store.FindBySlug(ZestContentCultureKinds.Page, "kvkk", "tr-TR"));
        Assert.NotNull(_store.FindBySlug(ZestContentCultureKinds.Page, "privacy", "en-US"));
        Assert.NotNull(_store.FindBySlug(ZestContentCultureKinds.Product, "hydraulic-press", "en-US"));
    }

    [Fact]
    public void En_privacy_slug_looks_up_tr_kvkk()
    {
        var lookup = _store.ResolveLookup(ZestContentCultureKinds.Page, "privacy", "en-US");
        Assert.Equal("privacy", lookup.RequestSlug);
        Assert.Equal("kvkk", lookup.LookupSlug);
        Assert.Equal("en-US", lookup.ContentCultureName);
        Assert.Equal("page:kvkk", lookup.AssociationKey);
        Assert.Equal(2, lookup.Alternates.Count);
    }

    [Fact]
    public void Tr_kvkk_with_en_content_culture_prefers_en_row_lookup()
    {
        // TR slug istenmiş ama content-culture=en-US → association key üzerinden EN satırı
        var lookup = _store.ResolveLookup(ZestContentCultureKinds.Page, "kvkk", "en-US");
        Assert.Equal("page:kvkk", lookup.AssociationKey);
        Assert.Equal("kvkk", lookup.LookupSlug);
        Assert.Equal("en-US", lookup.Match!.CultureName);
        Assert.Equal("privacy", lookup.Match.Slug);
    }

    [Fact]
    public void Unknown_slug_passthrough()
    {
        var lookup = _store.ResolveLookup(ZestContentCultureKinds.Page, "hakkimizda", "tr-TR");
        Assert.Equal("hakkimizda", lookup.LookupSlug);
        Assert.Null(lookup.AssociationKey);
        Assert.Empty(lookup.Alternates);
    }

    [Fact]
    public void Invalid_content_culture_falls_back_to_default_content_culture()
    {
        var lookup = _store.ResolveLookup(ZestContentCultureKinds.Page, "home", "de-DE");
        Assert.Equal("tr-TR", lookup.ContentCultureName);
        Assert.Equal("page:home", lookup.AssociationKey);
    }

    [Fact]
    public void Ui_and_content_culture_remain_independent_on_ambient()
    {
        var ambient = new ZestRequestAmbient();
        var sites = new StubZestSiteCatalog();
        ambient.Set(
            sites.DefaultSite,
            _cultures.Find("tr-TR")!,
            uiCultureName: "tr-TR",
            contentCultureName: "en-US");

        IZestCultureContext culture = ambient;
        Assert.Equal("tr-TR", culture.UiCultureName);
        Assert.Equal("en-US", culture.ContentCultureName);
        Assert.Equal("tr-TR", culture.Current.Name);
    }

    [Fact]
    public void Product_en_alias_maps_to_tr_lookup_slug()
    {
        var lookup = _store.ResolveLookup(
            ZestContentCultureKinds.Product, "hydraulic-press", "en-US");
        Assert.Equal("hidrolik-pres", lookup.LookupSlug);
        Assert.Equal("product:demo-press", lookup.AssociationKey);
    }
}
