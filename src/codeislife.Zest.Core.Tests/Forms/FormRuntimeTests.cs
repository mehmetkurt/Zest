using codeislife.Zest.Core.Forms;
using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Modules.Forms;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Forms;

public sealed class FormRuntimeTests
{
    [Fact]
    public async Task Forms_feature_registers_runtime_and_seeds_contact()
    {
        await using var provider = BuildProvider();
        var runtime = provider.GetRequiredService<IFormRuntime>();

        var list = await runtime.ListDefinitionsAsync();
        Assert.Contains(list, f => f.Slug == "iletisim" && f.IsPublished);
        Assert.Contains(list, f => f.Slug == ZestFormSeeds.QuoteSlug && f.IsPublished);
        Assert.Contains(list, f => f.Slug == ZestFormSeeds.PartnerSlug && f.IsPublished);
        Assert.Equal("0.8.0", provider.GetRequiredService<FormsFeature>().Manifest.Version);
    }

    [Fact]
    public async Task Create_submit_list_and_validation()
    {
        await using var provider = BuildProvider();
        var runtime = provider.GetRequiredService<IFormRuntime>();

        var created = await runtime.CreateDefinitionAsync(
            name: "Bülten",
            slug: "bulten",
            description: "E-posta kaydı",
            fields:
            [
                new FormFieldInput { Key = "email", Label = "E-posta", FieldType = FormFieldType.Email, Required = true, SortOrder = 1 },
                new FormFieldInput
                {
                    Key = "topic",
                    Label = "Konu",
                    FieldType = FormFieldType.Select,
                    Required = true,
                    Options = ["Satış", "Destek"],
                    SortOrder = 2
                }
            ]);

        Assert.Equal("bulten", created.Slug);
        Assert.Equal(2, created.Fields.Count);
        Assert.Empty(created.Steps);

        var invalid = await runtime.SubmitAsync("bulten", new Dictionary<string, string?>
        {
            ["email"] = "not-an-email",
            ["topic"] = "Satış"
        });
        Assert.False(invalid.Succeeded);
        Assert.True(invalid.Errors.ContainsKey("email"));

        var ok = await runtime.SubmitAsync("bulten", new Dictionary<string, string?>
        {
            ["email"] = "kisi@ornek.com",
            ["topic"] = "Destek"
        });
        Assert.True(ok.Succeeded);
        Assert.NotNull(ok.Submission);
        Assert.Equal("kisi@ornek.com", ok.Submission!.Values["email"]);

        var submissions = await runtime.ListSubmissionsAsync(created.Id);
        Assert.Single(submissions);
        Assert.Equal(ok.Submission.Id, submissions[0].Id);

        var published = await runtime.GetPublishedDefinitionBySlugAsync("bulten");
        Assert.NotNull(published);

        Assert.True(await runtime.DeleteDefinitionAsync(created.Id));
        Assert.Empty(await runtime.ListSubmissionsAsync(created.Id));
        Assert.Null(await runtime.GetDefinitionAsync(created.Id));
    }

    [Fact]
    public async Task Unpublished_form_rejects_submit()
    {
        await using var provider = BuildProvider();
        var runtime = provider.GetRequiredService<IFormRuntime>();

        var draft = await runtime.CreateDefinitionAsync(
            "Taslak",
            "taslak",
            null,
            [new FormFieldInput { Key = "note", Label = "Not", Required = true }],
            publish: false);

        var result = await runtime.SubmitAsync("taslak", new Dictionary<string, string?> { ["note"] = "x" });
        Assert.False(result.Succeeded);
        Assert.True(result.Errors.ContainsKey("form"));

        await runtime.UpdateDefinitionAsync(
            draft.Id,
            draft.Name,
            draft.Slug,
            draft.Description,
            [new FormFieldInput { Key = "note", Label = "Not", Required = true }],
            publish: true);

        var ok = await runtime.SubmitAsync("taslak", new Dictionary<string, string?> { ["note"] = "x" });
        Assert.True(ok.Succeeded);
    }

    [Fact]
    public async Task Update_replaces_fields_for_builder_save()
    {
        await using var provider = BuildProvider();
        var runtime = provider.GetRequiredService<IFormRuntime>();

        var created = await runtime.CreateDefinitionAsync(
            "Anket",
            "anket",
            "ilk",
            [
                new FormFieldInput { Key = "q1", Label = "Soru 1", FieldType = FormFieldType.Text, Required = true, SortOrder = 1 }
            ],
            publish: false);

        var updated = await runtime.UpdateDefinitionAsync(
            created.Id,
            "Anket v2",
            "anket",
            "builder kaydı",
            [
                new FormFieldInput { Key = "q1", Label = "Soru 1", FieldType = FormFieldType.Text, Required = true, SortOrder = 1 },
                new FormFieldInput
                {
                    Key = "topic",
                    Label = "Konu",
                    FieldType = FormFieldType.Select,
                    Required = true,
                    Options = ["A", "B"],
                    SortOrder = 2
                }
            ],
            publish: true);

        Assert.NotNull(updated);
        Assert.Equal("Anket v2", updated!.Name);
        Assert.Equal(2, updated.Fields.Count);
        Assert.True(updated.IsPublished);
        Assert.Contains(updated.Fields, f => f.Key == "topic" && f.FieldType == FormFieldType.Select);
    }

    [Fact]
    public async Task Conditional_visibility_skips_required_when_hidden()
    {
        await using var provider = BuildProvider();
        var runtime = provider.GetRequiredService<IFormRuntime>();

        var created = await runtime.CreateDefinitionAsync(
            "Koşullu",
            "kosullu",
            null,
            [
                new FormFieldInput
                {
                    Key = "need-detail",
                    Label = "Detay ister misiniz?",
                    FieldType = FormFieldType.Checkbox,
                    Required = false,
                    SortOrder = 1
                },
                new FormFieldInput
                {
                    Key = "detail",
                    Label = "Detay",
                    FieldType = FormFieldType.TextArea,
                    Required = true,
                    SortOrder = 2,
                    VisibleWhenFieldKey = "need-detail",
                    VisibleWhenEquals = "true"
                }
            ]);

        var hiddenOk = await runtime.SubmitAsync("kosullu", new Dictionary<string, string?>
        {
            ["need-detail"] = "false"
        });
        Assert.True(hiddenOk.Succeeded);
        Assert.DoesNotContain("detail", hiddenOk.Submission!.Values.Keys);

        var visibleMissing = await runtime.SubmitAsync("kosullu", new Dictionary<string, string?>
        {
            ["need-detail"] = "true"
        });
        Assert.False(visibleMissing.Succeeded);
        Assert.True(visibleMissing.Errors.ContainsKey("detail"));

        var visibleOk = await runtime.SubmitAsync("kosullu", new Dictionary<string, string?>
        {
            ["need-detail"] = "true",
            ["detail"] = "Açıklama"
        });
        Assert.True(visibleOk.Succeeded);
        Assert.Equal("Açıklama", visibleOk.Submission!.Values["detail"]);

        Assert.True(await runtime.DeleteDefinitionAsync(created.Id));
    }

    [Fact]
    public async Task Multi_step_schema_persists_and_validates_visible_fields()
    {
        await using var provider = BuildProvider();
        var runtime = provider.GetRequiredService<IFormRuntime>();

        var created = await runtime.CreateDefinitionAsync(
            name: "Başvuru",
            slug: "basvuru",
            description: "iki adım",
            fields:
            [
                new FormFieldInput
                {
                    Key = "name",
                    Label = "Ad",
                    FieldType = FormFieldType.Text,
                    Required = true,
                    SortOrder = 1,
                    StepKey = "kimlik"
                },
                new FormFieldInput
                {
                    Key = "channel",
                    Label = "Kanal",
                    FieldType = FormFieldType.Select,
                    Required = true,
                    Options = ["Web", "Telefon"],
                    SortOrder = 2,
                    StepKey = "iletisim"
                },
                new FormFieldInput
                {
                    Key = "phone",
                    Label = "Telefon",
                    FieldType = FormFieldType.Text,
                    Required = true,
                    SortOrder = 3,
                    StepKey = "iletisim",
                    VisibleWhenFieldKey = "channel",
                    VisibleWhenEquals = "Telefon"
                }
            ],
            publish: true,
            steps:
            [
                new FormStepInput { Key = "kimlik", Title = "Kimlik", SortOrder = 1 },
                new FormStepInput { Key = "iletisim", Title = "İletişim", SortOrder = 2 }
            ]);

        Assert.Equal(2, created.Steps.Count);
        Assert.Contains(created.Fields, f => f.Key == "phone" && f.StepKey == "iletisim");

        var webOk = await runtime.SubmitAsync("basvuru", new Dictionary<string, string?>
        {
            ["name"] = "Ayşe",
            ["channel"] = "Web"
        });
        Assert.True(webOk.Succeeded);
        Assert.DoesNotContain("phone", webOk.Submission!.Values.Keys);

        var phoneMissing = await runtime.SubmitAsync("basvuru", new Dictionary<string, string?>
        {
            ["name"] = "Ayşe",
            ["channel"] = "Telefon"
        });
        Assert.False(phoneMissing.Succeeded);
        Assert.True(phoneMissing.Errors.ContainsKey("phone"));

        var phoneOk = await runtime.SubmitAsync("basvuru", new Dictionary<string, string?>
        {
            ["name"] = "Ayşe",
            ["channel"] = "Telefon",
            ["phone"] = "555"
        });
        Assert.True(phoneOk.Succeeded);
        Assert.Equal("555", phoneOk.Submission!.Values["phone"]);
    }

    [Fact]
    public void FormDefinition_rejects_duplicate_field_keys()
    {
        Assert.Throws<ArgumentException>(() => FormDefinition.Create(
            "Bad",
            fields:
            [
                FormField.Create("a", "A", FormFieldType.Text),
                FormField.Create("a", "Again", FormFieldType.Text)
            ]));
    }

    [Fact]
    public void FormDefinition_rejects_unknown_step_on_field()
    {
        Assert.Throws<ArgumentException>(() => FormDefinition.Create(
            "Bad steps",
            fields:
            [
                FormField.Create("name", "Ad", FormFieldType.Text, stepKey: "missing")
            ],
            steps: [FormStep.Create("one", "Bir")]));
    }

    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        new FormsFeature().ConfigureServices(services);
        return services.BuildServiceProvider();
    }
}
