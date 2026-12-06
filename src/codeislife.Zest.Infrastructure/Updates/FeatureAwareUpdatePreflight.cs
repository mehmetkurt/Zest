using codeislife.Zest.Core.Features;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Updates;

namespace codeislife.Zest.Infrastructure.Updates;

/// <summary>
/// Preflight: Feature bağımlılıkları + aktif tema validator.
/// Paket pin / checksum / widget çakışma: <c>IZestReleasePreflight</c> (Control Plane CP6) ile çapraz.
/// RequiresZest imza sonraki faz.
/// </summary>
public sealed class FeatureAwareUpdatePreflight(
    IZestFeatureRegistry? features = null,
    IThemeActivationValidator? themeValidator = null,
    IZestThemeRegistry? themes = null) : IUpdatePreflight
{
    public Task<PreflightResult> RunAsync(CancellationToken cancellationToken = default)
    {
        var messages = new List<string>();
        var passed = true;

        if (features is null)
        {
            messages.Add("Feature registry yok — Feature dep kontrolü atlandı.");
        }
        else
        {
            foreach (var feature in features.Features)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var deps = feature.Manifest.Dependencies ?? [];
                foreach (var dep in deps)
                {
                    var match = features.GetFeature(dep);
                    if (match is null)
                    {
                        passed = false;
                        messages.Add($"Eksik bağımlılık: {feature.Manifest.Id} → {dep}");
                    }
                    else
                    {
                        messages.Add($"Bağımlılık OK: {feature.Manifest.Id} → {dep}");
                    }
                }
            }

            if (features.Features.Count == 0)
                messages.Add("Kayıtlı Feature yok.");
            else
                messages.Add($"Feature sayısı: {features.Features.Count}");
        }

        if (themes is not null && themeValidator is not null)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var active = themes.GetActiveTheme();
            var themeResult = themeValidator.Validate(active);
            if (!themeResult.IsValid)
            {
                passed = false;
                messages.AddRange(themeResult.Errors.Select(m => $"Tema: {m}"));
            }
            else
            {
                messages.Add($"Aktif tema OK: {active.Manifest.Id}");
            }
        }
        else
        {
            messages.Add("Tema validator yok — tema kontrolü atlandı.");
        }

        messages.Add("Preflight tamamlandı (RequiresZest imza sonraki faz).");
        return Task.FromResult(new PreflightResult(passed, messages));
    }
}
