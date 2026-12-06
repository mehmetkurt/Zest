using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Infrastructure.Persistence.Mongo;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MongoDB.Bson;
using MongoDB.Driver;

namespace codeislife.Zest.Infrastructure.Persistence;

/// <inheritdoc cref="IZestCmsConnectivity" />
public sealed class ZestCmsConnectivity(
    IServiceProvider services,
    IOptions<ZestPersistenceOptions> persistenceOptions,
    IOptions<codeislife.Zest.Core.ControlPlane.ZestReadinessOptions> readinessOptions,
    ILogger<ZestCmsConnectivity> logger) : IZestCmsConnectivity
{
    public async Task<ZestCmsPingResult> PingAsync(CancellationToken cancellationToken = default)
    {
        var provider = persistenceOptions.Value.Provider;
        var timeoutMs = Math.Clamp(readinessOptions.Value.DbPingTimeoutMs, 250, 30_000);
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        cts.CancelAfter(timeoutMs);

        try
        {
            return provider switch
            {
                ZestPersistenceProvider.MongoDb => await PingMongoAsync(cts.Token).ConfigureAwait(false),
                _ => await PingEfAsync(provider, cts.Token).ConfigureAwait(false)
            };
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning("CMS DB ping zaman aşımı ({TimeoutMs}ms, Provider={Provider})", timeoutMs, provider);
            return new ZestCmsPingResult(false, provider.ToString(), $"DB ping timeout ({timeoutMs}ms).");
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "CMS DB ping başarısız (Provider={Provider})", provider);
            return new ZestCmsPingResult(false, provider.ToString(), "DB ping failed.");
        }
    }

    private async Task<ZestCmsPingResult> PingEfAsync(
        ZestPersistenceProvider provider,
        CancellationToken cancellationToken)
    {
        var factory = services.GetService<IDbContextFactory<ZestDbContext>>();
        if (factory is null)
            return new ZestCmsPingResult(false, provider.ToString(), "EF DbContextFactory yok.");

        await using var db = await factory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
        var ok = await db.Database.CanConnectAsync(cancellationToken).ConfigureAwait(false);
        return ok
            ? new ZestCmsPingResult(true, provider.ToString(), "DB ping OK.")
            : new ZestCmsPingResult(false, provider.ToString(), "DB CanConnect=false.");
    }

    private async Task<ZestCmsPingResult> PingMongoAsync(CancellationToken cancellationToken)
    {
        var mongo = services.GetService<ZestMongoContext>();
        if (mongo is null)
            return new ZestCmsPingResult(false, "MongoDb", "ZestMongoContext yok.");

        await mongo.Database.RunCommandAsync<BsonDocument>(
                new BsonDocument("ping", 1),
                cancellationToken: cancellationToken)
            .ConfigureAwait(false);
        return new ZestCmsPingResult(true, "MongoDb", "DB ping OK.");
    }
}
