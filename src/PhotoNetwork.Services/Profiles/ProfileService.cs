using Microsoft.EntityFrameworkCore;
using PhotoNetwork.Data;
using PhotoNetwork.Data.Entities;
using PhotoNetwork.Data.Enums;
using PhotoNetwork.Models.ViewModels.Profiles;

namespace PhotoNetwork.Services.Profiles;

public class ProfileService : IProfileService
{
    private readonly ApplicationDbContext _db;

    public ProfileService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<ProfileViewModel?> GetAsync(string userId)
    {
        return await _db.PhotographerProfiles
            .Where(p => p.UserId == userId && !p.User.IsBlocked)
            .Select(p => new ProfileViewModel
            {
                UserId = p.UserId,
                DisplayName = p.DisplayName,
                Bio = p.Bio,
                MemberSince = p.User.CreatedOn,
                PhotoCount = p.User.Photos.Count(photo => photo.Visibility == Visibility.Public && !photo.IsHidden)
            })
            .FirstOrDefaultAsync();
    }

    public async Task<EditProfileViewModel> GetForEditAsync(string userId)
    {
        var profile = await _db.PhotographerProfiles
            .Where(p => p.UserId == userId)
            .Select(p => new EditProfileViewModel
            {
                DisplayName = p.DisplayName,
                Bio = p.Bio
            })
            .FirstOrDefaultAsync();

        return profile ?? new EditProfileViewModel();
    }

    public async Task UpdateAsync(string userId, EditProfileViewModel model)
    {
        var profile = await _db.PhotographerProfiles.FirstOrDefaultAsync(p => p.UserId == userId);

        // Администраторът и модераторът нямат профил. Създава се при първия запис.
        if (profile == null)
        {
            profile = new PhotographerProfile { UserId = userId };
            _db.PhotographerProfiles.Add(profile);
        }

        profile.DisplayName = model.DisplayName.Trim();
        profile.Bio = string.IsNullOrWhiteSpace(model.Bio) ? null : model.Bio.Trim();

        await _db.SaveChangesAsync();
    }
}
