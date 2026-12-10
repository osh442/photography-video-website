using System.ComponentModel.DataAnnotations;

namespace PhotoNetwork.Models.ViewModels.Profiles;

// Само полетата, които потребителят може да променя.
// Идентификаторът на потребителя не идва от формата, а от влезлия потребител.
public class EditProfileViewModel
{
    [Display(Name = "Показвано име")]
    [Required(ErrorMessage = "Въведете име.")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Името трябва да е между 2 и 50 символа.")]
    public string DisplayName { get; set; } = null!;

    [Display(Name = "За мен")]
    [StringLength(500, ErrorMessage = "Описанието може да е до 500 символа.")]
    public string? Bio { get; set; }
}
