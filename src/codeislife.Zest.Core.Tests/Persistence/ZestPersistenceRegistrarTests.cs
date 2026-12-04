using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Persistence;

public sealed class ZestPersistenceRegistrarTests
{
    [Fact]
    public void ResolveRegistrar_maps_known_providers()
    {
        Assert.IsType<EfSqlitePersistenceRegistrar>(
            ZestPersistenceServiceCollectionExtensions.ResolveRegistrar(ZestPersistenceProvider.Sqlite));
        Assert.IsType<EfPostgreSqlPersistenceRegistrar>(
            ZestPersistenceServiceCollectionExtensions.ResolveRegistrar(ZestPersistenceProvider.PostgreSql));
        Assert.IsType<MongoPersistenceRegistrar>(
            ZestPersistenceServiceCollectionExtensions.ResolveRegistrar(ZestPersistenceProvider.MongoDb));
    }

    [Fact]
    public void AddZestPersistence_defaults_to_sqlite_and_registers_ef_stores()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestPersistence(configuration: null, connectionString: "Data Source=:memory:");

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<ZestPersistenceOptions>();
        Assert.Equal(ZestPersistenceProvider.Sqlite, options.Provider);
        Assert.NotNull(provider.GetService<IDynamicPageRepository>());
    }

    [Fact]
    public void AddZestPersistence_reads_provider_from_configuration()
    {
        var config = BuildConfig(("Zest:Persistence:Provider", "Sqlite"));
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestPersistence(config, connectionString: "Data Source=:memory:");

        using var provider = services.BuildServiceProvider();
        Assert.Equal(ZestPersistenceProvider.Sqlite, provider.GetRequiredService<ZestPersistenceOptions>().Provider);
    }

    [Fact]
    public void AddZestPersistence_postgresql_registers_ef_stores_and_npgsql()
    {
        var config = BuildConfig(
            ("Zest:Persistence:Provider", "PostgreSql"),
            ("ConnectionStrings:Zest", "Host=127.0.0.1;Database=zest;Username=zest;Password=zest"));

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestPersistence(config);

        using var provider = services.BuildServiceProvider();
        Assert.Equal(
            ZestPersistenceProvider.PostgreSql,
            provider.GetRequiredService<ZestPersistenceOptions>().Provider);
        Assert.NotNull(provider.GetService<IDynamicPageRepository>());

        var factory = provider.GetRequiredService<IDbContextFactory<ZestDbContext>>();
        using var db = factory.CreateDbContext();
        Assert.Equal("Npgsql.EntityFrameworkCore.PostgreSQL", db.Database.ProviderName);

        var migrations = db.GetService<IMigrationsAssembly>().Migrations;
        Assert.Contains(migrations.Keys, id => id.Contains("InitialPostgreSql", StringComparison.Ordinal));
        Assert.DoesNotContain(migrations.Keys, id => id.Contains("InitialCreate", StringComparison.Ordinal));
    }

    [Fact]
    public void AddZestPersistence_sqlite_excludes_postgresql_migrations()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestPersistence(configuration: null, connectionString: "Data Source=:memory:");

        using var provider = services.BuildServiceProvider();
        var factory = provider.GetRequiredService<IDbContextFactory<ZestDbContext>>();
        using var db = factory.CreateDbContext();

        var migrations = db.GetService<IMigrationsAssembly>().Migrations;
        Assert.Contains(migrations.Keys, id => id.Contains("InitialCreate", StringComparison.Ordinal));
        Assert.DoesNotContain(migrations.Keys, id => id.Contains("InitialPostgreSql", StringComparison.Ordinal));
    }

    [Fact]
    public void AddZestPersistence_mongodb_registers_document_stores_without_ef()
    {
        var config = BuildConfig(
            ("Zest:Persistence:Provider", "MongoDb"),
            ("ConnectionStrings:Zest", "mongodb://localhost:27017/zest_registrar_di"));

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestPersistence(config);

        using var provider = services.BuildServiceProvider();
        Assert.Equal(
            ZestPersistenceProvider.MongoDb,
            provider.GetRequiredService<ZestPersistenceOptions>().Provider);
        Assert.NotNull(provider.GetService<IDynamicPageRepository>());
        Assert.NotNull(provider.GetService<codeislife.Zest.Infrastructure.Persistence.Mongo.ZestMongoContext>());
        Assert.Null(provider.GetService<IDbContextFactory<ZestDbContext>>());
    }

    [Fact]
    public void AddZestPersistence_missing_connection_string_for_non_sqlite_fails()
    {
        var config = BuildConfig(("Zest:Persistence:Provider", "PostgreSql"));
        var services = new ServiceCollection();
        var ex = Assert.Throws<InvalidOperationException>(() => services.AddZestPersistence(config));
        Assert.Contains("connection string", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    private static IConfiguration BuildConfig(params (string Key, string Value)[] pairs)
    {
        var dict = pairs.ToDictionary(p => p.Key, p => p.Value, StringComparer.OrdinalIgnoreCase);
        return new ConfigurationBuilder().AddInMemoryCollection(dict!).Build();
    }
}
