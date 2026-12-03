using codeislife.Zest.Core.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace codeislife.Zest.Infrastructure.Auth.Identity;

/// <summary>
/// Identity DB bootstrap (EnsureCreated veya Migrate) + seed admin/editor.
/// Seed şifre hijyeni: varsayılan Admin123!/Editor123! non-Dev’de uyarı.
/// </summary>
public sealed class ZestIdentityDbInitializer(
    IServiceScopeFactory scopeFactory,
    ZestAspNetIdentityOptions identityOptions,
    IHostEnvironment environment,
    ILogger<ZestIdentityDbInitializer> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ZestIdentityDbContext>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ZestIdentityUser>>();

        if (identityOptions.UseMigrations)
        {
            logger.LogInformation("Applying Identity Database.Migrate for ZestIdentityDbContext…");
            await db.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
        }
        else
        {
            logger.LogInformation("Applying Identity EnsureCreated for ZestIdentityDbContext…");
            await db.Database.EnsureCreatedAsync(cancellationToken).ConfigureAwait(false);
            if (!environment.IsDevelopment())
            {
                logger.LogWarning(
                    "Zest:Auth:AspNetIdentity:UseMigrations=false — EnsureCreated şema evrimi için uygun değil. " +
                    "Prod’da migration ekleyip UseMigrations=true yapın.");
            }
        }

        if (!environment.IsDevelopment() && identityOptions.UsesDefaultSeedPasswords())
        {
            logger.LogWarning(
                "Identity seed şifreleri hâlâ geliştirme varsayılanı (Admin123! / Editor123!). " +
                "Zest:Auth:AspNetIdentity:SeedAdminPassword / SeedEditorPassword ayarlayın; " +
                "ilk girişten sonra değiştirin.");
        }

        await EnsureSeedUserAsync(
                users,
                userName: "admin",
                displayName: "Yönetici",
                password: identityOptions.ResolveSeedAdminPassword(),
                permissions: ZestPermissions.AdminDefaults,
                cancellationToken)
            .ConfigureAwait(false);

        await EnsureSeedUserAsync(
                users,
                userName: "editor",
                displayName: "Editör",
                password: identityOptions.ResolveSeedEditorPassword(),
                permissions: ZestPermissions.EditorDefaults,
                cancellationToken)
            .ConfigureAwait(false);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private static async Task EnsureSeedUserAsync(
        UserManager<ZestIdentityUser> users,
        string userName,
        string displayName,
        string password,
        IReadOnlyList<string> permissions,
        CancellationToken cancellationToken)
    {
        var existing = await users.FindByNameAsync(userName).ConfigureAwait(false);
        if (existing is not null)
            return;

        var entity = new ZestIdentityUser
        {
            UserName = userName,
            Email = $"{userName}@zest.local",
            EmailConfirmed = true,
            DisplayName = displayName
        };

        var create = await users.CreateAsync(entity, password).ConfigureAwait(false);
        if (!create.Succeeded)
            throw new InvalidOperationException(
                $"Identity seed başarısız ({userName}): {string.Join("; ", create.Errors.Select(e => e.Description))}");

        await users.AddClaimAsync(
                entity,
                new System.Security.Claims.Claim(ZestClaimTypes.DisplayName, displayName))
            .ConfigureAwait(false);

        foreach (var permission in permissions)
        {
            await users.AddClaimAsync(
                    entity,
                    new System.Security.Claims.Claim(ZestClaimTypes.Permission, permission))
                .ConfigureAwait(false);
        }

        _ = cancellationToken;
    }
}
