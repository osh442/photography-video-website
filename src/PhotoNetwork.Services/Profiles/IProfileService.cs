using PhotoNetwork.Models.ViewModels.Profiles;

namespace PhotoNetwork.Services.Profiles;

public interface IProfileService
{
    // Връща null, ако потребителят няма профил или е блокиран.
    Task<ProfileViewModel?> GetAsync(string userId);

    // Данните за формата. Ако профил още няма, формата е празна.
    Task<EditProfileViewModel> GetForEditAsync(string userId);

    // Записва промените. Ако профил още няма, го създава.
    Task UpdateAsync(string userId, EditProfileViewModel model);
}
