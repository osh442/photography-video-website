namespace PhotoNetwork.Services.Storage;

public class InMemoryFileStorage : IFileStorage
{
    private readonly Dictionary<string, byte[]> _files = new();

    public async Task<string> SaveAsync(Stream content, string extension, string folder)
    {
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var relativePath = $"{folder}/{fileName}";

        using var buffer = new MemoryStream();
        await content.CopyToAsync(buffer);
        _files[relativePath] = buffer.ToArray();

        return relativePath;
    }

    public Stream? OpenRead(string relativePath)
    {
        if (!_files.TryGetValue(relativePath, out var bytes))
        {
            return null;
        }

        return new MemoryStream(bytes, writable: false);
    }

    public void Delete(string relativePath)
    {
        _files.Remove(relativePath);
    }
}
