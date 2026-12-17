using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PhotoNetwork.Data.Entities;
using PhotoNetwork.Models.ViewModels.Profiles;
using PhotoNetwork.Services.Albums;
using PhotoNetwork.Services.Follows;
using PhotoNetwork.Services.Photos;
using PhotoNetwork.Services.Profiles;

namespace PhotoNetwork.Web.Controllers;

// Профилите може да ги гледа всеки, но редакцията е само за влезли потребители.
[Authorize]
public class ProfileController : Controller
{
    private readonly IProfileService _profiles;
    private readonly IPhotoService _photos;
    private readonly IAlbumService _albums;
    private readonly IFollowService _follows;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProfileController(IProfileService profiles, IPhotoService photos, IAlbumService albums, IFollowService follows, UserManager<ApplicationUser> userManager)
    {
        _profiles = profiles;
        _photos = photos;
        _albums = albums;
        _follows = follows;
        _userManager = userManager;
    }

    // /Profile/Details/{id} - чужд профил. /Profile/Details - моят профил.
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Details(string? id)
    {
        var currentUserId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(id))
        {
            if (currentUserId == null)
            {
                return Challenge();
            }

            id = currentUserId;
        }

        var model = await _profiles.GetAsync(id);

        if (model == null)
        {
            // Ако е моят профил и още го няма, отиваме да го попълним.
            if (id == currentUserId)
            {
                return RedirectToAction(nameof(Edit));
            }

            return NotFound();
        }

        model.IsOwner = id == currentUserId;
        model.Photos = await _photos.GetByOwnerAsync(id, currentUserId);
        model.Albums = await _albums.GetByOwnerAsync(id, currentUserId);
        model.FollowersCount = await _follows.CountFollowersAsync(id);
        model.FollowingCount = await _follows.CountFollowingAsync(id);
        model.IsFollowedByViewer = await _follows.IsFollowingAsync(currentUserId, id);
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        var userId = _userManager.GetUserId(User)!;
        return View(await _profiles.GetForEditAsync(userId));
    }

    [HttpPost]
    public async Task<IActionResult> Edit(EditProfileViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Винаги редактираме профила на влезлия потребител, никога чужд.
        var userId = _userManager.GetUserId(User)!;
        await _profiles.UpdateAsync(userId, model);

        TempData["Message"] = "Профилът е запазен.";
        return RedirectToAction(nameof(Details));
    }
}
