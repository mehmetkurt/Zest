namespace codeislife.Zest.Core.Admin.Help;

/// <summary>
/// Bir Admin sayfasının bağlamsal yardım belgesi.
/// <see cref="PageId"/> menü <c>NavKey</c> ile aynıdır (ör. <c>dashboard</c>, <c>settings-installation</c>).
/// </summary>
public sealed class ZestAdminHelpDocument
{
    /// <summary>Sayfa kimliği — <c>ViewData["Nav"]</c>.</summary>
    public required string PageId { get; init; }

    /// <summary>UI culture (ör. <c>tr-TR</c>, <c>en-US</c>).</summary>
    public required string Culture { get; init; }

    public required string Title { get; init; }

    /// <summary>Kısa özet — panel üstü.</summary>
    public string? Summary { get; init; }

    public IReadOnlyList<ZestAdminHelpSection> Sections { get; init; } = [];
}
