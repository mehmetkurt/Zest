using codeislife.Zest.Core.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Infrastructure.Persistence;

/// <summary>EF Core + SQLite — dev/opsiyonel yol (Phase 9: Postgres/Mongo first-class).</summary>
public sealed class EfSqlitePersistenceRegistrar : IZestPersistenceRegistrar
{
    public ZestPersistenceProvider Provider => ZestPersistenceProvider.Sqlite;

    public void Register(IServiceCollection services, ZestPersistenceRegistrationContext context)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(context);

        var cs = context.ConnectionString;
        services.AddDbContextFactory<ZestDbContext>(options => options.UseSqlite(cs));
        ZestPersistenceStoreRegistration.AddEfCmsStores(services);
    }
}
