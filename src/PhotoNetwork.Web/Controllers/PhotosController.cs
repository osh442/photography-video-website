using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PhotoNetwork.Data.Entities;
using PhotoNetwork.Models.ViewModels.Photos;
using PhotoNetwork.Services.Photos;
using PhotoNetwork.Services.Storage;

namespace PhotoNetwork.Web.Controllers;

public class PhotosController : Controller
{
    private readonly IPhotoService _photos;
    private readonly IFileStorage _storage;
    private readonly UserManager<ApplicationUser> _userManager;

    public PhotosController(IPhotoService photos, IFileStorage storage, UserManager<ApplicationUser> userManager)
    {
        _photos = photos;
        _storage = storage;
        _userManager = userManager;
    }

    // Галерията: последните публични снимки.
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        return View(await _photos.GetPublicAsync(60));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var model = await _photos.GetDetailsAsync(id, _userManager.GetUserId(User));

        // Една и съща грешка 404 и когато снимката я няма, и когато е чужда частна.
        // Така никой не може да разбере кои снимки съществуват.
        return model == null ? NotFound() : View(model);
    }

    // Връща самия файл. Снимките са извън wwwroot, затова минават през тази проверка.
    [HttpGet]
    public async Task<IActionResult> File(int id)
    {
        var path = await _photos.GetFilePathAsync(id, _userManager.GetUserId(User));
        var content = path == null ? null : _storage.OpenRead(path);

        if (content == null)
        {
            return NotFound();
        }

        var contentType = path!.EndsWith(".png") ? "image/png" : "image/jpeg";

        // "private" - браузърът може да я пази, но не и общи сървъри по пътя.
        Response.Headers.CacheControl = "private, max-age=86400";
        return File(content, contentType);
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
