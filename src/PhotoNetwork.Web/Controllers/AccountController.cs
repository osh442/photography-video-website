using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PhotoNetwork.Data.Constants;
using PhotoNetwork.Data.Entities;
using PhotoNetwork.Models.ViewModels.Account;
using PhotoNetwork.Services.Common;

namespace PhotoNetwork.Web.Controllers;

// Регистрация, вход и изход. Работата с паролите и бисквитките я върши Identity.
public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (await _userManager.FindByEmailAsync(model.Email) != null)
        {
            ModelState.AddModelError(nameof(model.Email), "Вече има регистрация с този имейл.");
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            Profile = new PhotographerProfile { DisplayName = model.DisplayName }
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        // Всеки нов потребител е фотограф. Другите роли се дават от администратор.
        await _userManager.AddToRoleAsync(user, RoleNames.Photographer);
        await _signInManager.SignInAsync(user, isPersistent: false);

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // lockoutOnFailure: след 5 грешни опита акаунтът се заключва за няколко минути.
        var result = await _signInManager.PasswordSignInAsync(
            model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);

        if (result.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "Твърде много грешни опити. Опитайте по-късно.");
            return View(model);
        }

        if (!result.Succeeded)
        {
            // Не казваме кое е грешно, за да не се разбира кои имейли са регистрирани.
            ModelState.AddModelError(string.Empty, "Грешен имейл или парола.");
            return View(model);
        }

        var user = await _userManager.FindByEmailAsync(model.Email);

        if (user != null && !AccessRules.CanSignIn(user))
        {
            await _signInManager.SignOutAsync();
            ModelState.AddModelError(string.Empty, "Акаунтът е блокиран. Свържете се с администрацията.");
            return View(model);
        }

        // Пренасочваме само към адрес в нашия сайт.
        if (Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}
