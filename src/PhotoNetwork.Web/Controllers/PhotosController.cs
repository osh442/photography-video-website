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
        var photoFile = await _photos.OpenFileAsync(id, _userManager.GetUserId(User));

        if (photoFile == null)
        {
            return NotFound();
        }

        // "private" - браузърът може да я пази, но не и общи сървъри по пътя.
        Response.Headers.CacheControl = "private, max-age=86400";
        return File(photoFile.Content, photoFile.ContentType);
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
        await LoadGenresAsync();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (file == null)
        {
            ModelState.AddModelError("file", "Изберете снимка.");
            return View(model);
        }

        await using var content = file.OpenReadStream();
        var userId = _userManager.GetUserId(User)!;
        var result = await _photos.UploadAsync(userId, model, file.FileName, file.Length, content);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(result.ErrorField!, result.ErrorMessage!);
            return View(model);
        }

        TempData["Message"] = "Снимката е качена.";
        return RedirectToAction("Details", "Profile");
    }

    // Изтрива снимката. Услугата проверява, че е на влезлия потребител.
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _photos.DeleteAsync(id, _userManager.GetUserId(User)!);

        if (!deleted)
        {
            return NotFound();
        }

        TempData["Message"] = "Снимката е изтрита.";
        return RedirectToAction("Details", "Profile");
    }

    // Зарежда жанровете за падащото меню.
    private async Task LoadGenresAsync()
    {
        var genres = await _photos.GetGenresAsync();
        ViewBag.Genres = new SelectList(genres, nameof(GenreViewModel.Id), nameof(GenreViewModel.Name));
    }
}
