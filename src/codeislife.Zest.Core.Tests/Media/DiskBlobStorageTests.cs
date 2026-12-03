using codeislife.Zest.Infrastructure.Media;
using Xunit;

namespace codeislife.Zest.Core.Tests.Media;

public sealed class DiskBlobStorageTests
{
    [Fact]
    public async Task Write_read_exists_and_delete_roundtrip()
    {
        using var root = new TempBlobRoot();
        var storage = new DiskBlobStorage(root.Path);
        var path = "media/demo/hello.txt";
        var payload = "zest-disk-blob"u8.ToArray();

        Assert.False(await storage.ExistsAsync(path));

        await using (var write = new MemoryStream(payload))
            await storage.WriteAsync(path, write);

        Assert.True(await storage.ExistsAsync(path));
        Assert.True(File.Exists(Path.Combine(root.Path, "media", "demo", "hello.txt")));

        await using var read = await storage.OpenReadAsync(path);
        Assert.NotNull(read);
        using var ms = new MemoryStream();
        await read!.CopyToAsync(ms);
        Assert.Equal(payload, ms.ToArray());

        await storage.DeleteAsync(path);
        Assert.False(await storage.ExistsAsync(path));
        Assert.Null(await storage.OpenReadAsync(path));
    }

    [Fact]
    public async Task Bytes_survive_new_storage_instance()
    {
        using var root = new TempBlobRoot();
        var path = "media/persist/restart.bin";
        var payload = "across-restart"u8.ToArray();

        var first = new DiskBlobStorage(root.Path);
        await using (var write = new MemoryStream(payload))
            await first.WriteAsync(path, write);

        // Yeni örnek = process restart sonrası aynı RootPath.
        var second = new DiskBlobStorage(root.Path);
        Assert.True(await second.ExistsAsync(path));
        await using var read = await second.OpenReadAsync(path);
        Assert.NotNull(read);
        using var ms = new MemoryStream();
        await read!.CopyToAsync(ms);
        Assert.Equal(payload, ms.ToArray());
    }

    [Fact]
    public async Task Rejects_path_traversal()
    {
        using var root = new TempBlobRoot();
        var storage = new DiskBlobStorage(root.Path);
        await using var content = new MemoryStream([1, 2, 3]);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            storage.WriteAsync("../escape.txt", content));
        await Assert.ThrowsAsync<ArgumentException>(() =>
            storage.ExistsAsync("media/../../etc/passwd"));
    }

    [Fact]
    public async Task Overwrite_replaces_existing_bytes()
    {
        using var root = new TempBlobRoot();
        var storage = new DiskBlobStorage(root.Path);
        var path = "media/demo/file.bin";

        await using (var a = new MemoryStream("first"u8.ToArray()))
            await storage.WriteAsync(path, a);
        await using (var b = new MemoryStream("second-longer"u8.ToArray()))
            await storage.WriteAsync(path, b);

        await using var read = await storage.OpenReadAsync(path);
        using var ms = new MemoryStream();
        await read!.CopyToAsync(ms);
        Assert.Equal("second-longer"u8.ToArray(), ms.ToArray());
    }

    private sealed class TempBlobRoot : IDisposable
    {
        public string Path { get; } =
            System.IO.Path.Combine(System.IO.Path.GetTempPath(), "zest-blob-" + Guid.NewGuid().ToString("N"));

        public void Dispose()
        {
            try
            {
                if (Directory.Exists(Path))
                    Directory.Delete(Path, recursive: true);
            }
            catch (IOException)
            {
                // best-effort cleanup
            }
        }
    }
}
