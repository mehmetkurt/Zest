namespace codeislife.Zest.Core.Canvas;

/// <summary>Doğrulanmış imzalı preview token içeriği.</summary>
public sealed record PreviewTokenPayload(string PageId, DateTimeOffset ExpiresAtUtc);
