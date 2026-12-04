using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Infrastructure.Persistence;
using codeislife.Zest.Infrastructure.Persistence.Mongo;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace codeislife.Zest.Core.Tests.Persistence;

/// <summary>
/// Phase 9 madde 8 — provider switch smoke + Admin/Public shared connection-string politikası.
/// </summary>
public sealed class DualProviderSmokeTests
{
    [Theory]
    [InlineData(ZestPersistenceProvider.Sqlite, typeof(EfSqlitePersistenceRegistrar))]
    [InlineData(ZestPersistenceProvider.PostgreSql, typeof(EfPostgreSqlPersistenceRegistrar))]
    [InlineData(ZestPersistenceProvider.MongoDb, typeof(MongoPersistenceRegistrar))]
    public void ResolveRegistrar_covers_all_first_class_providers(
        ZestPersistenceProvider provider,
        Type expectedRegistrar)
    {
        var registrar = ZestPersistenceServiceCollectionExtensions.ResolveRegistrar(provider);
        Assert.IsType(expectedRegistrar, registrar);
        Assert.Equal(provider, registrar.Provider);
    }

    [Fact]
    public void AddZestPersistence_sqlite_and_mongo_register_distinct_store_kinds()
    {
        var sqlite = BuildProvider(
            ("Zest:Persistence:Provider", "Sqlite"),
            ("ConnectionStrings:Zest", "Data Source=:memory:"));
        using (sqlite)
        {
            Assert.NotNull(sqlite.GetService<IDbContextFactory<ZestDbContext>>());
            Assert.Null(sqlite.GetService<ZestMongoContext>());
            Assert.NotNull(sqlite.GetService<IDynamicPageRepository>());
        }

        var mongo = BuildProvider(
            ("Zest:Persistence:Provider", "MongoDb"),
            ("ConnectionStrings:Zest", "mongodb://localhost:27017/zest_dual_di"));
        using (mongo)
        {
            Assert.Null(mongo.GetService<IDbContextFactory<ZestDbContext>>());
            Assert.NotNull(mongo.GetService<ZestMongoContext>());
            Assert.NotNull(mongo.GetService<IDynamicPageRepository>());
        }
    }

    [Fact]
    public void Shared_connection_string_policy_admin_and_public_use_same_name()
    {
        // Politikası: Admin + Public aynı ConnectionStrings:Zest adını ve Provider’ı paylaşır.
        // SQLite: ../../zest.shared.db; Postgres/Mongo: aynı sunucu/DB (ayrı Identity CS hariç).
        Assert.Equal("Zest", ZestPersistenceServiceCollectionExtensions.DefaultConnectionName);
        Assert.Equal("Zest", new ZestPersistenceOptions().ConnectionStringName);

        var admin = LoadHostJson("Web.Admin");
        var pub = LoadHostJson("Web.Public");

        Assert.Equal(
            admin["Zest:Persistence:ConnectionStringName"] ?? "Zest",
            pub["Zest:Persistence:ConnectionStringName"] ?? "Zest");
        Assert.Equal(admin["Zest:Persistence:Provider"], pub["Zest:Persistence:Provider"]);
        Assert.False(string.IsNullOrWhiteSpace(admin["ConnectionStrings:Zest"]));
        Assert.Equal(admin["ConnectionStrings:Zest"], pub["ConnectionStrings:Zest"]);
        Assert.Contains("zest.shared.db", admin["ConnectionStrings:Zest"]!, StringComparison.OrdinalIgnoreCase);

        // Installation — dual-host Mode/DataDir/StatePath/Overlay hizası (D6 shared data).
        Assert.Equal(admin["Zest:Installation:Mode"], pub["Zest:Installation:Mode"]);
        Assert.Equal(admin["Zest:Installation:DataDir"], pub["Zest:Installation:DataDir"]);
        Assert.Equal(admin["Zest:Installation:StatePath"], pub["Zest:Installation:StatePath"]);
        Assert.Equal(admin["Zest:Installation:OverlayFileName"], pub["Zest:Installation:OverlayFileName"]);
        Assert.False(string.IsNullOrWhiteSpace(admin["Zest:Installation:Mode"]));
        Assert.Contains("zest-data", admin["Zest:Installation:DataDir"]!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Unknown_provider_enum_fail_fast()
    {
        var ex = Assert.Throws<NotSupportedException>(
            () => ZestPersistenceServiceCollectionExtensions.ResolveRegistrar((ZestPersistenceProvider)999));
        Assert.Contains("Unknown Zest persistence provider", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    private static ServiceProvider BuildProvider(params (string Key, string Value)[] pairs)
    {
        var dict = pairs.ToDictionary(p => p.Key, p => (string?)p.Value, StringComparer.OrdinalIgnoreCase);
        var config = new ConfigurationBuilder().AddInMemoryCollection(dict).Build();
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddZestPersistence(config);
        return services.BuildServiceProvider();
    }

    private static IConfiguration LoadHostJson(string hostFolder)
    {
        var path = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..", "..",
            $"codeislife.Zest.{hostFolder}",
            "appsettings.json"));
        Assert.True(File.Exists(path), $"Missing host appsettings: {path}");
        return new ConfigurationBuilder().AddJsonFile(path).Build();
    }
}
