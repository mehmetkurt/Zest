using System.Text.Json;
using codeislife.Zest.Core.Installation;
using codeislife.Zest.Core.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Infrastructure.Persistence;

/// <summary>
/// DataDir altındaki JSON registry ile dual-host shared-CS fingerprint (CPH-DB0).
/// </summary>
public sealed class FileZestSharedCmsGuard(
    IOptions<ZestSharedCmsOptions> sharedOptions,
    IOptions<ZestPersistenceOptions> persistenceOptions,
    IOptions<ZestInstallationOptions> installationOptions,
    IConfiguration configuration,
    IHostEnvironment environment,
    ILogger<FileZestSharedCmsGuard> logger) : IZestSharedCmsGuard
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly object _gate = new();

    public Task PublishAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var opts = sharedOptions.Value;
        if (!opts.Enabled)
            return Task.CompletedTask;

        var hostId = ResolveHostId(opts);
        var fingerprint = ComputeFingerprint();
        var path = ResolveRegistryPath();
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);

        lock (_gate)
        {
            var registry = ReadRegistry(path);
            registry.Hosts[hostId] = new HostEntry
            {
                Fingerprint = fingerprint,
                UpdatedAtUtc = DateTimeOffset.UtcNow
            };
            var json = JsonSerializer.Serialize(registry, JsonOptions);
            File.WriteAllText(path, json);
        }

        logger.LogInformation(
            "Shared-CMS fingerprint yayımlandı: host={HostId} fp={Fingerprint} path={Path}",
            hostId,
            fingerprint,
            path);
        return Task.CompletedTask;
    }

    public Task<ZestSharedCmsGuardResult> EvaluateAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var opts = sharedOptions.Value;
        var hostId = ResolveHostId(opts);
        var fingerprint = ComputeFingerprint();

        if (!opts.Enabled)
        {
            return Task.FromResult(new ZestSharedCmsGuardResult(
                Consistent: true,
                Enabled: false,
                HostId: hostId,
                Fingerprint: fingerprint,
                PeerFingerprints: [],
                Message: "Shared-CMS guard kapalı."));
        }

        var path = ResolveRegistryPath();
        SharedCmsRegistry registry;
        lock (_gate)
        {
            registry = ReadRegistry(path);
        }

        var peers = registry.Hosts
            .Where(kv => !string.Equals(kv.Key, hostId, StringComparison.OrdinalIgnoreCase))
            .Select(kv => $"{kv.Key}={kv.Value.Fingerprint}")
            .ToArray();

        var drift = registry.Hosts
            .Where(kv => !string.Equals(kv.Key, hostId, StringComparison.OrdinalIgnoreCase))
            .Where(kv => !ZestSharedCmsFingerprint.EqualsNormalized(kv.Value.Fingerprint, fingerprint))
            .Select(kv => $"{kv.Key}:{kv.Value.Fingerprint}")
            .ToArray();

        if (drift.Length > 0)
        {
            var message =
                $"Shared-CS/Provider drift: bu host ({hostId})={fingerprint}; uyumsuz peer: {string.Join(", ", drift)}. " +
                "Admin ve Public aynı ConnectionStrings:Zest + Zest:Persistence:Provider kullanmalı.";
            logger.LogError("{Message}", message);
            return Task.FromResult(new ZestSharedCmsGuardResult(
                Consistent: false,
                Enabled: true,
                HostId: hostId,
                Fingerprint: fingerprint,
                PeerFingerprints: peers,
                Message: message));
        }

        var messageOk = peers.Length == 0
            ? $"Shared-CMS fingerprint OK (peer henüz yok): {hostId}={fingerprint}"
            : $"Shared-CMS fingerprint OK: {hostId}={fingerprint}; peer sayısı={peers.Length}";

        return Task.FromResult(new ZestSharedCmsGuardResult(
            Consistent: true,
            Enabled: true,
            HostId: hostId,
            Fingerprint: fingerprint,
            PeerFingerprints: peers,
            Message: messageOk));
    }

    private string ComputeFingerprint()
    {
        var persistence = persistenceOptions.Value;
        var name = string.IsNullOrWhiteSpace(persistence.ConnectionStringName)
            ? ZestPersistenceServiceCollectionExtensions.DefaultConnectionName
            : persistence.ConnectionStringName.Trim();
        var cs = configuration.GetConnectionString(name)
                 ?? (persistence.Provider == ZestPersistenceProvider.Sqlite
                     ? ZestPersistenceServiceCollectionExtensions.DefaultSqliteConnection
                     : throw new InvalidOperationException(
                         $"Shared-CMS fingerprint için ConnectionStrings:{name} eksik."));

        // Sqlite: legacy coerce + ContentRoot mutlak yol (peer fingerprint normalize)
        if (persistence.Provider == ZestPersistenceProvider.Sqlite)
            cs = ZestSqliteConnectionString.ResolveForHost(cs, environment.ContentRootPath);

        return ZestSharedCmsFingerprint.Compute(
            persistence.Provider,
            cs,
            environment.ContentRootPath);
    }

    private string ResolveRegistryPath()
    {
        var dataDir = ZestInstallationPaths.ResolveDataDir(
            installationOptions.Value.DataDir,
            environment.ContentRootPath);
        var fileName = string.IsNullOrWhiteSpace(sharedOptions.Value.FileName)
            ? "shared-cms.fingerprint.json"
            : sharedOptions.Value.FileName.Trim();
        return Path.GetFullPath(Path.Combine(dataDir, fileName));
    }

    private string ResolveHostId(ZestSharedCmsOptions opts)
    {
        if (!string.IsNullOrWhiteSpace(opts.HostId))
            return opts.HostId.Trim();

        var app = environment.ApplicationName ?? "";
        if (app.Contains("Admin", StringComparison.OrdinalIgnoreCase))
            return "Admin";
        if (app.Contains("Public", StringComparison.OrdinalIgnoreCase))
            return "Public";
        return string.IsNullOrWhiteSpace(app) ? "Host" : app;
    }

    private static SharedCmsRegistry ReadRegistry(string path)
    {
        if (!File.Exists(path))
            return new SharedCmsRegistry();

        try
        {
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<SharedCmsRegistry>(json, JsonOptions)
                   ?? new SharedCmsRegistry();
        }
        catch (JsonException)
        {
            return new SharedCmsRegistry();
        }
    }

    private sealed class SharedCmsRegistry
    {
        public Dictionary<string, HostEntry> Hosts { get; set; } =
            new(StringComparer.OrdinalIgnoreCase);
    }

    private sealed class HostEntry
    {
        public string Fingerprint { get; set; } = "";
        public DateTimeOffset UpdatedAtUtc { get; set; }
    }
}
