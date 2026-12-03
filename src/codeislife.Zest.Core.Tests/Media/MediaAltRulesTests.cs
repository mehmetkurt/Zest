using codeislife.Zest.Core.Media;
using Xunit;

namespace codeislife.Zest.Core.Tests.Media;

public sealed class MediaAltRulesTests
{
    [Fact]
    public void Image_without_alt_emits_soft_warning()
    {
        Assert.True(MediaAltRules.IsAltMissing("image/webp", null));
        Assert.True(MediaAltRules.IsAltMissing("image/png", "  "));
        var warnings = MediaAltRules.CollectUploadWarnings("image/jpeg", "");
        Assert.Contains(MediaAltRules.MissingAltWarningCode, warnings);
    }

    [Fact]
    public void Image_with_alt_and_non_image_skip_warning()
    {
        Assert.False(MediaAltRules.IsAltMissing("image/webp", "Atölye"));
        Assert.Empty(MediaAltRules.CollectUploadWarnings("image/webp", "Atölye"));
        Assert.Empty(MediaAltRules.CollectUploadWarnings("application/pdf", null));
    }

    [Fact]
    public void RequireAlt_hard_gate_throws_only_when_enabled()
    {
        MediaAltRules.EnsureAltOrThrow("image/png", null, requireAlt: false);
        MediaAltRules.EnsureAltOrThrow("application/pdf", null, requireAlt: true);
        MediaAltRules.EnsureAltOrThrow("image/png", "Atölye", requireAlt: true);

        var ex = Assert.Throws<MediaAltRequiredException>(
            () => MediaAltRules.EnsureAltOrThrow("image/webp", "  ", requireAlt: true));
        Assert.Contains("RequireAlt", ex.Message, StringComparison.Ordinal);
        Assert.Equal(MediaAltRules.MissingAltRequiredMessage, ex.Message);
    }

    [Fact]
    public void Document_exposes_medium_url_and_alt_missing()
    {
        var missing = new MediaAssetDocument
        {
            Id = Guid.NewGuid(),
            FileName = "a.png",
            ContentType = "image/png",
            SizeBytes = 1,
            BlobPath = "media/x",
            AltText = null,
            CreatedAtUtc = DateTimeOffset.UtcNow,
            UpdatedAtUtc = DateTimeOffset.UtcNow,
            Variants =
            [
                new MediaVariantDocument
                {
                    Name = MediaVariants.Thumb,
                    ContentType = MediaVariants.DeliveryContentType,
                    SizeBytes = 1,
                    BlobPath = "t.webp",
                    ContentUrl = "/admin/api/media/x/content?variant=thumb"
                },
                new MediaVariantDocument
                {
                    Name = MediaVariants.Medium,
                    ContentType = MediaVariants.DeliveryContentType,
                    SizeBytes = 2,
                    BlobPath = "m.webp",
                    ContentUrl = "/admin/api/media/x/content?variant=medium"
                }
            ]
        };

        Assert.True(missing.AltMissing);
        Assert.Contains("variant=medium", missing.MediumUrl, StringComparison.Ordinal);
        Assert.Contains("variant=thumb", missing.ThumbUrl, StringComparison.Ordinal);
    }
}
