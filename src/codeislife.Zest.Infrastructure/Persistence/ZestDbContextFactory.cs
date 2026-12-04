using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace codeislife.Zest.Infrastructure.Persistence;

/// <summary>
/// Design-time factory — <c>dotnet ef migrations add</c>.
/// Postgres: <c>ZEST_EF_PROVIDER=PostgreSql</c> veya args <c>--postgres</c>.
/// </summary>
public sealed class ZestDbContextFactory : IDesignTimeDbContextFactory<ZestDbContext>
{
    public const string DefaultPostgreSqlConnection =
        "Host=127.0.0.1;Port=5432;Database=zest;Username=zest;Password=zest";

    public ZestDbContext CreateDbContext(string[] args)
    {
        var usePostgres = WantsPostgreSql(args);
        var optionsBuilder = new DbContextOptionsBuilder<ZestDbContext>();

        if (usePostgres)
        {
            var cs = Environment.GetEnvironmentVariable("ZEST_POSTGRES_CONNECTION")
                     ?? DefaultPostgreSqlConnection;
            optionsBuilder.UseZestNpgsql(cs);
        }
        else
        {
            optionsBuilder.UseZestSqlite(
                ZestPersistenceServiceCollectionExtensions.DefaultSqliteConnection);
        }

        return new ZestDbContext(optionsBuilder.Options);
    }

    private static bool WantsPostgreSql(string[] args)
    {
        if (args.Any(a => string.Equals(a, "--postgres", StringComparison.OrdinalIgnoreCase)))
            return true;

        var env = Environment.GetEnvironmentVariable("ZEST_EF_PROVIDER");
        return string.Equals(env, "PostgreSql", StringComparison.OrdinalIgnoreCase)
               || string.Equals(env, "Postgres", StringComparison.OrdinalIgnoreCase);
    }
}
