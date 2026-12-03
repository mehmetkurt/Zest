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
        Assert.Equal("0.3.0", provider.GetRequiredService<FormsFeature>().Manifest.Version);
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

    private static ServiceProvider BuildProvider()
    {
        var services = new ServiceCollection();
        new FormsFeature().ConfigureServices(services);
        return services.BuildServiceProvider();
    }
}
