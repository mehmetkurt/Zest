using codeislife.Zest.Core.Media;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;

namespace codeislife.Zest.Infrastructure.Media;

/// <summary>ImageSharp tabanlı resize pipeline — thumb/medium JPEG varyantları.</summary>
public sealed class ImageSharpMediaTransformPipeline : IMediaTransformPipeline
{
    private static readonly JpegEncoder Jpeg = new() { Quality = 82 };

    public bool Supports(string contentType) =>
        !string.IsNullOrWhiteSpace(contentType)
        && contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase)
        && !contentType.Contains("svg", StringComparison.OrdinalIgnoreCase);

    public async Task<IReadOnlyList<MediaTransformResult>> GenerateAsync(
        Stream source,
        string contentType,
        IReadOnlyList<MediaVariantSpec>? specs = null,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (!Supports(contentType))
            return [];

        var targets = specs is { Count: > 0 } ? specs : MediaVariants.DefaultImageSpecs;
        if (source.CanSeek)
            source.Position = 0;

        using var image = await Image.LoadAsync(source, cancellationToken).ConfigureAwait(false);
        var results = new List<MediaTransformResult>(targets.Count);

        foreach (var spec in targets)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var name = MediaVariants.Normalize(spec.Name);
            using var clone = image.Clone(ctx => ctx.Resize(new ResizeOptions
            {
                Size = new Size(spec.MaxWidth, spec.MaxHeight),
                Mode = ResizeMode.Max,
                Sampler = KnownResamplers.Lanczos3
            }));

            var buffer = new MemoryStream();
            await clone.SaveAsync(buffer, Jpeg, cancellationToken).ConfigureAwait(false);
            buffer.Position = 0;

            results.Add(new MediaTransformResult
            {
                Variant = name,
                ContentType = "image/jpeg",
                FileExtension = ".jpg",
                SizeBytes = buffer.Length,
                Content = buffer
            });
        }

        return results;
    }
}
