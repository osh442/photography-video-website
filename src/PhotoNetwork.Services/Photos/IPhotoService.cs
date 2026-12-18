using PhotoNetwork.Models.ViewModels.Photos;

namespace PhotoNetwork.Services.Photos;

// viewerId е Id на влезлия потребител или null за гост.
// По него се решава кои снимки може да вижда.
public interface IPhotoService
{
    // Проверява файла и жанра и после качва снимката.
    // При грешка връща UploadResult с текст за формата, без да записва нищо.
    Task<UploadResult> UploadAsync(string ownerId, UploadPhotoViewModel model, string fileName, long length, Stream content);

    Task<IReadOnlyList<GenreViewModel>> GetGenresAsync();

    // Последните публични снимки, най-новите първи.
    Task<IReadOnlyList<PhotoCardViewModel>> GetPublicAsync(int count);

    // Лентата: последните снимки на хората, които потребителят следва, най-новите първи.
    // Показват се само снимките, които той има право да види.
    Task<IReadOnlyList<PhotoCardViewModel>> GetFeedAsync(string userId, int count);

    // Снимките на един автор, които гледащият има право да види.
    Task<IReadOnlyList<PhotoCardViewModel>> GetByOwnerAsync(string ownerId, string? viewerId);

    // Връща null, ако снимката я няма или гледащият няма право да я види.
    Task<PhotoDetailsViewModel?> GetDetailsAsync(int id, string? viewerId);

    // Файлът на снимката, със същата проверка за достъп. Връща null, ако го няма.
    Task<PhotoFile?> OpenFileAsync(int id, string? viewerId);

    // Данните за формата за редакция. Връща null, ако снимката не е на потребителя.
    Task<EditPhotoViewModel?> GetForEditAsync(int id, string ownerId);

    // Записва промените. Връща false, ако снимката не е на потребителя
    // или избраният жанр или албум не съществува (албумът трябва да е негов).
    Task<bool> UpdateAsync(int id, string ownerId, EditPhotoViewModel model);

    // Изтрива снимката и файла ѝ. Може собственикът или модератор/администратор.
    // Връща false, ако снимката я няма или потребителят няма право.
    Task<bool> DeleteAsync(int id, string userId, bool isModerator);
}
