namespace codeislife.Zest.Core.ContentTypes;

/// <summary>ContentType registry okuma DTO’su (Admin API / UI).</summary>
public sealed class ContentTypeDocument
{
    public required Guid Id { get; init; }
    public required string Alias { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public bool UsesCanvas { get; init; }
    public bool IsSystem { get; init; }
    public required IReadOnlyList<ContentTypeFieldDocument> Fields { get; init; }
    public DateTimeOffset CreatedAtUtc { get; init; }
    public DateTimeOffset UpdatedAtUtc { get; init; }
}
