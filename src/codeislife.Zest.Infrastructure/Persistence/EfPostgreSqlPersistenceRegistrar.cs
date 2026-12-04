using codeislife.Zest.Core.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Infrastructure.Persistence;

/// <summary>
/// EF Core + PostgreSQL iskelet — Phase 9 madde 3’te <c>UseNpgsql</c> + migrations.
/// Bugün kayıt denemesi fail-fast.
/// </summary>
public sealed class EfPostgreSqlPersistenceRegistrar : IZestPersistenceRegistrar
{
    public ZestPersistenceProvider Provider => ZestPersistenceProvider.PostgreSql;

    public void Register(IServiceCollection services, ZestPersistenceRegistrationContext context)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(context);

        throw new NotSupportedException(
            "Zest persistence provider 'PostgreSql' is not wired yet (Phase 9 item 3). " +
            "Use Provider=Sqlite for local/dev, or wait for the Npgsql registrar.");
    }
}
