using codeislife.Zest.Core.Installation;
using codeislife.Zest.Core.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Web.Admin.Areas.Admin.Controllers;

/// <summary>
/// First-run setup iskeleti (<c>/admin/setup</c>) — D1 anonim + opsiyonel SetupSecret; D5.
/// Full wizard adımları Faz 5; burada gate + overlay yazma iskeleti.
/// </summary>
[Area("Admin")]
[Route("admin/setup")]
[AllowAnonymous]
public sealed class SetupController(
    IOptions<ZestInstallationOptions> installationOptions,
    IOptions<ZestPersistenceOptions> persistenceOptions,
    IZestInstallationState installationState,
    IZestInstallationConfigWriter installationWriter,
    IZestInstallationConnectionProbe connectionProbe) : Controller
{
    /// <summary>Setup iskelet sayfası.</summary>
    [HttpGet("")]
    [HttpGet("index")]
    public async Task<IActionResult> Index(string? setupSecret = null, CancellationToken cancellationToken = default)
    {
        var model = await BuildModelAsync(setupSecret, cancellationToken).ConfigureAwait(false);
        if (model.SecretRequired && !model.SecretAccepted)
        {
            model.Note = "SetupSecret yapılandırılmış — erişim için gizli anahtar gerekli.";
            return View(model);
        }

        return View(model);
    }

    /// <summary>Overlay yazar → pending-restart (self-restart yok).</summary>
    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(SetupFormModel form, CancellationToken cancellationToken)
    {
        var install = installationOptions.Value;
        var secretOk = AcceptSecret(form.SetupSecret);
        if (!string.IsNullOrWhiteSpace(install.SetupSecret) && !secretOk)
        {
            var denied = await BuildModelAsync(form.SetupSecret, cancellationToken).ConfigureAwait(false);
            denied.Error = "SetupSecret geçersiz.";
            return View(denied);
        }

        if (await installationState.IsInstalledAsync(cancellationToken).ConfigureAwait(false)
            && !install.AllowReconfigure)
        {
            var done = await BuildModelAsync(form.SetupSecret, cancellationToken).ConfigureAwait(false);
            done.Error = "Kurulum tamamlanmış; AllowReconfigure=false.";
            return View(done);
        }

        try
        {
            var marker = await installationWriter.WritePendingRestartAsync(
                new ZestInstallationWriteRequest
                {
                    PersistenceProvider = form.PersistenceProvider,
                    ConnectionString = form.ConnectionString,
                    AuthMode = form.AuthMode,
                    IdentityStore = form.IdentityStore,
                    IdentityConnectionString = form.IdentityConnectionString
                },
                cancellationToken).ConfigureAwait(false);

            var model = await BuildModelAsync(form.SetupSecret, cancellationToken).ConfigureAwait(false);
            model.PendingRestart = true;
            model.WizardStatus = ZestInstallationStatuses.PendingRestart;
            model.Source = marker.Source;
            model.Note = "Overlay yazıldı — Admin (ve Public) process’ini yeniden başlatın. Self-restart yok.";
            model.Message = "Kurulum kaydedildi; restart gerekli.";
            model.PersistenceProvider = marker.PersistenceProvider ?? form.PersistenceProvider ?? "";
            model.AuthMode = marker.AuthMode ?? form.AuthMode ?? "";
            model.IdentityStore = marker.IdentityStore ?? form.IdentityStore ?? "";
            return View(model);
        }
        catch (InvalidOperationException ex)
        {
            var model = await BuildModelAsync(form.SetupSecret, cancellationToken).ConfigureAwait(false);
            model.Error = ex.Message;
            model.PersistenceProvider = form.PersistenceProvider ?? model.PersistenceProvider;
            model.ConnectionString = form.ConnectionString ?? "";
            model.AuthMode = form.AuthMode ?? model.AuthMode;
            model.IdentityStore = form.IdentityStore ?? model.IdentityStore;
            model.IdentityConnectionString = form.IdentityConnectionString ?? "";
            return View(model);
        }
    }

    /// <summary>Provider/CS probe (Faz 4) — sonuç aynı setup sayfasında.</summary>
    [HttpPost("probe")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Probe(SetupFormModel form, CancellationToken cancellationToken)
    {
        var install = installationOptions.Value;
        if (!string.IsNullOrWhiteSpace(install.SetupSecret) && !AcceptSecret(form.SetupSecret))
        {
            var denied = await BuildModelAsync(form.SetupSecret, cancellationToken).ConfigureAwait(false);
            denied.Error = "SetupSecret geçersiz.";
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

        var model = await BuildModelAsync(form.SetupSecret, cancellationToken).ConfigureAwait(false);
        model.PersistenceProvider = form.PersistenceProvider ?? model.PersistenceProvider;
        model.ConnectionString = form.ConnectionString ?? "";
        model.AuthMode = form.AuthMode ?? model.AuthMode;
        model.IdentityStore = form.IdentityStore ?? model.IdentityStore;
        model.IdentityConnectionString = form.IdentityConnectionString ?? "";
        model.Probe = probe;
        model.Message = probe.Ok ? "Probe OK." : "Probe başarısız — ayrıntılara bakın.";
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

        return new SetupViewModel
        {
            Mode = install.Mode.ToString(),
            Installed = installed,
            PendingRestart = pending,
            WizardStatus = pending
                ? ZestInstallationStatuses.PendingRestart
                : (installed ? ZestInstallationStatuses.Completed : "not-installed"),
            Source = marker?.Source,
            SecretRequired = secretRequired,
            SecretAccepted = !secretRequired || secretAccepted,
            SetupSecret = setupSecret,
            StatePath = installationState.ResolvedPath,
            OverlayPath = installationWriter.OverlayPath,
            PersistenceProvider = persistence.Provider.ToString(),
            AuthMode = "CookieStub",
            IdentityStore = "Relational",
            ConnectionString = "",
            IdentityConnectionString = "",
            PersistenceProviderChoices = ["Sqlite", "PostgreSql", "MongoDb"],
            AuthModeChoices = ["CookieStub", "OpenIdConnect", "AspNetIdentity"],
            IdentityStoreChoices = ["Relational", "Mongo"],
            GateActive = ZestInstallationGateEvaluator.IsGateActive(
                install.Mode,
                ZestInstallationEnv.IsCompletedFromEnvironment(),
                installed),
            Note = installed
                ? "Kurulum tamam — /admin normal. Bu sayfa first-run iskeleti."
                : "First-run gate: Persistence + Auth seçip kaydedin; ardından process restart."
        };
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

/// <summary>Setup form POST modeli.</summary>
public sealed class SetupFormModel
{
    public string? SetupSecret { get; set; }
    public string? PersistenceProvider { get; set; }
    public string? ConnectionString { get; set; }
    public string? AuthMode { get; set; }
    public string? IdentityStore { get; set; }
    public string? IdentityConnectionString { get; set; }
}

/// <summary>Setup iskelet view modeli.</summary>
public sealed class SetupViewModel
{
    public required string Mode { get; init; }
    public required bool Installed { get; set; }
    public required bool PendingRestart { get; set; }
    public required string WizardStatus { get; set; }
    public string? Source { get; set; }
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
    public required IReadOnlyList<string> PersistenceProviderChoices { get; init; }
    public required IReadOnlyList<string> AuthModeChoices { get; init; }
    public required IReadOnlyList<string> IdentityStoreChoices { get; init; }
    public required bool GateActive { get; init; }
    public required string Note { get; set; }
    public string? Message { get; set; }
    public string? Error { get; set; }
    public ZestInstallationProbeResult? Probe { get; set; }
}
