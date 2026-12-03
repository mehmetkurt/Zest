namespace codeislife.Zest.Core.Seo;

/// <summary>Public breadcrumb öğesi — HTML + JSON-LD <c>BreadcrumbList</c> ile hizalı.</summary>
public sealed class ZestBreadcrumbItem
{
    public required string Name { get; init; }

    /// <summary>Mutlak URL (son öğede opsiyonel ama tercih edilir).</summary>
    public string? Url { get; init; }
}
