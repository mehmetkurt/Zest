using codeislife.Zest.Core.Localization;
using codeislife.Zest.Infrastructure.Localization;
using Xunit;

namespace codeislife.Zest.Core.Tests.Localization;

public sealed class CultureResolverTests
{
    private readonly StubZestCultureCatalog _catalog = new();
    private readonly QueryAndAcceptLanguageCultureResolver _resolver;

    public CultureResolverTests()
    {
        _resolver = new QueryAndAcceptLanguageCultureResolver(_catalog);
    }

    [Fact]
    public void Catalog_defaults_to_tr_TR_with_en_US()
    {
        Assert.Equal("tr-TR", _catalog.DefaultCulture.Name);
        Assert.NotNull(_catalog.Find("en-US"));
        Assert.NotNull(_catalog.Find("en"));
        Assert.Equal("en-US", _catalog.Find("en")!.Name);
        Assert.Null(_catalog.Find("de-DE"));
    }

    [Fact]
    public void Explicit_culture_wins()
    {
        var culture = _resolver.Resolve(new ZestCultureResolveRequest(
            ExplicitCulture: "en-US",
            AcceptLanguage: "tr-TR",
            SiteDefaultCultureName: "tr-TR"));

        Assert.Equal("en-US", culture.Name);
    }

    [Fact]
    public void AcceptLanguage_q_weight_orders_candidates()
    {
        var culture = _resolver.Resolve(new ZestCultureResolveRequest(
            ExplicitCulture: null,
            AcceptLanguage: "fr-FR,en-US;q=0.8,tr-TR;q=0.9",
            SiteDefaultCultureName: "tr-TR"));

        Assert.Equal("tr-TR", culture.Name);
    }

    [Fact]
    public void Site_default_used_when_headers_unknown()
    {
        var culture = _resolver.Resolve(new ZestCultureResolveRequest(
            ExplicitCulture: null,
            AcceptLanguage: "de-DE",
            SiteDefaultCultureName: "en-US"));

        Assert.Equal("en-US", culture.Name);
    }

    [Fact]
    public void Falls_back_to_catalog_default()
    {
        var culture = _resolver.Resolve(new ZestCultureResolveRequest(
            ExplicitCulture: null,
            AcceptLanguage: null,
            SiteDefaultCultureName: null));

        Assert.Equal("tr-TR", culture.Name);
    }

    [Fact]
    public void Ui_and_content_culture_flags_are_set()
    {
        var tr = _catalog.Find("tr-TR")!;
        Assert.True(tr.IsUiCulture);
        Assert.True(tr.IsContentCulture);
    }
}
