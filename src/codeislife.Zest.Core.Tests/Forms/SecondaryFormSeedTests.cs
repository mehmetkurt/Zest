using codeislife.Zest.Core.Forms;
using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Modules.Forms;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Forms;

/// <summary>Phase 7 · ikincil partner form seed + quote-form coexist.</summary>
public sealed class SecondaryFormSeedTests
{
    [Fact]
    public void Partner_seed_has_brandless_fields_and_kvkk()
    {
        var form = ZestFormSeeds.CreatePartnerForm();

        Assert.Equal(ZestFormSeeds.PartnerSlug, form.Slug);
        Assert.Equal("İşbirliği", form.Name);
        Assert.True(form.IsPublished);
        Assert.Contains(form.Fields, f => f.Key == "company");
        Assert.Contains(form.Fields, f => f.Key == "topic" && f.FieldType == FormFieldType.Select);
        Assert.Contains(form.Fields, f => f.Key == "kvkk" && f.Required && f.FieldType == FormFieldType.Checkbox);
        Assert.DoesNotContain(form.Fields, f => f.Key == "product");
        Assert.DoesNotContain(
            form.Description ?? string.Empty,
            "bayilik",
            StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Runtime_seeds_partner_alongside_quote_and_accepts_submit()
    {
        await using var provider = BuildProvider();
        var runtime = provider.GetRequiredService<IFormRuntime>();

        var partner = await runtime.GetPublishedDefinitionBySlugAsync(ZestFormSeeds.PartnerSlug);
        Assert.NotNull(partner);
        Assert.Equal(7, partner!.Fields.Count);

        var quote = await runtime.GetPublishedDefinitionBySlugAsync(ZestFormSeeds.QuoteSlug);
        Assert.NotNull(quote);

        var ok = await runtime.SubmitAsync(ZestFormSeeds.PartnerSlug, new Dictionary<string, string?>
        {
            ["name"] = "Ayşe Yılmaz",
            ["company"] = "Örnek A.Ş.",
            ["email"] = "ayse@example.com",
            ["phone"] = "05551234567",
            ["topic"] = "İşbirliği",
            ["message"] = "Merhaba, görüşmek isteriz.",
            ["kvkk"] = "on"
        });

        Assert.True(ok.Succeeded, string.Join("; ", ok.Errors.Values));
        Assert.Equal(ZestFormSeeds.PartnerSlug, ok.Submission!.FormSlug);

        var inbox = await runtime.ListSubmissionsAsync(partner.Id);
        Assert.Contains(inbox, s => s.Id == ok.Submission.Id);
    }

    [Fact]
    public void Inbox_filter_slugs_prefer_quote_then_partner()
    {
        Assert.Equal(
            [ZestFormSeeds.QuoteSlug, ZestFormSeeds.PartnerSlug, ZestFormSeeds.ContactSlug],
            ZestFormSeeds.InboxFilterSlugs);
    }

    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        new FormsFeature().ConfigureServices(services);
        return services.BuildServiceProvider();
    }
}
