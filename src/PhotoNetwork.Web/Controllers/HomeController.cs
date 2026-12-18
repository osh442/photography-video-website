using Microsoft.AspNetCore.Mvc;
using PhotoNetwork.Services.Photos;

namespace PhotoNetwork.Web.Controllers;

public class HomeController : Controller
{
    private readonly IPhotoService _photos;

    public HomeController(IPhotoService photos)
    {
        _photos = photos;
    }

    // На началната страница лентата показва петте най-нови снимки.
    public async Task<IActionResult> Index()
    {
        return View(await _photos.GetPublicAsync(5));
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        ViewData["Code"] = StatusCodes.Status500InternalServerError;
        return View();
    }

    // Страницата за останалите грешки със статус код (напр. 404), когато няма съдържание.
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Status(int code)
    {
        Response.StatusCode = code;

        if (code == StatusCodes.Status404NotFound)
        {
            return View("NotFound");
        }

        ViewData["Code"] = code;
        return View("Error");
    }
}
