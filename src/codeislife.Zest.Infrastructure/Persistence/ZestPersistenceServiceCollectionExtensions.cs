using codeislife.Zest.Core.Updates;
using codeislife.Zest.Domain.Contents;
using codeislife.Zest.Domain.Forms;
using codeislife.Zest.Domain.Media;
using codeislife.Zest.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Infrastructure.Persistence;

public static class ZestPersistenceServiceCollectionExtensions
{
    public const string DefaultConnectionName = "Zest";
    public const string DefaultSqliteConnection = "Data Source=zest.db";

    /// <summary>
    /// EF Core + SQLite kalıcılık: Pages/Media/Forms + MigrationLedger.
    /// Feature in-memory kayıtlarının üzerine yazar (host’ta Features’tan önce çağır).
    /// </summary>
    public static IServiceCollection AddZestPersistence(
        this IServiceCollection services,
        IConfiguration? configuration = null,
        string? connectionString = null)
    {
        var cs = connectionString
                 ?? configuration?.GetConnectionString(DefaultConnectionName)
                 ?? DefaultSqliteConnection;

        services.AddDbContextFactory<ZestDbContext>(options => options.UseSqlite(cs));

        services.AddSingleton<IDynamicPageRepository, EfDynamicPageRepository>();
        services.AddSingleton<IMediaAssetRepository, EfMediaAssetRepository>();
        services.AddSingleton<IFormDefinitionRepository, EfFormDefinitionRepository>();
        services.AddSingleton<IFormSubmissionRepository, EfFormSubmissionRepository>();
        services.AddSingleton<IMigrationLedger, EfMigrationLedger>();
        services.AddHostedService<ZestDbInitializer>();

        return services;
    }
}
