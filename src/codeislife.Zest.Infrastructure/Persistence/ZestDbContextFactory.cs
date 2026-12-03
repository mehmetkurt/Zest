using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace codeislife.Zest.Infrastructure.Persistence;

/// <summary>Design-time factory — <c>dotnet ef migrations add</c>.</summary>
public sealed class ZestDbContextFactory : IDesignTimeDbContextFactory<ZestDbContext>
{
    public ZestDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ZestDbContext>()
            .UseSqlite(ZestPersistenceServiceCollectionExtensions.DefaultSqliteConnection)
            .Options;
        return new ZestDbContext(options);
    }
}
