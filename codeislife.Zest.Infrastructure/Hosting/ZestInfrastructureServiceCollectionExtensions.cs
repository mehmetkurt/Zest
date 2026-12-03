using codeislife.Zest.Core.Media;
using codeislife.Zest.Core.Themes;
using codeislife.Zest.Core.Updates;
using codeislife.Zest.Infrastructure.Media;
using codeislife.Zest.Infrastructure.Themes;
using codeislife.Zest.Infrastructure.Updates;
using Microsoft.Extensions.DependencyInjection;

namespace codeislife.Zest.Infrastructure.Hosting;

public static class ZestInfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddZestInfrastructureStubs(this IServiceCollection services)
    {
        services.AddSingleton<IMigrationLedger, InMemoryMigrationLedger>();
        services.AddSingleton<IUpdatePreflight, PassThroughUpdatePreflight>();
        services.AddSingleton<IBackupService, NoOpBackupService>();
        services.AddSingleton<IBlobStorage, NullBlobStorage>();
        services.AddSingleton<IZestTheme, DefaultZestTheme>();
        return services;
    }
}
