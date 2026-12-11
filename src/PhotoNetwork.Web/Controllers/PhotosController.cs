using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PhotoNetwork.Data.Entities;
using PhotoNetwork.Models.ViewModels.Photos;
using PhotoNetwork.Services.Photos;

namespace PhotoNetwork.Web.Controllers;

public class PhotosController : Controller
{
    private readonly IPhotoService _photos;
    private readonly UserManager<ApplicationUser> _userManager;

    public PhotosController(IPhotoService photos, UserManager<ApplicationUser> userManager)
    {
        _photos = photos;
        _userManager = userManager;
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Upload()
    {
        await LoadGenresAsync();
        return View(new UploadPhotoViewModel());
    }

    // Сървърът отказва заявки над 11 MB още преди да ги прочете целите.
    [Authorize]
    [HttpPost]
    [RequestSizeLimit(11 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 11 * 1024 * 1024)]
    public async Task<IActionResult> Upload(UploadPhotoViewModel model, IFormFile? file)
    {
        var genres = await LoadGenresAsync();

        if (model.GenreId != null && !genres.Any(g => g.Id == model.GenreId))
        {
            ModelState.AddModelError(nameof(model.GenreId), "Изберете жанр от списъка.");
        }

        if (file == null || file.Length == 0)
        {
            ModelState.AddModelError("file", "Изберете снимка.");
        }
        else if (file.Length > ImageFileChecker.MaxSizeInBytes)
        {
            ModelState.AddModelError("file", "Снимката трябва да е до 10 MB.");
        }
        else if (!ImageFileChecker.HasAllowedExtension(file.FileName))
        {
            ModelState.AddModelError("file", "Позволени са само .jpg, .jpeg и .png файлове.");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        await using var content = file!.OpenReadStream();
        var extension = ImageFileChecker.DetectExtension(content);

        if (extension == null)
        {
            ModelState.AddModelError("file", "Файлът не е истинска JPG или PNG снимка.");
            return View(model);
        }

        var userId = _userManager.GetUserId(User)!;
        await _photos.UploadAsync(userId, model, content, extension);

        TempData["Message"] = "Снимката е качена.";
        return RedirectToAction("Details", "Profile");
    }

    // Зарежда жанровете за падащото меню и ги връща за проверка.
    private async Task<IReadOnlyList<GenreViewModel>> LoadGenresAsync()
    {
        var genres = await _photos.GetGenresAsync();
        ViewBag.Genres = new SelectList(genres, nameof(GenreViewModel.Id), nameof(GenreViewModel.Name));
        return genres;
    }
}
