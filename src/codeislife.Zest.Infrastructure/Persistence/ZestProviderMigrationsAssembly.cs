using System.Reflection;
using codeislife.Zest.Core.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Internal;

namespace codeislife.Zest.Infrastructure.Persistence;

/// <summary>
/// Provider-filtered EF migrations — Sqlite history in <c>Persistence.Migrations</c>,
/// Postgres set in <c>Persistence.Migrations.PostgreSql</c> (same assembly, no crosstalk).
/// </summary>
#pragma warning disable EF1001 // MigrationsAssembly is internal; dual-provider filter needs override.
internal abstract class ZestProviderMigrationsAssembly : MigrationsAssembly
{
    private readonly ZestPersistenceProvider _provider;
    private IReadOnlyDictionary<string, TypeInfo>? _migrations;
    private ModelSnapshot? _modelSnapshot;
    private bool _snapshotResolved;

    protected ZestProviderMigrationsAssembly(
        ICurrentDbContext currentContext,
        IDbContextOptions options,
        IMigrationsIdGenerator idGenerator,
        IDiagnosticsLogger<DbLoggerCategory.Migrations> logger,
        ZestPersistenceProvider provider)
        : base(currentContext, options, idGenerator, logger)
    {
        _provider = provider;
    }

    public override IReadOnlyDictionary<string, TypeInfo> Migrations =>
        _migrations ??= FilterMigrations(base.Migrations);

    public override ModelSnapshot? ModelSnapshot
    {
        get
        {
            if (_snapshotResolved)
                return _modelSnapshot;

            _snapshotResolved = true;
            _modelSnapshot = ResolveSnapshot(base.ModelSnapshot);
            return _modelSnapshot;
        }
    }

    private IReadOnlyDictionary<string, TypeInfo> FilterMigrations(
        IReadOnlyDictionary<string, TypeInfo> all)
    {
        var filtered = new Dictionary<string, TypeInfo>();
        foreach (var (id, type) in all)
        {
            if (IsMatch(type.Namespace))
                filtered[id] = type;
        }

        return filtered;
    }

    private ModelSnapshot? ResolveSnapshot(ModelSnapshot? fallback)
    {
        foreach (var type in Assembly.GetTypes())
        {
            if (!typeof(ModelSnapshot).IsAssignableFrom(type) || type.IsAbstract)
                continue;
            if (!IsMatch(type.Namespace))
                continue;

            return (ModelSnapshot)Activator.CreateInstance(type)!;
        }

        // Sqlite baseline snapshot lives in Persistence.Migrations (not *.PostgreSql).
        if (_provider == ZestPersistenceProvider.Sqlite)
            return fallback;

        return null;
    }

    private bool IsMatch(string? ns)
    {
        var isPostgresNs = ns is not null
            && ns.Contains(".Migrations.PostgreSql", StringComparison.Ordinal);

        return _provider == ZestPersistenceProvider.PostgreSql ? isPostgresNs : !isPostgresNs;
    }
}

internal sealed class ZestSqliteMigrationsAssembly : ZestProviderMigrationsAssembly
{
    public ZestSqliteMigrationsAssembly(
        ICurrentDbContext currentContext,
        IDbContextOptions options,
        IMigrationsIdGenerator idGenerator,
        IDiagnosticsLogger<DbLoggerCategory.Migrations> logger)
        : base(currentContext, options, idGenerator, logger, ZestPersistenceProvider.Sqlite)
    {
    }
}

internal sealed class ZestPostgreSqlMigrationsAssembly : ZestProviderMigrationsAssembly
{
    public ZestPostgreSqlMigrationsAssembly(
        ICurrentDbContext currentContext,
        IDbContextOptions options,
        IMigrationsIdGenerator idGenerator,
        IDiagnosticsLogger<DbLoggerCategory.Migrations> logger)
        : base(currentContext, options, idGenerator, logger, ZestPersistenceProvider.PostgreSql)
    {
    }
}
#pragma warning restore EF1001
