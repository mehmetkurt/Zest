using codeislife.Zest.Core.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Infrastructure.Persistence;

/// <summary>
/// MongoDB document store iskelet — Phase 9 madde 6’da Domain interface impl.
/// Bugün kayıt denemesi fail-fast.
/// </summary>
public sealed class MongoPersistenceRegistrar : IZestPersistenceRegistrar
{
    public ZestPersistenceProvider Provider => ZestPersistenceProvider.MongoDb;

    public void Register(IServiceCollection services, ZestPersistenceRegistrationContext context)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(context);

        throw new NotSupportedException(
            "Zest persistence provider 'MongoDb' is not wired yet (Phase 9 item 6). " +
            "Use Provider=Sqlite for local/dev, or wait for the Mongo registrar.");
    }
}
