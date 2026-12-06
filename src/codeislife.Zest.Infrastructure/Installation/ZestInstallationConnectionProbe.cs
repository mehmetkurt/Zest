using codeislife.Zest.Core.Auth;
using codeislife.Zest.Core.Installation;
using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Infrastructure.Auth.Identity;
using codeislife.Zest.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Hosting;
using MongoDB.Bson;
using MongoDB.Driver;
using Npgsql;

namespace codeislife.Zest.Infrastructure.Installation;

/// <summary>
/// Sqlite yol / Npgsql / Mongo ping + Identity CS mongo-vs-relational ayrımı.
/// Sqlite göreli yol → ContentRoot normalize (CWD drift yok).
/// </summary>
public sealed class ZestInstallationConnectionProbe(IHostEnvironment? environment = null)
    : IZestInstallationConnectionProbe
{
    public const int DefaultTimeoutSeconds = 5;

    public async Task<ZestInstallationProbeResult> ProbeAsync(
        ZestInstallationProbeRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();

        var errors = new List<string>();
        if (!TryParseProvider(request.PersistenceProvider, out var provider, out var providerError))
        {
            return new ZestInstallationProbeResult
            {
                Ok = false,
                PersistenceOk = false,
                PersistenceMessage = providerError,
                Errors = [providerError!]
            };
        }

        var cs = request.ConnectionString;
        if (provider == ZestPersistenceProvider.Sqlite)
        {
            var contentRoot = environment?.ContentRootPath;
            cs = string.IsNullOrWhiteSpace(contentRoot)
                ? ZestSqliteConnectionString.CoerceSharedDefault(cs)
                : ZestSqliteConnectionString.ResolveForHost(cs, contentRoot);
        }
        else if (!string.IsNullOrWhiteSpace(cs))
        {
            cs = cs.Trim();
        }

        string persistenceMessage;
        bool persistenceOk;
        if (string.IsNullOrWhiteSpace(cs) && provider != ZestPersistenceProvider.Sqlite)
        {
            persistenceOk = false;
            persistenceMessage = $"Provider={provider} için ConnectionString zorunlu.";
            errors.Add(persistenceMessage);
        }
        else
        {
            (persistenceOk, persistenceMessage) = await ProbePersistenceAsync(provider, cs!, cancellationToken)
                .ConfigureAwait(false);
            if (!persistenceOk)
                errors.Add(persistenceMessage);
        }

        var authMode = ParseAuthMode(request.AuthMode);
        var identityStore = ParseIdentityStore(request.IdentityStore);
        var identityCs = request.IdentityConnectionString?.Trim();
        var looksLikeMongo = !string.IsNullOrWhiteSpace(identityCs)
            && ZestIdentityServiceCollectionExtensions.LooksLikeMongoConnectionString(identityCs);

        bool identityChecked = false;
        bool? identityOk = null;
        string? identityMessage = null;

        if (authMode == ZestAuthMode.AspNetIdentity)
        {
            identityChecked = true;
            (identityOk, identityMessage) = await ProbeIdentityAsync(
                    identityStore,
                    identityCs,
                    looksLikeMongo,
                    cancellationToken)
                .ConfigureAwait(false);
            if (identityOk == false && !string.IsNullOrWhiteSpace(identityMessage))
                errors.Add(identityMessage);
        }
        else if (!string.IsNullOrWhiteSpace(identityCs))
        {
            identityChecked = true;
            identityOk = true;
            identityMessage =
                $"AuthMode={authMode}: IdentityStore/CS no-op (teşhis). LooksLikeMongo={looksLikeMongo}.";
        }

        return new ZestInstallationProbeResult
        {
            Ok = errors.Count == 0,
            PersistenceProvider = provider.ToString(),
            PersistenceOk = persistenceOk,
            PersistenceMessage = persistenceMessage,
            IdentityChecked = identityChecked,
            IdentityOk = identityOk,
            IdentityMessage = identityMessage,
            IdentityLooksLikeMongo = looksLikeMongo,
            Errors = errors
        };
    }

    private static async Task<(bool Ok, string Message)> ProbePersistenceAsync(
        ZestPersistenceProvider provider,
        string connectionString,
        CancellationToken cancellationToken)
    {
        try
        {
            return provider switch
            {
                ZestPersistenceProvider.Sqlite => ProbeSqlite(connectionString),
                ZestPersistenceProvider.PostgreSql => await ProbeNpgsqlAsync(connectionString, cancellationToken)
                    .ConfigureAwait(false),
                ZestPersistenceProvider.MongoDb => await ProbeMongoAsync(connectionString, cancellationToken)
                    .ConfigureAwait(false),
                _ => (false, $"Desteklenmeyen provider: {provider}")
            };
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return (false, $"{provider} probe hata: {ex.Message}");
        }
    }

    private static (bool Ok, string Message) ProbeSqlite(string connectionString)
    {
        if (connectionString.Contains(":memory:", StringComparison.OrdinalIgnoreCase))
            return (true, "Sqlite :memory: — OK.");

        string? dataSource = null;
        try
        {
            var builder = new SqliteConnectionStringBuilder(connectionString);
            dataSource = builder.DataSource;
        }
        catch (Exception ex)
        {
            return (false, $"Sqlite connection string geçersiz: {ex.Message}");
        }

        if (string.IsNullOrWhiteSpace(dataSource))
            return (false, "Sqlite Data Source boş.");

        var full = Path.GetFullPath(dataSource);
        var dir = Path.GetDirectoryName(full);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            try
            {
                Directory.CreateDirectory(dir);
            }
            catch (Exception ex)
            {
                return (false, $"Sqlite dizin oluşturulamadı '{dir}': {ex.Message}");
            }
        }

        try
        {
            using var conn = new SqliteConnection(connectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT 1;";
            _ = cmd.ExecuteScalar();
            return (true, $"Sqlite OK — Data Source={full}");
        }
        catch (Exception ex)
        {
            return (false, $"Sqlite açılamadı: {ex.Message}");
        }
    }

    private static async Task<(bool Ok, string Message)> ProbeNpgsqlAsync(
        string connectionString,
        CancellationToken cancellationToken)
    {
        var builder = new NpgsqlConnectionStringBuilder(connectionString)
        {
            Timeout = Math.Min(DefaultTimeoutSeconds, 15)
        };
        await using var conn = new NpgsqlConnection(builder.ConnectionString);
        await conn.OpenAsync(cancellationToken).ConfigureAwait(false);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT 1;";
        _ = await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
        return (true, "PostgreSql Npgsql ping OK.");
    }

    private static async Task<(bool Ok, string Message)> ProbeMongoAsync(
        string connectionString,
        CancellationToken cancellationToken)
    {
        if (!ZestIdentityServiceCollectionExtensions.LooksLikeMongoConnectionString(connectionString))
        {
            return (false,
                "MongoDb Provider için mongodb:// veya mongodb+srv:// connection string gerekli.");
        }

        var settings = MongoClientSettings.FromConnectionString(connectionString);
        settings.ServerSelectionTimeout = TimeSpan.FromSeconds(DefaultTimeoutSeconds);
        settings.ConnectTimeout = TimeSpan.FromSeconds(DefaultTimeoutSeconds);
        var client = new MongoClient(settings);
        var db = client.GetDatabase("admin");
        await db.RunCommandAsync<BsonDocument>(
                new BsonDocument("ping", 1),
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
        return (true, "MongoDB ping OK.");
    }

    private static async Task<(bool Ok, string Message)> ProbeIdentityAsync(
        ZestIdentityStoreKind store,
        string? identityCs,
        bool looksLikeMongo,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(identityCs))
        {
            return (false, "AspNetIdentity için IdentityConnectionString önerilir (probe atlandı değil — zorunlu).");
        }

        if (store == ZestIdentityStoreKind.Mongo)
        {
            if (!looksLikeMongo)
            {
                return (false,
                    "IdentityStore=Mongo iken Identity CS mongodb:// olmalı (LooksLikeMongoConnectionString).");
            }

            var (ok, msg) = await ProbeMongoAsync(identityCs, cancellationToken).ConfigureAwait(false);
            return (ok, ok ? "Identity Mongo ping OK." : $"Identity Mongo: {msg}");
        }

        // Relational
        if (looksLikeMongo)
        {
            return (false,
                "IdentityStore=Relational iken Identity CS mongodb:// olamaz (LooksLikeMongoConnectionString).");
        }

        // Sqlite vs Postgres: Npgsql Host= veya Server= ipucu; aksi Sqlite dene
        if (LooksLikeNpgsql(identityCs))
        {
            var (ok, msg) = await ProbeNpgsqlAsync(identityCs, cancellationToken).ConfigureAwait(false);
            return (ok, ok ? "Identity Relational (Npgsql) ping OK." : $"Identity Npgsql: {msg}");
        }

        var sqlite = ProbeSqlite(identityCs);
        return (sqlite.Ok,
            sqlite.Ok ? "Identity Relational (Sqlite) OK." : $"Identity Sqlite: {sqlite.Message}");
    }

    private static bool LooksLikeNpgsql(string cs) =>
        cs.Contains("Host=", StringComparison.OrdinalIgnoreCase)
        || cs.Contains("Username=", StringComparison.OrdinalIgnoreCase)
        || cs.Contains("User ID=", StringComparison.OrdinalIgnoreCase)
        || cs.Contains("Server=", StringComparison.OrdinalIgnoreCase);

    private static bool TryParseProvider(string? value, out ZestPersistenceProvider provider, out string? error)
    {
        provider = ZestPersistenceProvider.Sqlite;
        error = null;
        if (string.IsNullOrWhiteSpace(value))
        {
            error = "persistenceProvider gerekli (Sqlite|PostgreSql|MongoDb).";
            return false;
        }

        if (!Enum.TryParse(value.Trim(), ignoreCase: true, out provider) || !Enum.IsDefined(provider))
        {
            error = $"Bilinmeyen persistenceProvider '{value}'.";
            return false;
        }

        return true;
    }

    private static ZestAuthMode ParseAuthMode(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return ZestAuthMode.CookieStub;
        return Enum.TryParse<ZestAuthMode>(value.Trim(), ignoreCase: true, out var mode) && Enum.IsDefined(mode)
            ? mode
            : ZestAuthMode.CookieStub;
    }

    private static ZestIdentityStoreKind ParseIdentityStore(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return ZestIdentityStoreKind.Relational;
        return Enum.TryParse<ZestIdentityStoreKind>(value.Trim(), ignoreCase: true, out var store)
               && Enum.IsDefined(store)
            ? store
            : ZestIdentityStoreKind.Relational;
    }
}
