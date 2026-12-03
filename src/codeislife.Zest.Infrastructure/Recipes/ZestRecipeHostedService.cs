using codeislife.Zest.Core.Recipes;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace codeislife.Zest.Infrastructure.Recipes;

/// <summary>
/// Yapılandırılmış recipe’leri startup’ta uygular — <c>Zest:Recipes:ApplyOnStartup</c> dolu değilse no-op.
/// Kör auto-apply yok.
/// </summary>
public sealed class ZestRecipeHostedService(
    IZestRecipeExecutor executor,
    IOptions<ZestRecipeOptions> options,
    ILogger<ZestRecipeHostedService> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var names = options.Value.ApplyOnStartup;
        if (names is null || names.Count == 0)
            return;

        foreach (var name in names.Where(n => !string.IsNullOrWhiteSpace(n)))
        {
            var result = await executor.ExecuteAsync(name.Trim(), cancellationToken).ConfigureAwait(false);
            if (result.Succeeded)
            {
                logger.LogInformation(
                    "Recipe uygulandı: {Recipe} → theme={Theme}",
                    result.RecipeName,
                    result.ActiveThemeId);
            }
            else
            {
                logger.LogError(
                    "Recipe başarısız: {Recipe} — {Errors}",
                    result.RecipeName,
                    string.Join("; ", result.Errors));
            }
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
