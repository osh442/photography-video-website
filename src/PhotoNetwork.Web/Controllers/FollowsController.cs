using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PhotoNetwork.Data.Entities;
using PhotoNetwork.Services.Follows;

namespace PhotoNetwork.Web.Controllers;

[Authorize]
public class FollowsController : Controller
{
    private readonly IFollowService _follows;
    private readonly UserManager<ApplicationUser> _userManager;

    public FollowsController(IFollowService follows, UserManager<ApplicationUser> userManager)
    {
        _follows = follows;
        _userManager = userManager;
    }

    [HttpPost]
    public async Task<IActionResult> Follow(string id)
    {
        await _follows.FollowAsync(_userManager.GetUserId(User)!, id);

        return RedirectToAction("Details", "Profile", new { id });
    }

    [HttpPost]
    public async Task<IActionResult> Unfollow(string id)
    {
        await _follows.UnfollowAsync(_userManager.GetUserId(User)!, id);

        return RedirectToAction("Details", "Profile", new { id });
    }
}
