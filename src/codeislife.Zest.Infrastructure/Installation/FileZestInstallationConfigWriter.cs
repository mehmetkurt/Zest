using System.Text.Json;
using System.Text.Json.Nodes;
using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Installation;
using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Infrastructure.Persistence;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Infrastructure.Installation;

/// <summary>
/// <c>appsettings.Installation.json</c> yazar + marker <c>pending-restart</c>.
/// </summary>
public sealed class FileZestInstallationConfigWriter : IZestInstallationConfigWriter
{
    private static readonly JsonSerializerOptions WriteJsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly IZestInstallationState _state;
    private readonly string _overlayPath;

    public FileZestInstallationConfigWriter(
        IZestInstallationState state,
        IOptions<ZestInstallationOptions> options,
        IHostEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(environment);
        _state = state;
        _overlayPath = ZestInstallationPaths.ResolveOverlayPath(options.Value, environment.ContentRootPath);
    }

    /// <summary>Test ctor.</summary>
    public FileZestInstallationConfigWriter(IZestInstallationState state, string overlayPath)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentException.ThrowIfNullOrWhiteSpace(overlayPath);
        _state = state;
        _overlayPath = Path.GetFullPath(overlayPath);
    }

    public string OverlayPath => _overlayPath;

    public async Task<ZestInstallationMarker> WritePendingRestartAsync(
        ZestInstallationWriteRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();

        var provider = ParseProvider(request.PersistenceProvider);
        var authMode = ParseAuthMode(request.AuthMode);
        var identityStore = ParseIdentityStore(request.IdentityStore, authMode);

        var csName = string.IsNullOrWhiteSpace(request.ConnectionStringName)
            ? "Zest"
            : request.ConnectionStringName.Trim();
        var identityCsName = string.IsNullOrWhiteSpace(request.IdentityConnectionStringName)
            ? "ZestIdentity"
            : request.IdentityConnectionStringName.Trim();

        if (provider != ZestPersistenceProvider.Sqlite
            && string.IsNullOrWhiteSpace(request.ConnectionString))
        {
            throw new InvalidOperationException(
                $"Persistence Provider={provider} için ConnectionString zorunlu.");
        }

        // Sqlite: boş/legacy/per-host (bare veya …/Web.*/zest.db) → göreli shared
        var connectionString = provider == ZestPersistenceProvider.Sqlite
            ? ZestSqliteConnectionString.CoerceSharedDefault(request.ConnectionString)
            : request.ConnectionString!.Trim();

        var authNode = new JsonObject
        {
            ["Mode"] = authMode.ToString(),
            ["IdentityStore"] = identityStore.ToString()
        };

        if (authMode == ZestAuthMode.AspNetIdentity)
        {
            var identityNode = new JsonObject
            {
                ["HostWiringComplete"] = true
            };
            if (!string.IsNullOrWhiteSpace(request.SeedAdminPassword))
                identityNode["SeedAdminPassword"] = request.SeedAdminPassword.Trim();

            authNode["AspNetIdentity"] = identityNode;
        }

        var root = new JsonObject
        {
            ["ConnectionStrings"] = new JsonObject
            {
                [csName] = connectionString
            },
            ["Zest"] = new JsonObject
            {
                ["Persistence"] = new JsonObject
                {
                    ["Provider"] = provider.ToString(),
                    ["ConnectionStringName"] = csName
                },
                ["Auth"] = authNode
            }
        };

        if (!string.IsNullOrWhiteSpace(request.IdentityConnectionString))
        {
            root["ConnectionStrings"]![identityCsName] = request.IdentityConnectionString.Trim();
        }

        var directory = Path.GetDirectoryName(_overlayPath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var temp = _overlayPath + ".tmp-" + Guid.NewGuid().ToString("N");
        try
        {
            await File.WriteAllTextAsync(temp, root.ToJsonString(WriteJsonOptions), cancellationToken)
                .ConfigureAwait(false);
            File.Move(temp, _overlayPath, overwrite: true);
        }
        catch
        {
            TryDelete(temp);
            throw;
        }

        string? pendingRecipe = null;
        if (request.ApplyRecipe)
        {
            var recipe = string.IsNullOrWhiteSpace(request.RecipeName)
                ? "baseline"
                : request.RecipeName.Trim();
            pendingRecipe = recipe;
        }

        var marker = new ZestInstallationMarker
        {
            Version = 1,
            Status = ZestInstallationStatuses.PendingRestart,
            CompletedUtc = null,
            PersistenceProvider = provider.ToString(),
            IdentityStore = identityStore.ToString(),
            AuthMode = authMode.ToString(),
            RecipeApplied = null,
            PendingRecipe = pendingRecipe,
            Source = ZestInstallationSource.Wizard
        };

        await _state.WriteAsync(marker, cancellationToken).ConfigureAwait(false);
        return marker;
    }

    private static ZestPersistenceProvider ParseProvider(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException("persistenceProvider gerekli (Sqlite|PostgreSql|MongoDb).");

        if (!Enum.TryParse<ZestPersistenceProvider>(value.Trim(), ignoreCase: true, out var provider)
            || !Enum.IsDefined(provider))
        {
            throw new InvalidOperationException(
                $"Bilinmeyen persistenceProvider '{value}'. Desteklenen: Sqlite, PostgreSql, MongoDb.");
        }

        return provider;
    }

    private static ZestAuthMode ParseAuthMode(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return ZestAuthMode.CookieStub;

        if (!Enum.TryParse<ZestAuthMode>(value.Trim(), ignoreCase: true, out var mode)
            || !Enum.IsDefined(mode))
        {
            throw new InvalidOperationException(
                $"Bilinmeyen authMode '{value}'. Desteklenen: CookieStub, OpenIdConnect, AspNetIdentity.");
        }

        return mode;
    }

    private static ZestIdentityStoreKind ParseIdentityStore(string? value, ZestAuthMode authMode)
    {
        if (string.IsNullOrWhiteSpace(value))
            return ZestIdentityStoreKind.Relational;

        if (!Enum.TryParse<ZestIdentityStoreKind>(value.Trim(), ignoreCase: true, out var store)
            || !Enum.IsDefined(store))
        {
            throw new InvalidOperationException(
                $"Bilinmeyen identityStore '{value}'. Desteklenen: Relational, Mongo.");
        }

        if (authMode != ZestAuthMode.AspNetIdentity && store == ZestIdentityStoreKind.Mongo)
        {
            // CookieStub/OIDC’te IdentityStore no-op; yine de yazılabilir (teşhis).
        }

        return store;
    }

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path))
                File.Delete(path);
        }
        catch
        {
            // best-effort
        }
    }
}
