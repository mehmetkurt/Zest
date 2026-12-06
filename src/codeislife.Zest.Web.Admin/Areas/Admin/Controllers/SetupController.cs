using codeislife.Zest.Core.Installation;
using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>
/// First-run wizard (<c>/admin/setup</c>) — D1 anonim + SetupSecret; D5.
/// Adımlar: Provider → CS → Auth/IdentityStore → (ops.) admin şifre → Recipe.
/// PendingRecipe → restart hook; teşhis <c>/admin/settings/installation</c>.
/// </summary>
[Area("Admin")]
[Route("admin/setup")]
[AllowAnonymous]
public sealed class SetupController(
    IOptions<ZestInstallationOptions> installationOptions,
    IOptions<ZestPersistenceOptions> persistenceOptions,
    IZestInstallationState installationState,
    IZestInstallationConfigWriter installationWriter,
    IZestInstallationConnectionProbe connectionProbe,
    IZestProcessRestarter processRestarter) : Controller
{
    /// <summary>Wizard GET — <c>/admin/setup</c> ve <c>/admin/setup/index</c>.</summary>
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index(string? setupSecret = null, int step = 1, CancellationToken cancellationToken = default)
    {
        var model = await BuildModelAsync(setupSecret, cancellationToken).ConfigureAwait(false);
        if (model.SecretRequired && !model.SecretAccepted)
        {
            model.Note = "Bu kurulum korumalı. Devam etmek için kurulum anahtarını girin.";
            return View(model);
        }

        model.Step = ClampStep(step, model.AuthMode);
        return View(model);
    }

    /// <summary>
    /// Wizard POST — next/back/probe/save.
    /// <c>index</c> de kabul edilir: Razor <c>asp-action="Index"</c> bazen <c>/admin/setup/index</c> üretir (aksi halde 405).
    /// </summary>
    [HttpPost("")]
    [HttpPost("index")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(SetupFormModel form, CancellationToken cancellationToken)
    {
        var install = installationOptions.Value;
        var secretOk = AcceptSecret(form.SetupSecret);
        if (!string.IsNullOrWhiteSpace(install.SetupSecret) && !secretOk)
        {
            var denied = await BuildModelAsync(form.SetupSecret, cancellationToken).ConfigureAwait(false);
            denied.Error = "Kurulum anahtarı geçersiz. Anahtarı kontrol edip yeniden deneyin.";
            return View(denied);
        }

        var action = (form.WizardAction ?? "next").Trim().ToLowerInvariant();
        if (action is "probe")
            return await ProbeCoreAsync(form, cancellationToken).ConfigureAwait(false);

        if (action is "back")
        {
            var back = await BuildModelFromFormAsync(form, cancellationToken).ConfigureAwait(false);
            back.Step = ZestInstallationWizardSteps.Previous(form.Step, form.AuthMode);
            back.Message = null;
            back.Error = null;
            return View(back);
        }

        if (action is "next")
        {
            var next = await BuildModelFromFormAsync(form, cancellationToken).ConfigureAwait(false);
            if (!ValidateStep(form, out var stepError))
            {
                next.Error = stepError;
                next.Step = ClampStep(form.Step, form.AuthMode);
                return View(next);
            }

            next.Step = ZestInstallationWizardSteps.Next(form.Step, form.AuthMode);
            next.Message = null;
            next.Error = null;
            next.ProviderChangeWarning = ZestInstallationSecretMasker.ProviderChangeWarning(
                next.ActivePersistenceProvider,
                next.PersistenceProvider);
            return View(next);
        }

        // save
        if (await installationState.IsInstalledAsync(cancellationToken).ConfigureAwait(false)
            && !install.AllowReconfigure)
        {
            var done = await BuildModelAsync(form.SetupSecret, cancellationToken).ConfigureAwait(false);
            done.Error = "Kurulum zaten tamamlanmış. Yeniden yapılandırma kapalı.";
            done.Step = ZestInstallationWizardSteps.Last;
            return View(done);
        }

        var providerCheck = new SetupFormModel
        {
            PersistenceProvider = form.PersistenceProvider,
            ConnectionString = form.ConnectionString,
            AuthMode = form.AuthMode,
            Step = ZestInstallationWizardSteps.Provider
        };
        var connectionCheck = new SetupFormModel
        {
            PersistenceProvider = form.PersistenceProvider,
            ConnectionString = form.ConnectionString,
            AuthMode = form.AuthMode,
            Step = ZestInstallationWizardSteps.Connection
        };
        if (!ValidateStep(providerCheck, out var providerError))
        {
            var invalid = await BuildModelFromFormAsync(form, cancellationToken).ConfigureAwait(false);
            invalid.Error = providerError;
            invalid.Step = ZestInstallationWizardSteps.Provider;
            return View(invalid);
        }

        if (!ValidateStep(connectionCheck, out var csError))
        {
            var invalid = await BuildModelFromFormAsync(form, cancellationToken).ConfigureAwait(false);
            invalid.Error = csError;
            invalid.Step = ZestInstallationWizardSteps.Connection;
            return View(invalid);
        }

        try
        {
            var previousProvider = (await installationState.ReadAsync(cancellationToken).ConfigureAwait(false))
                ?.PersistenceProvider
                ?? persistenceOptions.Value.Provider.ToString();

            var marker = await installationWriter.WritePendingRestartAsync(
                new ZestInstallationWriteRequest
                {
                    PersistenceProvider = form.PersistenceProvider,
                    ConnectionString = form.ConnectionString,
                    AuthMode = form.AuthMode,
                    IdentityStore = form.IdentityStore,
                    IdentityConnectionString = form.IdentityConnectionString,
                    SeedAdminPassword = form.SeedAdminPassword,
                    ApplyRecipe = form.ApplyRecipe,
                    RecipeName = form.RecipeName
                },
                cancellationToken).ConfigureAwait(false);

            var model = await BuildModelFromFormAsync(form, cancellationToken).ConfigureAwait(false);
            model.PendingRestart = true;
            model.RestartScheduled = true;
            model.Installed = false;
            model.WizardStatus = ZestInstallationStatuses.PendingRestart;
            model.Source = marker.Source;
            model.PendingRecipe = marker.PendingRecipe;
            model.Step = ZestInstallationWizardSteps.Last;
            model.Writable = false;
            model.ProviderChangeWarning = ZestInstallationSecretMasker.ProviderChangeWarning(
                previousProvider,
                marker.PersistenceProvider);
            model.Note = "Kurulum kaydedildi. Uygulama birkaç saniye içinde otomatik yeniden başlar.";
            model.Message = marker.PendingRecipe is null
                ? "Yeniden başladıktan sonra Admin’e giriş yapabilirsiniz."
                : $"Yeniden başladıktan sonra “{marker.PendingRecipe}” içerik şablonu bir kez uygulanır; ardından Admin’e geçebilirsiniz.";

            // Overlay yüklensin diye process’i yenile (yanıt önce client’a gitsin).
            processRestarter.RequestRestart(TimeSpan.FromSeconds(1.5));
            return View(model);
        }
        catch (InvalidOperationException ex)
        {
            var model = await BuildModelFromFormAsync(form, cancellationToken).ConfigureAwait(false);
            model.Error = FriendlyWriteError(ex.Message);
            model.Step = ZestInstallationWizardSteps.Last;
            return View(model);
        }
    }

    /// <summary>Provider/CS probe (Faz 4) — sonuç wizard adımında.</summary>
    [HttpPost("probe")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Probe(SetupFormModel form, CancellationToken cancellationToken)
    {
        form.WizardAction = "probe";
        return Index(form, cancellationToken);
    }

    private async Task<IActionResult> ProbeCoreAsync(SetupFormModel form, CancellationToken cancellationToken)
    {
        var install = installationOptions.Value;
        if (!string.IsNullOrWhiteSpace(install.SetupSecret) && !AcceptSecret(form.SetupSecret))
        {
            var denied = await BuildModelAsync(form.SetupSecret, cancellationToken).ConfigureAwait(false);
            denied.Error = "Kurulum anahtarı geçersiz. Anahtarı kontrol edip yeniden deneyin.";
            return View("Index", denied);
        }

        var probe = await connectionProbe.ProbeAsync(
            new ZestInstallationProbeRequest
            {
                PersistenceProvider = form.PersistenceProvider,
                ConnectionString = form.ConnectionString,
                AuthMode = form.AuthMode,
                IdentityStore = form.IdentityStore,
                IdentityConnectionString = form.IdentityConnectionString
            },
            cancellationToken).ConfigureAwait(false);

        var model = await BuildModelFromFormAsync(form, cancellationToken).ConfigureAwait(false);
        model.Step = ClampStep(
            form.Step <= 0 ? ZestInstallationWizardSteps.Connection : form.Step,
            form.AuthMode);
        model.Probe = probe;
        model.Message = probe.Ok
            ? "Bağlantı denemesi başarılı. İleri ile devam edebilirsiniz."
            : "Bağlantı denemesi başarısız. Bilgileri kontrol edip yeniden deneyin.";
        if (!probe.Ok)
            model.Error = string.Join(" · ", probe.Errors);
        return View("Index", model);
    }

    private async Task<SetupViewModel> BuildModelAsync(string? setupSecret, CancellationToken cancellationToken)
    {
        var install = installationOptions.Value;
        var persistence = persistenceOptions.Value;
        var marker = await installationState.ReadAsync(cancellationToken).ConfigureAwait(false);
        var installed = marker?.IsCompleted == true;
        var pending = string.Equals(
            marker?.Status,
            ZestInstallationStatuses.PendingRestart,
            StringComparison.OrdinalIgnoreCase);
        var secretRequired = !string.IsNullOrWhiteSpace(install.SetupSecret);
        var secretAccepted = AcceptSecret(setupSecret);
        var writable = (!installed && !pending) || install.AllowReconfigure;

        return new SetupViewModel
        {
            Mode = install.Mode.ToString(),
            Installed = installed,
            PendingRestart = pending,
            WizardStatus = pending
                ? ZestInstallationStatuses.PendingRestart
                : (installed ? ZestInstallationStatuses.Completed : "not-installed"),
            Source = marker?.Source,
            PendingRecipe = marker?.PendingRecipe,
            SecretRequired = secretRequired,
            SecretAccepted = !secretRequired || secretAccepted,
            SetupSecret = setupSecret,
            StatePath = installationState.ResolvedPath,
            OverlayPath = installationWriter.OverlayPath,
            PersistenceProvider = persistence.Provider.ToString(),
            AuthMode = "CookieStub",
            IdentityStore = "Relational",
            ConnectionString = persistence.Provider == ZestPersistenceProvider.Sqlite
                ? ZestPersistenceServiceCollectionExtensions.DefaultSqliteConnection
                : "",
            IdentityConnectionString = "",
            SeedAdminPassword = "",
            ApplyRecipe = false,
            RecipeName = "baseline",
            PersistenceProviderChoices = ["Sqlite", "PostgreSql", "MongoDb"],
            AuthModeChoices = ["CookieStub", "OpenIdConnect", "AspNetIdentity"],
            IdentityStoreChoices = ["Relational", "Mongo"],
            RecipeChoices = ["baseline", "usta-baseline"],
            GateActive = ZestInstallationGateEvaluator.IsGateActive(
                install.Mode,
                ZestInstallationEnv.IsCompletedFromEnvironment(),
                installed),
            Writable = writable,
            AllowReconfigure = install.AllowReconfigure,
            ReconfigureMode = installed && install.AllowReconfigure,
            ActivePersistenceProvider = persistence.Provider.ToString(),
            Step = ZestInstallationWizardSteps.First,
            Note = installed && install.AllowReconfigure
                ? "Yeniden yapılandırma açık. Veri deposunu değiştirirseniz mevcut içerik otomatik taşınmaz."
                : installed
                    ? "Kurulum tamamlandı. Bu ekran özet içindir; günlük işler için Admin menüsünü kullanın."
                    : pending
                        ? "Kayıt alındı — uygulamayı yeniden başlatın. Yeniden başlatılana kadar değişiklik yapılamaz."
                        : "Birkaç adımda veritabanı, giriş yöntemi ve isteğe bağlı örnek içeriği seçin."
        };
    }

    private async Task<SetupViewModel> BuildModelFromFormAsync(SetupFormModel form, CancellationToken cancellationToken)
    {
        var model = await BuildModelAsync(form.SetupSecret, cancellationToken).ConfigureAwait(false);
        model.PersistenceProvider = form.PersistenceProvider ?? model.PersistenceProvider;
        model.ConnectionString = form.ConnectionString ?? "";
        model.AuthMode = form.AuthMode ?? model.AuthMode;
        model.IdentityStore = form.IdentityStore ?? model.IdentityStore;
        model.IdentityConnectionString = form.IdentityConnectionString ?? "";
        model.SeedAdminPassword = form.SeedAdminPassword ?? "";
        model.ApplyRecipe = form.ApplyRecipe;
        model.RecipeName = string.IsNullOrWhiteSpace(form.RecipeName) ? "baseline" : form.RecipeName.Trim();
        model.Step = ClampStep(form.Step, model.AuthMode);
        model.SetupSecret = form.SetupSecret;
        return model;
    }

    private static bool ValidateStep(SetupFormModel form, out string? error)
    {
        error = null;
        var step = form.Step <= 0 ? ZestInstallationWizardSteps.First : form.Step;
        if (step == ZestInstallationWizardSteps.Provider
            && string.IsNullOrWhiteSpace(form.PersistenceProvider))
        {
            error = "Veri deposu seçin (SQLite, PostgreSQL veya MongoDB).";
            return false;
        }

        if (step == ZestInstallationWizardSteps.Connection)
        {
            var provider = form.PersistenceProvider?.Trim() ?? "";
            if (!provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase)
                && string.IsNullOrWhiteSpace(form.ConnectionString))
            {
                error = $"{FriendlyProvider(provider)} için bağlantı bilgisi zorunludur.";
                return false;
            }
        }

        if (step == ZestInstallationWizardSteps.Auth
            && string.IsNullOrWhiteSpace(form.AuthMode))
        {
            error = "Giriş yöntemini seçin.";
            return false;
        }

        return true;
    }

    private static string FriendlyProvider(string? provider) =>
        (provider ?? "").Trim().ToLowerInvariant() switch
        {
            "sqlite" => "SQLite",
            "postgresql" => "PostgreSQL",
            "mongodb" => "MongoDB",
            _ => string.IsNullOrWhiteSpace(provider) ? "Seçilen depo" : provider.Trim()
        };

    private static string FriendlyWriteError(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
            return "Kurulum kaydedilemedi. Bilgileri kontrol edip yeniden deneyin.";
        if (message.Contains("persistenceProvider", StringComparison.OrdinalIgnoreCase))
            return "Veri deposu seçimi geçersiz. SQLite, PostgreSQL veya MongoDB seçin.";
        if (message.Contains("ConnectionString", StringComparison.OrdinalIgnoreCase)
            || message.Contains("connection", StringComparison.OrdinalIgnoreCase))
            return "Bağlantı bilgisi eksik veya geçersiz. SQLite dışında bağlantı dizesi zorunludur.";
        return message;
    }

    private static int ClampStep(int step, string? authMode)
    {
        if (step < ZestInstallationWizardSteps.First)
            return ZestInstallationWizardSteps.First;
        if (step > ZestInstallationWizardSteps.Last)
            return ZestInstallationWizardSteps.Last;
        if (step == ZestInstallationWizardSteps.AdminPassword
            && !ZestInstallationWizardSteps.IsAspNetIdentity(authMode))
            return ZestInstallationWizardSteps.Recipe;
        return step;
    }

    private bool AcceptSecret(string? provided)
    {
        var expected = installationOptions.Value.SetupSecret;
        if (string.IsNullOrWhiteSpace(expected))
            return true;

        return !string.IsNullOrWhiteSpace(provided)
               && string.Equals(provided.Trim(), expected.Trim(), StringComparison.Ordinal);
    }
}

/// <summary>Setup wizard form POST modeli.</summary>
public sealed class SetupFormModel
{
    public string? SetupSecret { get; set; }
    public string? PersistenceProvider { get; set; }
    public string? ConnectionString { get; set; }
    public string? AuthMode { get; set; }
    public string? IdentityStore { get; set; }
    public string? IdentityConnectionString { get; set; }
    public string? SeedAdminPassword { get; set; }
    public bool ApplyRecipe { get; set; }
    public string? RecipeName { get; set; }
    public int Step { get; set; } = ZestInstallationWizardSteps.First;
    /// <summary><c>next</c> · <c>back</c> · <c>probe</c> · <c>save</c></summary>
    public string? WizardAction { get; set; }
}

/// <summary>Setup wizard view modeli.</summary>
public sealed class SetupViewModel
{
    public required string Mode { get; init; }
    public required bool Installed { get; set; }
    public required bool PendingRestart { get; set; }
    public required string WizardStatus { get; set; }
    public string? Source { get; set; }
    public string? PendingRecipe { get; set; }
    public required bool SecretRequired { get; init; }
    public required bool SecretAccepted { get; init; }
    public string? SetupSecret { get; set; }
    public required string StatePath { get; init; }
    public required string OverlayPath { get; init; }
    public required string PersistenceProvider { get; set; }
    public required string AuthMode { get; set; }
    public required string IdentityStore { get; set; }
    public string ConnectionString { get; set; } = "";
    public string IdentityConnectionString { get; set; } = "";
    public string SeedAdminPassword { get; set; } = "";
    public bool ApplyRecipe { get; set; }
    public string RecipeName { get; set; } = "baseline";
    public required IReadOnlyList<string> PersistenceProviderChoices { get; init; }
    public required IReadOnlyList<string> AuthModeChoices { get; init; }
    public required IReadOnlyList<string> IdentityStoreChoices { get; init; }
    public required IReadOnlyList<string> RecipeChoices { get; init; }
    public required bool GateActive { get; init; }
    public required bool Writable { get; set; }
    public bool AllowReconfigure { get; set; }
    public bool ReconfigureMode { get; set; }
    public string ActivePersistenceProvider { get; set; } = "";
    public string? ProviderChangeWarning { get; set; }
    public int Step { get; set; } = ZestInstallationWizardSteps.First;
    public required string Note { get; set; }
    public string? Message { get; set; }
    public string? Error { get; set; }
    public ZestInstallationProbeResult? Probe { get; set; }

    /// <summary>Kaydet sonrası otomatik process restart planlandı.</summary>
    public bool RestartScheduled { get; set; }
}
