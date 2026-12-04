using codeislife.Zest.Core.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;

namespace codeislife.Zest.Infrastructure.Auth.Identity.Mongo;

/// <summary>Mongo adminUsers indexes + seed admin/editor (Path B).</summary>
public sealed class MongoZestAdminUserInitializer(
    IServiceScopeFactory scopeFactory,
    ZestAspNetIdentityOptions identityOptions,
    IHostEnvironment environment,
    ILogger<MongoZestAdminUserInitializer> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var mongo = scope.ServiceProvider.GetRequiredService<ZestMongoAdminUserContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<MongoAdminUserDocument>>();

        logger.LogInformation("Ensuring Mongo adminUsers indexes…");
        await mongo.EnsureIndexesAsync(cancellationToken).ConfigureAwait(false);

        if (!environment.IsDevelopment() && identityOptions.UsesDefaultSeedPasswords())
        {
            logger.LogWarning(
                "Mongo Identity seed şifreleri hâlâ geliştirme varsayılanı (Admin123! / Editor123!). " +
                "Zest:Auth:AspNetIdentity:SeedAdminPassword / SeedEditorPassword ayarlayın.");
        }

        await EnsureSeedAsync(
                mongo,
                hasher,
                userName: "admin",
                displayName: "Yönetici",
                password: identityOptions.ResolveSeedAdminPassword(),
                permissions: ZestPermissions.AdminDefaults,
                cancellationToken)
            .ConfigureAwait(false);

        await EnsureSeedAsync(
                mongo,
                hasher,
                userName: "editor",
                displayName: "Editör",
                password: identityOptions.ResolveSeedEditorPassword(),
                permissions: ZestPermissions.EditorDefaults,
                cancellationToken)
            .ConfigureAwait(false);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    private static async Task EnsureSeedAsync(
        ZestMongoAdminUserContext mongo,
        IPasswordHasher<MongoAdminUserDocument> hasher,
        string userName,
        string displayName,
        string password,
        IReadOnlyList<string> permissions,
        CancellationToken cancellationToken)
    {
        var key = userName.ToLowerInvariant();
        if (await mongo.Users.Find(x => x.UserNameLower == key).AnyAsync(cancellationToken).ConfigureAwait(false))
            return;

        var now = DateTimeOffset.UtcNow;
        var doc = new MongoAdminUserDocument
        {
            Id = Guid.NewGuid().ToString("N"),
            UserName = userName,
            UserNameLower = key,
            DisplayName = displayName,
            Permissions = permissions.ToList(),
            IsEnabled = true,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };
        doc.PasswordHash = hasher.HashPassword(doc, password);
        await mongo.Users.InsertOneAsync(doc, cancellationToken: cancellationToken).ConfigureAwait(false);
    }
}
