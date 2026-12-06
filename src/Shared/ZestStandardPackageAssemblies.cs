using System.Reflection;
using codeislife.Zest.Modules.Contents;
using codeislife.Zest.Modules.Forms;
using codeislife.Zest.Modules.Media;
using codeislife.Zest.Modules.PageBuilder;
using codeislife.Zest.Modules.Payments;
using codeislife.Zest.Modules.Studio;
using codeislife.Zest.Modules.WidgetKit;
using codeislife.Zest.Theme.Default;
using codeislife.Zest.Theme.Harbor;
using codeislife.Zest.Theme.UstaYapi;
using codeislife.Zest.Widget.Callout;
using codeislife.Zest.Widget.CategoryTiles;
using codeislife.Zest.Widget.Faq;
using codeislife.Zest.Widget.Hero;
using codeislife.Zest.Widget.ProductGrid;
using codeislife.Zest.Widget.ProjectGallery;
using codeislife.Zest.Widget.QuoteForm;
using codeislife.Zest.Widget.SpecList;
using codeislife.Zest.Widget.Testimonial;
using codeislife.Zest.Widget.TrustCounters;

namespace codeislife.Zest.Hosting;

/// <summary>
/// CP8 — Admin/Public ortak paket assembly listesi (tek kaynak; Program drift yok).
/// Shared compile-link: her iki Web host csproj’a Link ile eklenir.
/// </summary>
public static class ZestStandardPackageAssemblies
{
    public static Assembly[] Features { get; } =
    [
        typeof(ContentsFeature).Assembly,
        typeof(MediaFeature).Assembly,
        typeof(FormsFeature).Assembly,
        typeof(PageBuilderFeature).Assembly,
        typeof(StudioFeature).Assembly,
        typeof(PaymentsStubFeature).Assembly,
        typeof(WidgetKitFeature).Assembly
    ];

    public static Assembly[] Widgets { get; } =
    [
        typeof(CalloutWidgetStrategy).Assembly,
        typeof(HeroSlideshowWidgetStrategy).Assembly,
        typeof(CategoryTilesWidgetStrategy).Assembly,
        typeof(QuoteFormWidgetStrategy).Assembly,
        typeof(TrustCountersWidgetStrategy).Assembly,
        typeof(ProjectGalleryWidgetStrategy).Assembly,
        typeof(FaqWidgetStrategy).Assembly,
        typeof(TestimonialWidgetStrategy).Assembly,
        typeof(ProductGridWidgetStrategy).Assembly,
        typeof(SpecListWidgetStrategy).Assembly
    ];

    public static Assembly[] Themes { get; } =
    [
        typeof(DefaultZestTheme).Assembly,
        typeof(HarborZestTheme).Assembly,
        typeof(UstaYapiZestTheme).Assembly
    ];
}
