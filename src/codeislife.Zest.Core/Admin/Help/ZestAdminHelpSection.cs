namespace codeislife.Zest.Core.Admin.Help;

/// <summary>Yardım belgesi bölümü — başlık + markdown-lite gövde.</summary>
public sealed class ZestAdminHelpSection
{
    public required string Title { get; init; }

    /// <summary>Basit markdown: paragraflar, <c>-</c> listeler, <c>**</c> kalın, satır içi <c>`kod`</c>.</summary>
    public required string BodyMarkdown { get; init; }
}
