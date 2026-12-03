namespace codeislife.Zest.Core.Settings;

/// <summary>
/// Organization / LocalBusiness alanları — <c>chrome.organization</c>; JSON-LD kaynağı.
/// </summary>
public sealed class ZestOrganizationSettings
{
    public string? Name { get; init; }
    public string? Description { get; init; }
    public string? Telephone { get; init; }
    public string? Email { get; init; }
    public string? LogoUrl { get; init; }
    public ZestPostalAddressSettings? Address { get; init; }
    public IReadOnlyList<string> SameAs { get; init; } = Array.Empty<string>();
}

/// <summary>PostalAddress — LocalBusiness adresi.</summary>
public sealed class ZestPostalAddressSettings
{
    public string? StreetAddress { get; init; }
    public string? AddressLocality { get; init; }
    public string? AddressRegion { get; init; }
    public string? PostalCode { get; init; }
    public string? AddressCountry { get; init; }
}
