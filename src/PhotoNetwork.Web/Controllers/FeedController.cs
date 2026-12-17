using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PhotoNetwork.Data.Entities;
using PhotoNetwork.Services.Photos;

namespace PhotoNetwork.Web.Controllers;

// Лентата е само за влезли потребители.
[Authorize]
public class FeedController : Controller
{
    private readonly IPhotoService _photos;
    private readonly UserManager<ApplicationUser> _userManager;

    public FeedController(IPhotoService photos, UserManager<ApplicationUser> userManager)
    {
        _photos = photos;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        return View(await _photos.GetFeedAsync(_userManager.GetUserId(User)!, 60));
    }
}
