using codeislife.Zest.Core.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace codeislife.Zest.Infrastructure.Auth.Identity;

/// <summary>Identity DB EnsureCreated + seed admin/editor (Mode=AspNetIdentity).</summary>
public sealed class ZestIdentityDbInitializer(
    IServiceScopeFactory scopeFactory,
    ILogger<ZestIdentityDbInitializer> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ZestIdentityDbContext>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<ZestIdentityUser>>();

        logger.LogInformation("Applying Identity EnsureCreated for ZestIdentityDbContext…");
        await db.Database.EnsureCreatedAsync(cancellationToken).ConfigureAwait(false);

        await EnsureSeedUserAsync(
                users,
                userName: "admin",
                displayName: "Yönetici",
                password: "Admin123!",
                permissions: ZestPermissions.AdminDefaults,
                cancellationToken)
            .ConfigureAwait(false);

        await EnsureSeedUserAsync(
                users,
                userName: "editor",
                displayName: "Editör",
                password: "Editor123!",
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
