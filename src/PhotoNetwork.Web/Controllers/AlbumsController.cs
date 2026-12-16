using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PhotoNetwork.Data.Entities;
using PhotoNetwork.Models.ViewModels.Albums;
using PhotoNetwork.Services.Albums;

namespace PhotoNetwork.Web.Controllers;

public class AlbumsController : Controller
{
    private readonly IAlbumService _albums;
    private readonly UserManager<ApplicationUser> _userManager;

    public AlbumsController(IAlbumService albums, UserManager<ApplicationUser> userManager)
    {
        _albums = albums;
        _userManager = userManager;
    }

    // Една и съща грешка 404 и когато албума го няма, и когато е чужд и скрит.
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var model = await _albums.GetDetailsAsync(id, _userManager.GetUserId(User));

        return model == null ? NotFound() : View(model);
    }

    [Authorize]
    [HttpGet]
    public IActionResult Create()
    {
        return View(new AlbumFormViewModel());
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(AlbumFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var id = await _albums.CreateAsync(_userManager.GetUserId(User)!, model);

        TempData["Message"] = "Албумът е създаден.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var model = await _albums.GetForEditAsync(id, _userManager.GetUserId(User)!);

        return model == null ? NotFound() : View(model);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Edit(int id, AlbumFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Услугата сама проверява, че албумът е на влезлия потребител.
        var updated = await _albums.UpdateAsync(id, _userManager.GetUserId(User)!, model);

        if (!updated)
        {
            return NotFound();
        }

        TempData["Message"] = "Албумът е запазен.";
        return RedirectToAction(nameof(Details), new { id });
    }

    // Албумът се изтрива, снимките в него остават.
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _albums.DeleteAsync(id, _userManager.GetUserId(User)!);

        if (!deleted)
        {
            return NotFound();
        }

        TempData["Message"] = "Албумът е изтрит. Снимките в него са запазени.";
        return RedirectToAction("Details", "Profile");
    }
}
