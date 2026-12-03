using codeislife.Zest.Core.Media;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;

namespace codeislife.Zest.Infrastructure.Media;

/// <summary>ImageSharp tabanlı resize pipeline — thumb/medium WebP varyantları.</summary>
public sealed class ImageSharpMediaTransformPipeline : IMediaTransformPipeline
{
    private static readonly WebpEncoder Webp = new()
    {
        Quality = 80,
        FileFormat = WebpFileFormatType.Lossy
    };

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
            await clone.SaveAsync(buffer, Webp, cancellationToken).ConfigureAwait(false);
            buffer.Position = 0;

            results.Add(new MediaTransformResult
            {
                Variant = name,
                ContentType = MediaVariants.DeliveryContentType,
                FileExtension = MediaVariants.DeliveryExtension,
                SizeBytes = buffer.Length,
                Content = buffer
            });
        }

        return results;
    }
}
