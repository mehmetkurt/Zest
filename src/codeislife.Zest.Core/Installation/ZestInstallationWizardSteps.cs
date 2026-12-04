namespace codeislife.Zest.Core.Installation;

/// <summary>
/// First-run wizard adım numaraları (<c>/admin/setup</c> — Faz 5).
/// </summary>
public static class ZestInstallationWizardSteps
{
    public const int Provider = 1;
    public const int Connection = 2;
    public const int Auth = 3;
    public const int AdminPassword = 4;
    public const int Recipe = 5;

    public const int First = Provider;
    public const int Last = Recipe;

    /// <summary>AspNetIdentity değilse admin şifre adımı atlanır.</summary>
    public static int Next(int current, string? authMode)
    {
        var step = current < First ? First : current;
        if (step >= Last)
            return Last;

        var next = step + 1;
        if (next == AdminPassword && !IsAspNetIdentity(authMode))
            return Recipe;

        return next;
    }

    /// <summary>AspNetIdentity değilse admin şifre adımı atlanır.</summary>
    public static int Previous(int current, string? authMode)
    {
        var step = current > Last ? Last : current;
        if (step <= First)
            return First;

        var prev = step - 1;
        if (prev == AdminPassword && !IsAspNetIdentity(authMode))
            return Auth;

        return prev;
    }

    public static bool IsAspNetIdentity(string? authMode) =>
        string.Equals(authMode?.Trim(), "AspNetIdentity", StringComparison.OrdinalIgnoreCase);
}
