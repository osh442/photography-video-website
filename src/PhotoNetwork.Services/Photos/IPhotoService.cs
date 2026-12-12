using PhotoNetwork.Models.ViewModels.Photos;

namespace PhotoNetwork.Services.Photos;

// viewerId е Id на влезлия потребител или null за гост.
// По него се решава кои снимки може да вижда.
public interface IPhotoService
{
    // Записва файла и снимката в базата. Връща Id на новата снимка.
    // extension е вече проверено от ImageFileChecker (".jpg" или ".png").
    Task<int> UploadAsync(string ownerId, UploadPhotoViewModel model, Stream content, string extension);

    Task<IReadOnlyList<GenreViewModel>> GetGenresAsync();

    // Последните публични снимки, най-новите първи.
    Task<IReadOnlyList<PhotoCardViewModel>> GetPublicAsync(int count);

    // Снимките на един автор, които гледащият има право да види.
    Task<IReadOnlyList<PhotoCardViewModel>> GetByOwnerAsync(string ownerId, string? viewerId);

    // Връща null, ако снимката я няма или гледащият няма право да я види.
    Task<PhotoDetailsViewModel?> GetDetailsAsync(int id, string? viewerId);

    // Пътят до файла, със същата проверка за достъп.
    Task<string?> GetFilePathAsync(int id, string? viewerId);
}
