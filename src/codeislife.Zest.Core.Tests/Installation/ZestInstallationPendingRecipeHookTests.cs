using codeislife.Zest.Core.Installation;
using codeislife.Zest.Core.Persistence;
using codeislife.Zest.Core.Recipes;
using codeislife.Zest.Infrastructure.Installation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace codeislife.Zest.Core.Tests.Installation;

public sealed class ZestInstallationPendingRecipeHookTests
{
    [Fact]
    public async Task Executes_pending_once_and_sets_recipeApplied()
    {
        using var dir = new TempDir();
        var state = new FileZestInstallationState(Path.Combine(dir.Path, "m.json"));
        await state.WriteAsync(new ZestInstallationMarker
        {
            Status = ZestInstallationStatuses.Completed,
            CompletedUtc = DateTimeOffset.UtcNow,
            PendingRecipe = "baseline",
            Source = ZestInstallationSource.Wizard
        });

        var fake = new FakeExecutor(succeed: true);
        var services = new ServiceCollection();
        services.AddSingleton<IZestRecipeExecutor>(fake);
        await using var provider = services.BuildServiceProvider();

        var hook = new ZestInstallationPendingRecipeHook(
            state,
            provider,
            NullLogger<ZestInstallationPendingRecipeHook>.Instance);
        await hook.StartAsync(CancellationToken.None);

        Assert.Equal(["baseline"], fake.Calls);
        var marker = await state.ReadAsync();
        Assert.Equal("baseline", marker!.RecipeApplied);
        Assert.Null(marker.PendingRecipe);
    }

    [Fact]
    public async Task Skips_when_not_completed()
    {
        using var dir = new TempDir();
        var state = new FileZestInstallationState(Path.Combine(dir.Path, "m.json"));
        await state.WriteAsync(new ZestInstallationMarker
        {
            Status = ZestInstallationStatuses.PendingRestart,
            PendingRecipe = "baseline"
        });

        var fake = new FakeExecutor(succeed: true);
        var services = new ServiceCollection();
        services.AddSingleton<IZestRecipeExecutor>(fake);
        await using var provider = services.BuildServiceProvider();

        var hook = new ZestInstallationPendingRecipeHook(
            state,
            provider,
            NullLogger<ZestInstallationPendingRecipeHook>.Instance);
        await hook.StartAsync(CancellationToken.None);

        Assert.Empty(fake.Calls);
        var marker = await state.ReadAsync();
        Assert.Equal("baseline", marker!.PendingRecipe);
        Assert.Null(marker.RecipeApplied);
    }

    [Fact]
    public async Task Keeps_pending_on_executor_failure()
    {
        using var dir = new TempDir();
        var state = new FileZestInstallationState(Path.Combine(dir.Path, "m.json"));
        await state.WriteAsync(new ZestInstallationMarker
        {
            Status = ZestInstallationStatuses.Completed,
            CompletedUtc = DateTimeOffset.UtcNow,
            PendingRecipe = "missing-recipe"
        });

        var fake = new FakeExecutor(succeed: false);
        var services = new ServiceCollection();
        services.AddSingleton<IZestRecipeExecutor>(fake);
        await using var provider = services.BuildServiceProvider();

        var hook = new ZestInstallationPendingRecipeHook(
            state,
            provider,
            NullLogger<ZestInstallationPendingRecipeHook>.Instance);
        await hook.StartAsync(CancellationToken.None);

        Assert.Equal(["missing-recipe"], fake.Calls);
        var marker = await state.ReadAsync();
        Assert.Equal("missing-recipe", marker!.PendingRecipe);
        Assert.Null(marker.RecipeApplied);
    }

    [Fact]
    public async Task Clears_pending_when_already_applied()
    {
        using var dir = new TempDir();
        var state = new FileZestInstallationState(Path.Combine(dir.Path, "m.json"));
        await state.WriteAsync(new ZestInstallationMarker
        {
            Status = ZestInstallationStatuses.Completed,
            CompletedUtc = DateTimeOffset.UtcNow,
            PendingRecipe = "baseline",
            RecipeApplied = "baseline"
        });

        var fake = new FakeExecutor(succeed: true);
        var services = new ServiceCollection();
        services.AddSingleton<IZestRecipeExecutor>(fake);
        await using var provider = services.BuildServiceProvider();

        var hook = new ZestInstallationPendingRecipeHook(
            state,
            provider,
            NullLogger<ZestInstallationPendingRecipeHook>.Instance);
        await hook.StartAsync(CancellationToken.None);

        Assert.Empty(fake.Calls);
        var marker = await state.ReadAsync();
        Assert.Null(marker!.PendingRecipe);
        Assert.Equal("baseline", marker.RecipeApplied);
    }

    [Fact]
    public async Task Restart_completer_then_hook_applies_recipe()
    {
        using var dir = new TempDir();
        var state = new FileZestInstallationState(Path.Combine(dir.Path, "m.json"));
        await state.WriteAsync(new ZestInstallationMarker
        {
            Status = ZestInstallationStatuses.PendingRestart,
            PendingRecipe = "baseline",
            Source = ZestInstallationSource.Wizard,
            PersistenceProvider = "Sqlite"
        });

        var fake = new FakeExecutor(succeed: true);
        var services = new ServiceCollection();
        services.AddSingleton<IZestInstallationState>(state);
        services.Configure<ZestPersistenceOptions>(o =>
        {
            o.Provider = ZestPersistenceProvider.Sqlite;
            o.ConnectionStringName = "Zest";
        });
        services.AddSingleton<IConfiguration>(
            new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:Zest"] = "Data Source=:memory:"
                })
                .Build());
        services.AddLogging();
        services.AddSingleton<IZestRecipeExecutor>(fake);
        services.AddSingleton<ZestInstallationRestartCompleter>();
        services.AddSingleton<ZestInstallationPendingRecipeHook>();

        await using var provider = services.BuildServiceProvider();
        await provider.GetRequiredService<ZestInstallationRestartCompleter>()
            .StartAsync(CancellationToken.None);
        await provider.GetRequiredService<ZestInstallationPendingRecipeHook>()
            .StartAsync(CancellationToken.None);

        Assert.Equal(["baseline"], fake.Calls);
        var marker = await state.ReadAsync();
        Assert.True(marker!.IsCompleted);
        Assert.Equal("baseline", marker.RecipeApplied);
        Assert.Null(marker.PendingRecipe);
    }

    private sealed class FakeExecutor(bool succeed) : IZestRecipeExecutor
    {
        public List<string> Calls { get; } = [];

        public Task<ZestRecipeExecutionResult> ExecuteAsync(
            string recipeName,
            CancellationToken cancellationToken = default)
        {
            Calls.Add(recipeName);
            return Task.FromResult(new ZestRecipeExecutionResult
            {
                RecipeName = recipeName,
                Succeeded = succeed,
                ActiveThemeId = succeed ? "Zest.Theme.Harbor" : null,
                Errors = succeed ? [] : [$"fail:{recipeName}"]
            });
        }
    }

    private sealed class TempDir : IDisposable
    {
        public string Path { get; } = System.IO.Path.Combine(
            System.IO.Path.GetTempPath(),
            "zest-recipe-hook-" + Guid.NewGuid().ToString("N"));

        public TempDir() => Directory.CreateDirectory(Path);

        public void Dispose()
        {
            try
            {
                if (Directory.Exists(Path))
                    Directory.Delete(Path, recursive: true);
            }
            catch
            {
                // best-effort
            }
        }
    }
}
