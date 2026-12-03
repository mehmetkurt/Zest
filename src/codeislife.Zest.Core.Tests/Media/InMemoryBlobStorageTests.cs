using codeislife.Zest.Infrastructure.Media;
using Xunit;

namespace codeislife.Zest.Core.Tests.Media;

public sealed class InMemoryBlobStorageTests
{
    [Fact]
    public async Task Write_read_exists_and_delete_roundtrip()
    {
        var storage = new InMemoryBlobStorage();
        var path = "media/demo/hello.txt";
        var payload = "zest-media"u8.ToArray();

        Assert.False(await storage.ExistsAsync(path));

        await using (var write = new MemoryStream(payload))
            await storage.WriteAsync(path, write);

        Assert.True(await storage.ExistsAsync(path));

        await using var read = await storage.OpenReadAsync(path);
        Assert.NotNull(read);
        using var ms = new MemoryStream();
        await read!.CopyToAsync(ms);
        Assert.Equal(payload, ms.ToArray());

        await storage.DeleteAsync(path);
        Assert.False(await storage.ExistsAsync(path));
        Assert.Null(await storage.OpenReadAsync(path));
    }
}
