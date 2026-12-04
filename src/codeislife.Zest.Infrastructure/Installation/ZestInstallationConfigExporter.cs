using System.Text.Json;
using System.Text.Json.Nodes;
using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Installation;
using codeislife.Zest.Core.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Infrastructure.Installation;

/// <summary>
/// Installation teşhis/export — overlay + marker + aktif seçiciler; secret maskeli.
/// </summary>
public sealed class ZestInstallationConfigExporter(
    IZestInstallationState state,
    IZestInstallationConfigWriter writer,
    IOptions<ZestInstallationOptions> installationOptions,
    IOptions<ZestPersistenceOptions> persistenceOptions,
    IOptions<ZestAuthOptions> authOptions,
    IConfiguration configuration)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task<ZestInstallationExportDocument> ExportAsync(
        CancellationToken cancellationToken = default)
    {
        var install = installationOptions.Value;
        var persistence = persistenceOptions.Value;
        var auth = authOptions.Value;
        var marker = await state.ReadAsync(cancellationToken).ConfigureAwait(false);
        var installed = marker?.IsCompleted == true;
        var pending = string.Equals(
            marker?.Status,
            ZestInstallationStatuses.PendingRestart,
            StringComparison.OrdinalIgnoreCase);

        var csName = string.IsNullOrWhiteSpace(persistence.ConnectionStringName)
            ? "Zest"
            : persistence.ConnectionStringName;
        var identityCsName = "ZestIdentity";
        var cs = configuration.GetConnectionString(csName);
        var identityCs = configuration.GetConnectionString(identityCsName);

        object? overlayMasked = null;
        if (File.Exists(writer.OverlayPath))
        {
            var raw = await File.ReadAllTextAsync(writer.OverlayPath, cancellationToken)
                .ConfigureAwait(false);
            overlayMasked = MaskOverlayJson(raw);
        }

        return new ZestInstallationExportDocument
        {
            ExportedUtc = DateTimeOffset.UtcNow.ToString("O"),
            Mode = install.Mode.ToString(),
            Installed = installed,
            AllowReconfigure = install.AllowReconfigure,
            PendingRestart = pending,
            Source = marker?.Source,
            StatePath = state.ResolvedPath,
            OverlayPath = writer.OverlayPath,
            PersistenceProvider = persistence.Provider.ToString(),
            AuthMode = auth.Mode.ToString(),
            IdentityStore = auth.IdentityStore.ToString(),
            ConnectionStringMasked = ZestInstallationSecretMasker.MaskConnectionString(cs),
            IdentityConnectionStringMasked = ZestInstallationSecretMasker.MaskConnectionString(identityCs),
            HasSetupSecret = !string.IsNullOrWhiteSpace(install.SetupSecret),
            RecipeApplied = marker?.RecipeApplied,
            PendingRecipe = marker?.PendingRecipe,
            OverlayMasked = overlayMasked,
            Marker = marker is null
                ? null
                : new
                {
                    version = marker.Version,
                    status = marker.Status,
                    completedUtc = marker.CompletedUtc,
                    persistenceProvider = marker.PersistenceProvider,
                    identityStore = marker.IdentityStore,
                    authMode = marker.AuthMode,
                    recipeApplied = marker.RecipeApplied,
                    pendingRecipe = marker.PendingRecipe,
                    source = marker.Source
                }
        };
    }

    public string Serialize(ZestInstallationExportDocument document) =>
        JsonSerializer.Serialize(document, JsonOptions);

    /// <summary>Overlay JSON düğümünde CS/seed/SetupSecret maskeler (test + export).</summary>
    public static JsonNode? MaskOverlayJson(string json)
    {
        try
        {
            var node = JsonNode.Parse(json);
            if (node is null)
                return null;

            MaskConnectionStringsNode(node["ConnectionStrings"] as JsonObject);
            var auth = node["Zest"]?["Auth"] as JsonObject;
            var identity = auth?["AspNetIdentity"] as JsonObject;
            if (identity is not null)
            {
                if (identity["SeedAdminPassword"] is not null)
                    identity["SeedAdminPassword"] = ZestInstallationSecretMasker.Mask;
                if (identity["SeedEditorPassword"] is not null)
                    identity["SeedEditorPassword"] = ZestInstallationSecretMasker.Mask;
            }

            var install = node["Zest"]?["Installation"] as JsonObject;
            if (install?["SetupSecret"] is not null)
                install["SetupSecret"] = ZestInstallationSecretMasker.Mask;

            return node;
        }
        catch (JsonException)
        {
            return JsonValue.Create("[overlay parse failed]");
        }
    }

    private static void MaskConnectionStringsNode(JsonObject? connections)
    {
        if (connections is null)
            return;

        foreach (var key in connections.Select(p => p.Key).ToList())
        {
            var value = connections[key]?.GetValue<string>();
            if (value is not null)
                connections[key] = ZestInstallationSecretMasker.MaskConnectionString(value);
        }
    }
}
