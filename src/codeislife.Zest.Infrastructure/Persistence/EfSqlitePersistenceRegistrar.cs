using codeislife.Zest.Core.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace codeislife.Zest.Infrastructure.Persistence;

/// <summary>EF Core + SQLite — dev/opsiyonel yol (Postgres/Mongo first-class).</summary>
public sealed class EfSqlitePersistenceRegistrar : IZestPersistenceRegistrar
{
    public ZestPersistenceProvider Provider => ZestPersistenceProvider.Sqlite;

    public void Register(IServiceCollection services, ZestPersistenceRegistrationContext context)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(context);

        var configured = ZestSqliteConnectionString.CoerceSharedDefault(context.ConnectionString);
        services.AddDbContextFactory<ZestDbContext>((sp, options) =>
        {
            var env = sp.GetService<IHostEnvironment>();
            var cs = env is null
                ? configured
                : ZestSqliteConnectionString.ResolveForHost(configured, env.ContentRootPath);
            options.UseZestSqlite(cs);
        });
        ZestPersistenceStoreRegistration.AddEfCmsStores(services);
    }
}
