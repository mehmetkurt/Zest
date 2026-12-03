namespace codeislife.Zest.Core.Auth;

/// <summary>Zest kimlik claim türleri.</summary>
public static class ZestClaimTypes
{
    /// <summary>Capability claim — değer <see cref="ZestPermissions"/> string'i.</summary>
    public const string Permission = "zest_permission";

    /// <summary>Görünen ad (UI).</summary>
    public const string DisplayName = "zest_display_name";
}
