using System.ComponentModel.DataAnnotations;

namespace PhotoNetwork.Models.ViewModels.Account;

public class RegisterViewModel
{
    [Display(Name = "Показвано име")]
    [Required(ErrorMessage = "Въведете име.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Името трябва да е между 2 и 50 символа.")]
    public string DisplayName { get; set; } = null!;

    [Display(Name = "Имейл")]
    [Required(ErrorMessage = "Въведете имейл.")]
    [EmailAddress(ErrorMessage = "Невалиден имейл адрес.")]
    [StringLength(256, ErrorMessage = "Имейлът е твърде дълъг.")]
    public string Email { get; set; } = null!;

    // Правилата тук повтарят тези на Identity в Program.cs, за да са съобщенията на български.
    [Display(Name = "Парола")]
    [Required(ErrorMessage = "Въведете парола.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Паролата трябва да е поне 8 символа.")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*[0-9]).*$",
        ErrorMessage = "Паролата трябва да има малка и главна латинска буква и цифра.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;

    [Display(Name = "Повторете паролата")]
    [Required(ErrorMessage = "Повторете паролата.")]
    [Compare(nameof(Password), ErrorMessage = "Паролите не съвпадат.")]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = null!;
}
