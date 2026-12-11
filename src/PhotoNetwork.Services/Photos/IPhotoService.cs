using PhotoNetwork.Models.ViewModels.Photos;

namespace PhotoNetwork.Services.Photos;

public interface IPhotoService
{
    // Записва файла и снимката в базата. Връща Id на новата снимка.
    // extension е вече проверено от ImageFileChecker (".jpg" или ".png").
    Task<int> UploadAsync(string ownerId, UploadPhotoViewModel model, Stream content, string extension);

    Task<IReadOnlyList<GenreViewModel>> GetGenresAsync();
}
