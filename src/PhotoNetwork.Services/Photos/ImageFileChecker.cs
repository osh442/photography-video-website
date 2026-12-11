namespace PhotoNetwork.Services.Photos;

// Проверява дали каченият файл наистина е снимка.
// Не вярваме на името на файла, а гледаме първите му байтове ("магически байтове").
public static class ImageFileChecker
{
    public const long MaxSizeInBytes = 10 * 1024 * 1024; // 10 MB

    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png" };

    private static readonly byte[] JpegStart = { 0xFF, 0xD8, 0xFF };

    private static readonly byte[] PngStart = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

    public static bool HasAllowedExtension(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        return AllowedExtensions.Contains(extension);
    }

    // Връща ".jpg" или ".png" според съдържанието, или null, ако не е снимка.
    // Потокът се връща в началото, за да може после да се запише целият файл.
    public static string? DetectExtension(Stream content)
    {
        var header = new byte[PngStart.Length];
        var read = content.Read(header, 0, header.Length);
        content.Position = 0;

        if (StartsWith(header, read, PngStart))
        {
            return ".png";
        }

        if (StartsWith(header, read, JpegStart))
        {
            return ".jpg";
        }

        return null;
    }

    private static bool StartsWith(byte[] header, int length, byte[] expected)
    {
        return length >= expected.Length && header.Take(expected.Length).SequenceEqual(expected);
    }
}
