using codeislife.Zest.Core.Canvas;
using codeislife.Zest.Core.Studio;
using Xunit;

namespace codeislife.Zest.Core.Tests.Studio;

public sealed class HmacPublicEditorSessionServiceTests
{
    private static HmacPublicEditorSessionService Create()
        => new(new PreviewTokenOptions
        {
            SigningKey = "zest-test-public-editor-key",
            LifetimeMinutes = 30
        });

    [Fact]
    public void Issue_and_validate_roundtrip()
    {
        var svc = Create();
        var now = DateTimeOffset.Parse("2026-12-06T12:00:00Z");
        var token = svc.Issue(utcNow: now);
        Assert.True(svc.TryValidate(token, out var payload, now.AddMinutes(1)));
        Assert.NotNull(payload);
        Assert.Equal(IPublicEditorSessionService.SessionScope, payload!.Scope);
    }

    [Fact]
    public void Rejects_tampered_and_expired()
    {
        var svc = Create();
        var now = DateTimeOffset.Parse("2026-12-06T12:00:00Z");
        var token = svc.Issue(utcNow: now);
        Assert.False(svc.TryValidate(token + "x", out _, now.AddMinutes(1)));
        Assert.False(svc.TryValidate(token, out _, now.AddHours(20)));
    }
}
