using System.Text.Json;
using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Forms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>Forms shell — tanım listesi, builder UI (alan ekle/çıkar/kaydet) + gönderimler.</summary>
[Area("Admin")]
[Authorize(Policy = ZestAuthPolicies.CanEdit)]
public sealed class FormsController(IFormRuntime forms) : Controller
{
    private static readonly JsonSerializerOptions BuilderJsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        ViewData["Title"] = "Formlar";
        ViewData["Nav"] = "forms";
        ViewData["CanPublish"] = User.CanPublish();
        var definitions = await forms.ListDefinitionsAsync(cancellationToken).ConfigureAwait(false);
        return View(definitions);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        string name,
        string? slug,
        string? description,
        string? fieldsText,
        bool publish = false,
        CancellationToken cancellationToken = default)
    {
        ViewData["Title"] = "Formlar";
        ViewData["Nav"] = "forms";

        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["Error"] = "Form adı gerekli.";
            return RedirectToAction(nameof(Index));
        }

        if (publish && !User.CanPublish())
        {
            TempData["Error"] = "Yayınlama yetkisi yok (edit ≠ publish).";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            var fields = ParseFields(fieldsText);
            var created = await forms.CreateDefinitionAsync(
                    name,
                    slug,
                    description,
                    fields,
                    publish && User.CanPublish(),
                    cancellationToken)
                .ConfigureAwait(false);

            TempData["Message"] = $"Form oluşturuldu: {created.Name}";
            return RedirectToAction(nameof(Detail), new { id = created.Id });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Index));
        }
    }

    [HttpGet]
    public async Task<IActionResult> Detail(Guid id, CancellationToken cancellationToken)
    {
        var definition = await forms.GetDefinitionAsync(id, cancellationToken).ConfigureAwait(false);
        if (definition is null)
            return NotFound();

        ViewData["Title"] = definition.Name;
        ViewData["Nav"] = "forms";
        ViewData["CanPublish"] = User.CanPublish();
        ViewData["FormBuilderJson"] = JsonSerializer.Serialize(ToBuilderPayload(definition), BuilderJsonOptions);
        ViewData["FieldsText"] = SerializeFields(definition.Fields);
        var submissions = await forms.ListSubmissionsAsync(id, cancellationToken).ConfigureAwait(false);
        return View(new FormDetailModel(definition, submissions));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(
        Guid id,
        string name,
        string? slug,
        string? description,
        string? fieldsText,
        bool? publish = null,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["Error"] = "Form adı gerekli.";
            return RedirectToAction(nameof(Detail), new { id });
        }

        var wantPublish = publish == true;
        if (wantPublish && !User.CanPublish())
        {
            TempData["Error"] = "Yayınlama yetkisi yok (edit ≠ publish).";
            return RedirectToAction(nameof(Detail), new { id });
        }

        try
        {
            var fields = ParseFields(fieldsText);
            var updated = await forms.UpdateDefinitionAsync(
                    id,
                    name,
                    slug,
                    description,
                    fields,
                    User.CanPublish() ? wantPublish : null,
                    cancellationToken)
                .ConfigureAwait(false);

            if (updated is null)
                return NotFound();

            TempData["Message"] = "Form kaydedildi.";
            return RedirectToAction(nameof(Detail), new { id });
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            TempData["Error"] = ex.Message;
            return RedirectToAction(nameof(Detail), new { id });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await forms.DeleteDefinitionAsync(id, cancellationToken).ConfigureAwait(false);
        TempData["Message"] = "Form silindi.";
        return RedirectToAction(nameof(Index));
    }

    private static object ToBuilderPayload(FormDefinitionDocument form) => new
    {
        id = form.Id,
        name = form.Name,
        slug = form.Slug,
        description = form.Description,
        isPublished = form.IsPublished,
        fields = form.Fields.Select(f => new
        {
            key = f.Key,
            label = f.Label,
            fieldType = f.FieldType.ToString(),
            required = f.Required,
            placeholder = f.Placeholder,
            options = f.Options,
            sortOrder = f.SortOrder
        })
    };

    private static string SerializeFields(IReadOnlyList<FormFieldDocument> fields)
    {
        var lines = fields
            .OrderBy(f => f.SortOrder)
            .ThenBy(f => f.Key, StringComparer.Ordinal)
            .Select(f =>
            {
                var options = f.Options.Count > 0 ? string.Join('|', f.Options) : string.Empty;
                return $"{f.Key};{f.Label};{f.FieldType};{(f.Required ? "true" : "false")};{options}";
            });
        return string.Join('\n', lines);
    }

    private static IReadOnlyList<FormFieldInput> ParseFields(string? fieldsText)
    {
        if (string.IsNullOrWhiteSpace(fieldsText))
        {
            return
            [
                new FormFieldInput { Key = "name", Label = "Ad Soyad", FieldType = FormFieldType.Text, Required = true, SortOrder = 1 },
                new FormFieldInput { Key = "email", Label = "E-posta", FieldType = FormFieldType.Email, Required = true, SortOrder = 2 },
                new FormFieldInput { Key = "message", Label = "Mesaj", FieldType = FormFieldType.TextArea, Required = true, SortOrder = 3 }
            ];
        }

        var fields = new List<FormFieldInput>();
        var lines = fieldsText.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var order = 1;
        foreach (var line in lines)
        {
            if (line.StartsWith('#'))
                continue;

            var parts = line.Split(';', StringSplitOptions.TrimEntries);
            if (parts.Length < 2)
                throw new ArgumentException($"Alan satırı geçersiz: '{line}'. Biçim: key;label;type;required");

            var key = parts[0];
            var label = parts[1];
            var type = parts.Length > 2 && Enum.TryParse<FormFieldType>(parts[2], ignoreCase: true, out var parsed)
                ? parsed
                : FormFieldType.Text;
            var required = parts.Length <= 3
                || parts[3].Equals("true", StringComparison.OrdinalIgnoreCase)
                || parts[3].Equals("1", StringComparison.Ordinal)
                || parts[3].Equals("yes", StringComparison.OrdinalIgnoreCase);
            IReadOnlyList<string>? options = null;
            if (parts.Length > 4 && !string.IsNullOrWhiteSpace(parts[4]))
                options = parts[4].Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            fields.Add(new FormFieldInput
            {
                Key = key,
                Label = label,
                FieldType = type,
                Required = required,
                Options = options,
                SortOrder = order++
            });
        }

        if (fields.Count == 0)
            throw new ArgumentException("En az bir alan gerekli.");

        return fields;
    }
}

public sealed record FormDetailModel(
    FormDefinitionDocument Definition,
    IReadOnlyList<FormSubmissionDocument> Submissions);
