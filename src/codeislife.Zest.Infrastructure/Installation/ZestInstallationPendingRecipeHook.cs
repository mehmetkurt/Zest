using codeislife.Zest.Core.Installation;
using codeislife.Zest.Core.Recipes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace codeislife.Zest.Infrastructure.Installation;

/// <summary>
/// Wizard <c>PendingRecipe</c> → <see cref="IZestRecipeExecutor"/> bir kez (Faz 6).
/// Başarıda marker <c>recipeApplied</c>; <c>PendingRecipe</c> temizlenir.
/// Preconfigured yolu <c>Zest:Recipes:ApplyOnStartup</c> (bilinçli liste; kör değil).
/// </summary>
public sealed class ZestInstallationPendingRecipeHook(
    IZestInstallationState state,
    IServiceProvider services,
    ILogger<ZestInstallationPendingRecipeHook> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var marker = await state.ReadAsync(cancellationToken).ConfigureAwait(false);
        if (marker is null)
            return;

        if (string.IsNullOrWhiteSpace(marker.PendingRecipe))
            return;

        if (!marker.IsCompleted)
        {
            logger.LogDebug(
                "Zest installation PendingRecipe bekliyor — marker henüz completed değil ({Path}).",
                state.ResolvedPath);
            return;
        }

        var pending = marker.PendingRecipe.Trim();
        if (!string.IsNullOrWhiteSpace(marker.RecipeApplied)
            && string.Equals(marker.RecipeApplied.Trim(), pending, StringComparison.OrdinalIgnoreCase))
        {
            marker.PendingRecipe = null;
            await state.WriteAsync(marker, cancellationToken).ConfigureAwait(false);
            logger.LogInformation(
                "Zest installation PendingRecipe zaten uygulanmış ({Recipe}); pending temizlendi.",
                pending);
            return;
        }

        var executor = services.GetService<IZestRecipeExecutor>();
        if (executor is null)
        {
            logger.LogWarning(
                "Zest installation PendingRecipe={Recipe} ama IZestRecipeExecutor kayıtlı değil — atlandı.",
                pending);
            return;
        }

        var result = await executor.ExecuteAsync(pending, cancellationToken).ConfigureAwait(false);
        if (!result.Succeeded)
        {
            logger.LogError(
                "Zest installation PendingRecipe başarısız: {Recipe} — {Errors} (pending korunur; sonraki boot yeniden dener).",
                pending,
                string.Join("; ", result.Errors));
            return;
        }

        marker.RecipeApplied = pending;
        marker.PendingRecipe = null;
        await state.WriteAsync(marker, cancellationToken).ConfigureAwait(false);
        logger.LogInformation(
            "Zest installation recipe uygulandı: {Recipe} → recipeApplied (theme={Theme}).",
            pending,
            result.ActiveThemeId);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
