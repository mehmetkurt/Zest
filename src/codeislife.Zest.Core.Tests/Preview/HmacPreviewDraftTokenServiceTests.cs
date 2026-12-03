using codeislife.Zest.Core.Canvas;
using Xunit;

namespace codeislife.Zest.Core.Tests.Preview;

public sealed class HmacPreviewDraftTokenServiceTests
{
    private static HmacPreviewDraftTokenService Create(
        string key = "unit-test-signing-key",
        int lifetimeMinutes = 30)
        => new(new PreviewTokenOptions
        {
            SigningKey = key,
            LifetimeMinutes = lifetimeMinutes
        });

    [Fact]
    public void Development_signing_key_flag_detects_default()
    {
        Assert.True(new PreviewTokenOptions().IsUsingDevelopmentSigningKey);
        Assert.True(new PreviewTokenOptions { SigningKey = "  " }.IsUsingDevelopmentSigningKey);
        Assert.True(new PreviewTokenOptions
        {
            SigningKey = PreviewTokenOptions.DevelopmentSigningKey
        }.IsUsingDevelopmentSigningKey);
        Assert.False(new PreviewTokenOptions { SigningKey = "prod-secret" }.IsUsingDevelopmentSigningKey);
    }

    [Fact]
    public void Issue_Then_Validate_ReturnsMatchingPageAndExpiry()
    {
        var svc = Create();
        var now = DateTimeOffset.Parse("2026-12-03T17:00:00Z");

        var token = svc.Issue("page-demo", now);

        Assert.StartsWith("v1.", token, StringComparison.Ordinal);
        Assert.True(svc.TryValidate(token, out var payload, now));
        Assert.NotNull(payload);
        Assert.Equal("page-demo", payload!.PageId);
        Assert.Equal(now.AddMinutes(30), payload.ExpiresAtUtc);
    }

    [Fact]
    public void ValidateForPage_RejectsMismatchedPageId()
    {
        var svc = Create();
        var token = svc.Issue("page-a");

        Assert.Null(svc.ValidateForPage(token, "page-b"));
        Assert.NotNull(svc.ValidateForPage(token, "page-a"));
    }

    [Fact]
    public void TryValidate_RejectsExpiredToken()
    {
        var svc = Create(lifetimeMinutes: 5);
        var issuedAt = DateTimeOffset.Parse("2026-12-03T17:00:00Z");
        var token = svc.Issue("page-demo", issuedAt);

        Assert.False(svc.TryValidate(token, out _, issuedAt.AddMinutes(5).AddSeconds(1)));
        Assert.True(svc.TryValidate(token, out _, issuedAt.AddMinutes(4)));
    }

    [Fact]
    public void TryValidate_RejectsTamperedSignature()
    {
        var svc = Create();
        var token = svc.Issue("page-demo");
        var parts = token.Split('.');
        parts[3] = parts[3][..^2] + "xx";
        var tampered = string.Join('.', parts);

        Assert.False(svc.TryValidate(tampered, out _));
    }

    [Fact]
    public void TryValidate_RejectsTamperedPageId()
    {
        var svc = Create();
        var token = svc.Issue("page-demo");
        var parts = token.Split('.');
        // Replace page segment with another page id encoding.
        var other = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("other-page"))
            .TrimEnd('=').Replace('+', '-').Replace('/', '_');
        parts[1] = other;
        var tampered = string.Join('.', parts);

        Assert.False(svc.TryValidate(tampered, out _));
    }

    [Fact]
    public void TryValidate_RejectsWrongSigningKey()
    {
        var issuer = Create("key-a");
        var other = Create("key-b");
        var token = issuer.Issue("page-demo");

        Assert.False(other.TryValidate(token, out _));
    }

    [Fact]
    public void TryValidate_RejectsLegacyStableHashAndGarbage()
    {
        var svc = Create();
        Assert.False(svc.TryValidate("a1b2c3d4e5f67890", out _));
        Assert.False(svc.TryValidate("", out _));
        Assert.False(svc.TryValidate("v1.only.three", out _));
        Assert.False(svc.TryValidate("v2.x.1.sig", out _));
    }

    [Fact]
    public void Issue_ProducesUniqueTokensOverTime()
    {
        var svc = Create(lifetimeMinutes: 10);
        var t0 = DateTimeOffset.Parse("2026-12-03T17:00:00Z");
        var a = svc.Issue("same-page", t0);
        var b = svc.Issue("same-page", t0.AddSeconds(1));
        Assert.NotEqual(a, b);
    }
}
