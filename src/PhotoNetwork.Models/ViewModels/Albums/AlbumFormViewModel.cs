using System.ComponentModel.DataAnnotations;
using PhotoNetwork.Data.Enums;

namespace PhotoNetwork.Models.ViewModels.Albums;

// Полетата на формата за нов албум и за редакция на албум.
public class AlbumFormViewModel
{
    [Display(Name = "Заглавие")]
    [Required(ErrorMessage = "Въведете заглавие.")]
    [StringLength(100, ErrorMessage = "Заглавието може да е до 100 символа.")]
    public string Title { get; set; } = null!;

    [Display(Name = "Описание")]
    [StringLength(500, ErrorMessage = "Описанието може да е до 500 символа.")]
    public string? Description { get; set; }

    [Display(Name = "Кой може да го вижда")]
    [EnumDataType(typeof(Visibility), ErrorMessage = "Изберете кой може да вижда албума.")]
    public Visibility Visibility { get; set; } = Visibility.Public;
}
