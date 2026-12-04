using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace codeislife.Zest.Infrastructure.Persistence;

/// <summary>Provider-aware <see cref="ZestDbContext"/> options — migration set filter.</summary>
public static class ZestDbContextOptionsExtensions
{
    /// <summary>SQLite + Sqlite migration history (excludes <c>Migrations.PostgreSql</c>).</summary>
    public static DbContextOptionsBuilder UseZestSqlite(
        this DbContextOptionsBuilder options,
        string connectionString)
    {
        ArgumentNullException.ThrowIfNull(options);
        options.UseSqlite(connectionString);
        options.ReplaceService<IMigrationsAssembly, ZestSqliteMigrationsAssembly>();
        return options;
    }

    /// <summary>
    /// SQLite via shared <see cref="DbConnection"/> (in-memory keep-alive tests) + Sqlite migration filter.
    /// </summary>
    public static DbContextOptionsBuilder UseZestSqlite(
        this DbContextOptionsBuilder options,
        DbConnection connection)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(connection);
        options.UseSqlite(connection);
        options.ReplaceService<IMigrationsAssembly, ZestSqliteMigrationsAssembly>();
        return options;
    }

    /// <summary>PostgreSQL + Postgres migration history (excludes Sqlite set).</summary>
    public static DbContextOptionsBuilder UseZestNpgsql(
        this DbContextOptionsBuilder options,
        string connectionString)
    {
        ArgumentNullException.ThrowIfNull(options);
        options.UseNpgsql(connectionString);
        options.ReplaceService<IMigrationsAssembly, ZestPostgreSqlMigrationsAssembly>();
        return options;
    }
}
