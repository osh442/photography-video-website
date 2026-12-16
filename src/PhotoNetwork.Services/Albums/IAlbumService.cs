using PhotoNetwork.Models.ViewModels.Albums;

namespace PhotoNetwork.Services.Albums;

// viewerId е Id на влезлия потребител или null за гост.
public interface IAlbumService
{
    // Създава албум на потребителя. Връща Id на новия албум.
    Task<int> CreateAsync(string ownerId, AlbumFormViewModel model);

    // Албумите на един автор, които гледащият има право да види.
    Task<IReadOnlyList<AlbumCardViewModel>> GetByOwnerAsync(string ownerId, string? viewerId);

    // Връща null, ако албума го няма или гледащият няма право да го вижда.
    Task<AlbumDetailsViewModel?> GetDetailsAsync(int id, string? viewerId);

    // Данните за формата за редакция. Връща null, ако албумът не е на потребителя.
    Task<AlbumFormViewModel?> GetForEditAsync(int id, string ownerId);

    // Записва промените. Връща false, ако албумът не е на потребителя.
    Task<bool> UpdateAsync(int id, string ownerId, AlbumFormViewModel model);

    // Изтрива само албума. Снимките в него остават, без албум.
    Task<bool> DeleteAsync(int id, string ownerId);

    // Всички албуми на потребителя, за падащото меню при качване на снимка.
    Task<IReadOnlyList<AlbumOptionViewModel>> GetOptionsAsync(string ownerId);
}
