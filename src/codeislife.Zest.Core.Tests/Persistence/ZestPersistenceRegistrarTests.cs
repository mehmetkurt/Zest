using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Infrastructure.Persistence;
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

    [Theory]
    [InlineData("PostgreSql")]
    [InlineData("MongoDb")]
    public void AddZestPersistence_unsupported_providers_fail_fast(string providerName)
    {
        var config = BuildConfig(
            ("Zest:Persistence:Provider", providerName),
            ("ConnectionStrings:Zest", "Host=localhost;Database=zest;Username=zest;Password=zest"));

        var services = new ServiceCollection();
        var ex = Assert.Throws<NotSupportedException>(() => services.AddZestPersistence(config));
        Assert.Contains(providerName, ex.Message, StringComparison.OrdinalIgnoreCase);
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
