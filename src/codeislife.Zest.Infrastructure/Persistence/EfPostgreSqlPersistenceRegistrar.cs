using codeislife.Zest.Core.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Infrastructure.Persistence;

/// <summary>
/// EF Core + PostgreSQL — relational first-class.
/// Migrations: <c>Persistence/Migrations/PostgreSql</c> (Sqlite set filtered out).
/// </summary>
public sealed class EfPostgreSqlPersistenceRegistrar : IZestPersistenceRegistrar
{
    public ZestPersistenceProvider Provider => ZestPersistenceProvider.PostgreSql;

    public void Register(IServiceCollection services, ZestPersistenceRegistrationContext context)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(context);

        var cs = context.ConnectionString;
        services.AddDbContextFactory<ZestDbContext>(options => options.UseZestNpgsql(cs));
        ZestPersistenceStoreRegistration.AddEfCmsStores(services);
    }
}
