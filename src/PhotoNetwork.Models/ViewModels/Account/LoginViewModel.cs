using System.ComponentModel.DataAnnotations;

namespace PhotoNetwork.Models.ViewModels.Account;

public class LoginViewModel
{
    [Display(Name = "Имейл")]
    [Required(ErrorMessage = "Въведете имейл.")]
    [EmailAddress(ErrorMessage = "Невалиден имейл адрес.")]
    public string Email { get; set; } = null!;

    [Display(Name = "Парола")]
    [Required(ErrorMessage = "Въведете парола.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;

    [Display(Name = "Запомни ме")]
    public bool RememberMe { get; set; }
}
