namespace PhotoNetwork.Services.Photos;

// Файлът на една снимка, готов за връщане към браузъра.
public class PhotoFile
{
    public Stream Content { get; init; } = null!;

    public string ContentType { get; init; } = null!;
}
