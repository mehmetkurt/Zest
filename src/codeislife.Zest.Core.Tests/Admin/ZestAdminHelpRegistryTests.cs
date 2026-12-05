using codeislife.Zest.Core.Admin.Help;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Admin;

public sealed class ZestAdminHelpRegistryTests
{
    [Fact]
    public void Resolve_prefers_exact_culture_then_tr_fallback()
    {
        var services = new ServiceCollection();
        services.AddZestAdminHelp();
        services.AddZestAdminHelpContributor<SampleHelpContributor>();
        using var provider = services.BuildServiceProvider();

        var registry = provider.GetRequiredService<IZestAdminHelpRegistry>();

        var en = registry.Resolve("dashboard", "en-US");
        Assert.NotNull(en);
        Assert.Equal("en-US", en!.Culture);
        Assert.Equal("How to use the Dashboard", en.Title);

        var tr = registry.Resolve("dashboard", "tr-TR");
        Assert.NotNull(tr);
        Assert.Equal("tr-TR", tr!.Culture);

        var unknownCulture = registry.Resolve("dashboard", "de-DE");
        Assert.NotNull(unknownCulture);
        Assert.Equal("tr-TR", unknownCulture!.Culture);

        Assert.Null(registry.Resolve("missing-page", "tr-TR"));
    }

    [Fact]
    public void Markdown_encodes_and_formats_lists_bold_code()
    {
        var html = ZestAdminHelpMarkdown.ToHtml(
            "İlk paragraf **kalın** ve `kod`.\n\n- bir\n- iki <tag>");

        Assert.Contains("<p>", html);
        Assert.Contains("<strong>kalın</strong>", html);
        Assert.Contains("<code>kod</code>", html);
        Assert.Contains("<ul>", html);
        Assert.Contains("<li>bir</li>", html);
        Assert.Contains("&lt;tag&gt;", html);
        Assert.DoesNotContain("<tag>", html);
    }

    private sealed class SampleHelpContributor : IZestAdminHelpContributor
    {
        public IReadOnlyList<ZestAdminHelpDocument> Contribute() =>
        [
            new()
            {
                PageId = "dashboard",
                Culture = "tr-TR",
                Title = "Dashboard nasıl kullanılır?",
                Sections =
                [
                    new ZestAdminHelpSection
                    {
                        Title = "Gezinme",
                        BodyMarkdown = "Sol menüyü kullanın."
                    }
                ]
            },
            new()
            {
                PageId = "dashboard",
                Culture = "en-US",
                Title = "How to use the Dashboard",
                Sections =
                [
                    new ZestAdminHelpSection
                    {
                        Title = "Navigate",
                        BodyMarkdown = "Use the left menu."
                    }
                ]
            }
        ];
    }
}
