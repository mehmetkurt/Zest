using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace codeislife.Zest.Infrastructure.Auth.Identity;

/// <summary>
/// Identity EF store — CMS <c>ZestDbContext</c>’ten ayrı bağlantı (Sqlite veya PostgreSQL).
/// Yarı-kimlik yok; Mongo Identity OUT.
/// </summary>
public sealed class ZestIdentityDbContext(DbContextOptions<ZestIdentityDbContext> options)
    : IdentityDbContext<ZestIdentityUser>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<ZestIdentityUser>(entity =>
        {
            entity.Property(x => x.DisplayName).HasMaxLength(256).IsRequired();
        });
    }
}
