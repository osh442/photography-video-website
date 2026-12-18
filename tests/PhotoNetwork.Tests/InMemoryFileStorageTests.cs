using System.Text;
using PhotoNetwork.Services.Storage;

namespace PhotoNetwork.Tests;

public class InMemoryFileStorageTests
{
    [Fact]
    public async Task SaveAsync_ThenOpenRead_ReturnsSameContent()
    {
        var storage = new InMemoryFileStorage();
        var content = Encoding.UTF8.GetBytes("photo bytes");

        var path = await storage.SaveAsync(new MemoryStream(content), ".jpg", "photos");

        using var reader = storage.OpenRead(path);
        using var result = new MemoryStream();
        await reader!.CopyToAsync(result);
        Assert.Equal(content, result.ToArray());
    }

    [Fact]
    public async Task SaveAsync_UsesFolderAndExtension()
    {
        var storage = new InMemoryFileStorage();

        var path = await storage.SaveAsync(new MemoryStream(new byte[] { 1 }), ".png", "albums");

        Assert.StartsWith("albums/", path);
        Assert.EndsWith(".png", path);
    }

    [Fact]
    public async Task SaveAsync_GivesEveryFileADifferentPath()
    {
        var storage = new InMemoryFileStorage();

        var first = await storage.SaveAsync(new MemoryStream(new byte[] { 1 }), ".jpg", "photos");
        var second = await storage.SaveAsync(new MemoryStream(new byte[] { 1 }), ".jpg", "photos");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void OpenRead_MissingFile_ReturnsNull()
    {
        var storage = new InMemoryFileStorage();

        Assert.Null(storage.OpenRead("photos/missing.jpg"));
    }

    [Fact]
    public async Task Delete_RemovesFile()
    {
        var storage = new InMemoryFileStorage();
        var path = await storage.SaveAsync(new MemoryStream(new byte[] { 1 }), ".jpg", "photos");

        storage.Delete(path);

        Assert.Null(storage.OpenRead(path));
    }

    [Fact]
    public void Delete_MissingFile_DoesNotThrow()
    {
        var storage = new InMemoryFileStorage();

        storage.Delete("photos/missing.jpg");
    }
}
