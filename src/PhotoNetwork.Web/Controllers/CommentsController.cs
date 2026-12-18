using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PhotoNetwork.Data.Entities;
using PhotoNetwork.Models.ViewModels.Comments;
using PhotoNetwork.Services.Comments;
using PhotoNetwork.Services.Common;

namespace PhotoNetwork.Web.Controllers;

[Authorize]
public class CommentsController : Controller
{
    private readonly ICommentService _comments;
    private readonly UserManager<ApplicationUser> _userManager;

    public CommentsController(ICommentService comments, UserManager<ApplicationUser> userManager)
    {
        _comments = comments;
        _userManager = userManager;
    }

    [HttpPost]
    public async Task<IActionResult> Add(AddCommentViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Коментарът трябва да е между 1 и 1000 символа.";
            return RedirectToAction("Details", "Photos", new { id = model.PhotoId });
        }

        var added = await _comments.AddAsync(_userManager.GetUserId(User)!, model);

        if (!added)
        {
            return NotFound();
        }

        return RedirectToAction("Details", "Photos", new { id = model.PhotoId });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(EditCommentViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Коментарът трябва да е между 1 и 1000 символа.";
            return RedirectToAction("Details", "Photos", new { id = model.PhotoId });
        }

        var photoId = await _comments.EditAsync(model.Id, _userManager.GetUserId(User)!, model.Text);

        if (photoId == null)
        {
            return NotFound();
        }

        return RedirectToAction("Details", "Photos", new { id = photoId });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        var photoId = await _comments.DeleteAsync(id, _userManager.GetUserId(User)!, AccessRules.IsModerator(User));

        if (photoId == null)
        {
            return NotFound();
        }

        return RedirectToAction("Details", "Photos", new { id = photoId });
    }
}
